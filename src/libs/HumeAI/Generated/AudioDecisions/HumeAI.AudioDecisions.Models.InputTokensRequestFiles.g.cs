
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// For a request with several files: the duration of each, keyed by the name of the part it would be uploaded in. An error in one file names it in `param`, such as `/files/take_a`.
    /// </summary>
    public sealed partial class InputTokensRequestFiles
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}