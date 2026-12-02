
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The answer to each question, keyed by question ID, the `run_id` of the model run that produced the answers, and what the request is billed.
    /// </summary>
    public sealed partial class DecisionsResponse
    {
        /// <summary>
        /// Identifies this request's run. Pass it to the run endpoints to look the run up. A run can take a moment to appear, and under heavy load may not be recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid RunId { get; set; }

        /// <summary>
        /// The answer to each question, keyed by question ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("answers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.Answer> Answers { get; set; }

        /// <summary>
        /// What the model received for a decisions request, which is what the request is billed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("received")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HumeAI.AudioDecisions.Received Received { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsResponse" /> class.
        /// </summary>
        /// <param name="runId">
        /// Identifies this request's run. Pass it to the run endpoints to look the run up. A run can take a moment to appear, and under heavy load may not be recorded.
        /// </param>
        /// <param name="answers">
        /// The answer to each question, keyed by question ID.
        /// </param>
        /// <param name="received">
        /// What the model received for a decisions request, which is what the request is billed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsResponse(
            global::System.Guid runId,
            global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.Answer> answers,
            global::HumeAI.AudioDecisions.Received received)
        {
            this.RunId = runId;
            this.Answers = answers ?? throw new global::System.ArgumentNullException(nameof(answers));
            this.Received = received ?? throw new global::System.ArgumentNullException(nameof(received));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsResponse" /> class.
        /// </summary>
        public DecisionsResponse()
        {
        }

    }
}