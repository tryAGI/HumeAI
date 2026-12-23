
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// Guidance on what counts as a yes or a no answer. The model reads it along with the question.
    /// </summary>
    public sealed partial class NoulCriteria
    {
        /// <summary>
        /// What counts as a yes answer. In a request with several files, it can mark one file, such as `{{take_a}}`, which plays at that point in the text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("true")]
        public string? True { get; set; }

        /// <summary>
        /// What counts as a no answer. In a request with several files, it can mark one file, such as `{{take_a}}`, which plays at that point in the text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("false")]
        public string? False { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NoulCriteria" /> class.
        /// </summary>
        /// <param name="true">
        /// What counts as a yes answer. In a request with several files, it can mark one file, such as `{{take_a}}`, which plays at that point in the text.
        /// </param>
        /// <param name="false">
        /// What counts as a no answer. In a request with several files, it can mark one file, such as `{{take_a}}`, which plays at that point in the text.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NoulCriteria(
            string? @true,
            string? @false)
        {
            this.True = @true;
            this.False = @false;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NoulCriteria" /> class.
        /// </summary>
        public NoulCriteria()
        {
        }

    }
}