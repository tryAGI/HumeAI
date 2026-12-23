
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// Asks when an event occurs in the audio. Send it in a request with one file, uploaded as `file`.
    /// </summary>
    public sealed partial class QuestionVariant4
    {
        /// <summary>
        /// The question's primitive. Always `span`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant4TypeJsonConverter))]
        public global::HumeAI.AudioDecisions.QuestionVariant4Type Type { get; set; }

        /// <summary>
        /// The question, written in natural language.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instructions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuestionVariant4" /> class.
        /// </summary>
        /// <param name="instructions">
        /// The question, written in natural language.
        /// </param>
        /// <param name="type">
        /// The question's primitive. Always `span`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuestionVariant4(
            string instructions,
            global::HumeAI.AudioDecisions.QuestionVariant4Type type)
        {
            this.Type = type;
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuestionVariant4" /> class.
        /// </summary>
        public QuestionVariant4()
        {
        }

    }
}