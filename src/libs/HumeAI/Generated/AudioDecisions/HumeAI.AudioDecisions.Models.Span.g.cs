
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// A span where the described event may occur.
    /// </summary>
    public sealed partial class Span
    {
        /// <summary>
        /// Where the span begins, in milliseconds from the start of the audio file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_start_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AudioStartMs { get; set; }

        /// <summary>
        /// Where the span ends, in milliseconds from the start of the audio file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_end_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AudioEndMs { get; set; }

        /// <summary>
        /// The probability that the event occurs in the span.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("probability")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Probability { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Span" /> class.
        /// </summary>
        /// <param name="audioStartMs">
        /// Where the span begins, in milliseconds from the start of the audio file.
        /// </param>
        /// <param name="audioEndMs">
        /// Where the span ends, in milliseconds from the start of the audio file.
        /// </param>
        /// <param name="probability">
        /// The probability that the event occurs in the span.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Span(
            int audioStartMs,
            int audioEndMs,
            double probability)
        {
            this.AudioStartMs = audioStartMs;
            this.AudioEndMs = audioEndMs;
            this.Probability = probability;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Span" /> class.
        /// </summary>
        public Span()
        {
        }

    }
}