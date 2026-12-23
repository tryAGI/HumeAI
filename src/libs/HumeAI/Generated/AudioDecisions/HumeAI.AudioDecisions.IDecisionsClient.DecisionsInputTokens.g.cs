#nullable enable

namespace HumeAI.AudioDecisions
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Estimate input tokens<br/>
        /// Estimates the input tokens of a decisions request from its questions and the duration of its audio. The body takes the same `context` and `questions` as the `request` part of a `POST /v0/decisions/file` request, plus the duration of the audio in milliseconds: `audio_duration_ms` for a request with one file, or `files` for a request with several.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HumeAI.AudioDecisions.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.InputTokensResponse> DecisionsInputTokensAsync(

            global::HumeAI.AudioDecisions.InputTokensRequest request,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Estimate input tokens<br/>
        /// Estimates the input tokens of a decisions request from its questions and the duration of its audio. The body takes the same `context` and `questions` as the `request` part of a `POST /v0/decisions/file` request, plus the duration of the audio in milliseconds: `audio_duration_ms` for a request with one file, or `files` for a request with several.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HumeAI.AudioDecisions.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.AutoSDKHttpResponse<global::HumeAI.AudioDecisions.InputTokensResponse>> DecisionsInputTokensAsResponseAsync(

            global::HumeAI.AudioDecisions.InputTokensRequest request,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Estimate input tokens<br/>
        /// Estimates the input tokens of a decisions request from its questions and the duration of its audio. The body takes the same `context` and `questions` as the `request` part of a `POST /v0/decisions/file` request, plus the duration of the audio in milliseconds: `audio_duration_ms` for a request with one file, or `files` for a request with several.
        /// </summary>
        /// <param name="audioDurationMs">
        /// For a request with one file, uploaded as `file`: its duration in milliseconds. A duration under 1 second is rejected with `audio_too_short`, and one over 5 minutes with `audio_too_long`.
        /// </param>
        /// <param name="files">
        /// For a request with several files: the duration of each, keyed by the name of the part it would be uploaded in. An error in one file names it in `param`, such as `/files/take_a`.
        /// </param>
        /// <param name="context">
        /// Background information the model considers alongside the audio, such as the setting or who is speaking. It cannot mark a file.
        /// </param>
        /// <param name="questions">
        /// The questions to answer: at most 20 `noul`, `choice` and `score` questions together, and at most 5 `span` questions. Each key is a question ID you choose, such as `agent_tone`, and can be any non-empty string of up to 256 characters. The response returns each answer under the same ID.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.InputTokensResponse> DecisionsInputTokensAsync(
            global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.Question> questions,
            int? audioDurationMs = default,
            global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.FileDuration>? files = default,
            string? context = default,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}