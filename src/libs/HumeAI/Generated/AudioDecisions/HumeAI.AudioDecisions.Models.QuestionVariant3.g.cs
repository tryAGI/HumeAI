
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// Asks where the audio falls on a scale of two or more ordered levels.
    /// </summary>
    public sealed partial class QuestionVariant3
    {
        /// <summary>
        /// The question's primitive. Always `score`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant3TypeJsonConverter))]
        public global::HumeAI.AudioDecisions.QuestionVariant3Type Type { get; set; }

        /// <summary>
        /// The question, written in natural language. In a request with several files, it can mark one file, such as `{{take_a}}`, which plays at that point in the text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instructions { get; set; }

        /// <summary>
        /// The levels, ordered from lowest to highest and numbered from 0. The model reads each level's text, and the answer's `legend` returns it. A question with fewer than two levels or more than 10, or with duplicate levels, is rejected with `question_invalid`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuestionVariant3" /> class.
        /// </summary>
        /// <param name="instructions">
        /// The question, written in natural language. In a request with several files, it can mark one file, such as `{{take_a}}`, which plays at that point in the text.
        /// </param>
        /// <param name="criteria">
        /// The levels, ordered from lowest to highest and numbered from 0. The model reads each level's text, and the answer's `legend` returns it. A question with fewer than two levels or more than 10, or with duplicate levels, is rejected with `question_invalid`.
        /// </param>
        /// <param name="type">
        /// The question's primitive. Always `score`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuestionVariant3(
            string instructions,
            global::System.Collections.Generic.IList<string> criteria,
            global::HumeAI.AudioDecisions.QuestionVariant3Type type)
        {
            this.Type = type;
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuestionVariant3" /> class.
        /// </summary>
        public QuestionVariant3()
        {
        }

    }
}