using System.Net;
using System.Text;
using System.Text.Json;
using HumeAI.AudioDecisions;

namespace HumeAI.IntegrationTests;

public partial class Tests
{
    [TestMethod]
    public async Task AudioDecisionsClient_PreservesMultipartOrderAndTypedAnswers()
    {
        using var handler = new AudioDecisionsFixtureHandler();
        using var httpClient = new HttpClient(handler);
        using var client = new HumeAudioDecisionsClient("fixture-key", httpClient);
        var questions = new Dictionary<string, Question>
        {
            ["laughter"] = new QuestionVariant1
            {
                Type = QuestionVariant1Type.Noul,
                Instructions = "Is laughter audible?",
            },
            ["speech"] = new QuestionVariant1
            {
                Type = QuestionVariant1Type.Noul,
                Instructions = "Is speech audible?",
            },
        };

        var result = await client.Decisions.DecisionsCreateAsync(
            new DecisionsRequest { Questions = questions },
            new byte[] { 1, 2, 3, 4 },
            "fixture.wav");

        result.RunId.Should().Be(Guid.Parse("46323a7d-1fe3-4f3a-8e5c-5d67b46f5200"));
        result.Received.InputTokens.Should().Be(42);
        result.Answers["laughter"].Noul!.Noul.Should().Be(0.75);
        result.Answers["speech"].Noul!.Noul.Should().Be(0.25);
        handler.RequestCount.Should().Be(1);
    }

    private sealed class AudioDecisionsFixtureHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            request.Method.Should().Be(HttpMethod.Post);
            request.RequestUri!.AbsoluteUri.Should().Be("https://api.cloud.hume.ai/v0/decisions/file");
            request.Headers.GetValues("X-Hume-Api-Key").Should().Equal("fixture-key");
            var multipart = (MultipartFormDataContent)request.Content!;
            var parts = multipart.ToArray();
            parts.Length.Should().Be(2);
            parts[0].Headers.ContentDisposition!.Name!.Trim('"').Should().Be("request");
            parts[0].Headers.ContentType!.MediaType.Should().Be("application/json");
            using var payload = JsonDocument.Parse(await parts[0].ReadAsStringAsync(cancellationToken));
            var questions = payload.RootElement.GetProperty("questions");
            questions.EnumerateObject().Select(property => property.Name)
                .Should().Equal("laughter", "speech");
            questions.GetProperty("laughter").GetProperty("type").GetString().Should().Be("noul");
            parts[1].Headers.ContentDisposition!.Name!.Trim('"').Should().Be("file");
            parts[1].Headers.ContentDisposition!.FileName!.Trim('"').Should().Be("fixture.wav");
            parts[1].Headers.ContentType!.MediaType.Should().Be("audio/wav");
            (await parts[1].ReadAsByteArrayAsync(cancellationToken)).Should().Equal(1, 2, 3, 4);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    {"run_id":"46323a7d-1fe3-4f3a-8e5c-5d67b46f5200","received":{"input_tokens":42},"answers":{"laughter":{"type":"noul","noul":0.75},"speech":{"type":"noul","noul":0.25}}}
                    """, Encoding.UTF8, "application/json"),
            };
        }
    }
}
