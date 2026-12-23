
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// One run in full, including the request it evaluated.
    /// </summary>
    public sealed partial class Run
    {
        /// <summary>
        /// The run's ID: the `run_id` of a decisions response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid RunId { get; set; }

        /// <summary>
        /// The ID of the Hume user who made the run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// How a run ended: `ended` if it returned answers, and `errored` if it returned none because inference failed or the client closed the connection first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.RunStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HumeAI.AudioDecisions.RunStatus Status { get; set; }

        /// <summary>
        /// When the run started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime StartedAt { get; set; }

        /// <summary>
        /// When the run ended.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ended_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime EndedAt { get; set; }

        /// <summary>
        /// The audio a run received, and the input tokens it was billed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("received")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HumeAI.AudioDecisions.RunReceived Received { get; set; }

        /// <summary>
        /// The `request` part the run evaluated: its `context` and `questions`, as sent. `null` when the organization has zero data retention, which keeps nothing a run was sent or answered, or when the run is older than the retention window and its content has been deleted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request")]
        public global::HumeAI.AudioDecisions.DecisionsRequest? Request { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Run" /> class.
        /// </summary>
        /// <param name="runId">
        /// The run's ID: the `run_id` of a decisions response.
        /// </param>
        /// <param name="userId">
        /// The ID of the Hume user who made the run.
        /// </param>
        /// <param name="status">
        /// How a run ended: `ended` if it returned answers, and `errored` if it returned none because inference failed or the client closed the connection first.
        /// </param>
        /// <param name="startedAt">
        /// When the run started.
        /// </param>
        /// <param name="endedAt">
        /// When the run ended.
        /// </param>
        /// <param name="received">
        /// The audio a run received, and the input tokens it was billed.
        /// </param>
        /// <param name="request">
        /// The `request` part the run evaluated: its `context` and `questions`, as sent. `null` when the organization has zero data retention, which keeps nothing a run was sent or answered, or when the run is older than the retention window and its content has been deleted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Run(
            global::System.Guid runId,
            string userId,
            global::HumeAI.AudioDecisions.RunStatus status,
            global::System.DateTime startedAt,
            global::System.DateTime endedAt,
            global::HumeAI.AudioDecisions.RunReceived received,
            global::HumeAI.AudioDecisions.DecisionsRequest? request)
        {
            this.RunId = runId;
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.Status = status;
            this.StartedAt = startedAt;
            this.EndedAt = endedAt;
            this.Received = received ?? throw new global::System.ArgumentNullException(nameof(received));
            this.Request = request;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Run" /> class.
        /// </summary>
        public Run()
        {
        }

    }
}