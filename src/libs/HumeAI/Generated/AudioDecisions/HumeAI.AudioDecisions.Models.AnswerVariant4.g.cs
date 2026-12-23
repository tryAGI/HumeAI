
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The answer to a `span` question.
    /// </summary>
    public sealed partial class AnswerVariant4
    {
        /// <summary>
        /// The primitive of the question answered. Always `span`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant4TypeJsonConverter))]
        public global::HumeAI.AudioDecisions.AnswerVariant4Type Type { get; set; }

        /// <summary>
        /// The spans where the described event may occur, in order of `audio_start_ms`. Each has a `probability` of at least 0.5. Spans can overlap, as when two events of the kind described happen at once. An empty array means the event was not found.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spans")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::HumeAI.AudioDecisions.Span> Spans { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnswerVariant4" /> class.
        /// </summary>
        /// <param name="spans">
        /// The spans where the described event may occur, in order of `audio_start_ms`. Each has a `probability` of at least 0.5. Spans can overlap, as when two events of the kind described happen at once. An empty array means the event was not found.
        /// </param>
        /// <param name="type">
        /// The primitive of the question answered. Always `span`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnswerVariant4(
            global::System.Collections.Generic.IList<global::HumeAI.AudioDecisions.Span> spans,
            global::HumeAI.AudioDecisions.AnswerVariant4Type type)
        {
            this.Type = type;
            this.Spans = spans ?? throw new global::System.ArgumentNullException(nameof(spans));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnswerVariant4" /> class.
        /// </summary>
        public AnswerVariant4()
        {
        }

    }
}