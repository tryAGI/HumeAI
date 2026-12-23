
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The body of an input tokens request: the fields of the `request` part, plus the duration of the audio. Send exactly one of `audio_duration_ms` and `files`.
    /// </summary>
    public sealed partial class InputTokensRequest
    {
        /// <summary>
        /// For a request with one file, uploaded as `file`: its duration in milliseconds. A duration under 1 second is rejected with `audio_too_short`, and one over 5 minutes with `audio_too_long`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_duration_ms")]
        public int? AudioDurationMs { get; set; }

        /// <summary>
        /// For a request with several files: the duration of each, keyed by the name of the part it would be uploaded in. An error in one file names it in `param`, such as `/files/take_a`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        public global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.FileDuration>? Files { get; set; }

        /// <summary>
        /// Background information the model considers alongside the audio, such as the setting or who is speaking. It cannot mark a file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        public string? Context { get; set; }

        /// <summary>
        /// The questions to answer: at most 20 `noul`, `choice` and `score` questions together, and at most 5 `span` questions. Each key is a question ID you choose, such as `agent_tone`, and can be any non-empty string of up to 256 characters. The response returns each answer under the same ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("questions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.Question> Questions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InputTokensRequest" /> class.
        /// </summary>
        /// <param name="questions">
        /// The questions to answer: at most 20 `noul`, `choice` and `score` questions together, and at most 5 `span` questions. Each key is a question ID you choose, such as `agent_tone`, and can be any non-empty string of up to 256 characters. The response returns each answer under the same ID.
        /// </param>
        /// <param name="audioDurationMs">
        /// For a request with one file, uploaded as `file`: its duration in milliseconds. A duration under 1 second is rejected with `audio_too_short`, and one over 5 minutes with `audio_too_long`.
        /// </param>
        /// <param name="files">
        /// For a request with several files: the duration of each, keyed by the name of the part it would be uploaded in. An error in one file names it in `param`, such as `/files/take_a`.
        /// </param>
        /// <param name="context">
        /// Background information the model considers alongside the audio, such as the setting or who is speaking. It cannot mark a file.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InputTokensRequest(
            global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.Question> questions,
            int? audioDurationMs,
            global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.FileDuration>? files,
            string? context)
        {
            this.AudioDurationMs = audioDurationMs;
            this.Files = files;
            this.Context = context;
            this.Questions = questions ?? throw new global::System.ArgumentNullException(nameof(questions));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InputTokensRequest" /> class.
        /// </summary>
        public InputTokensRequest()
        {
        }

    }
}