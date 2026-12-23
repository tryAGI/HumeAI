
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// One file of a request with several files, by its duration.
    /// </summary>
    public sealed partial class FileDuration
    {
        /// <summary>
        /// The file's duration in milliseconds. A duration under 1 second is rejected with `audio_too_short`, and one over 5 minutes with `audio_too_long`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_duration_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AudioDurationMs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FileDuration" /> class.
        /// </summary>
        /// <param name="audioDurationMs">
        /// The file's duration in milliseconds. A duration under 1 second is rejected with `audio_too_short`, and one over 5 minutes with `audio_too_long`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FileDuration(
            int audioDurationMs)
        {
            this.AudioDurationMs = audioDurationMs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FileDuration" /> class.
        /// </summary>
        public FileDuration()
        {
        }

    }
}