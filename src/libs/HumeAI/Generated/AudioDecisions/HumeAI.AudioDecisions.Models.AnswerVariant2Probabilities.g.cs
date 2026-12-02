
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The probability of each option, keyed by option name. Each estimates the share of human raters who would choose the option, and together they sum to 1, within rounding.
    /// </summary>
    public sealed partial class AnswerVariant2Probabilities
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}