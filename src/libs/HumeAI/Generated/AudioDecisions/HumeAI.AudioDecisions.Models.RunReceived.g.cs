
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The audio a run received, and the input tokens it was billed.
    /// </summary>
    public sealed partial class RunReceived
    {
        /// <summary>
        /// The size of the audio as sent, in bytes. For a request with several files, it is their total size.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_bytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long FileBytes { get; set; }

        /// <summary>
        /// The input tokens the run was billed: the decisions response's `received.input_tokens`. Absent for a run that was not billed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        public int? InputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RunReceived" /> class.
        /// </summary>
        /// <param name="fileBytes">
        /// The size of the audio as sent, in bytes. For a request with several files, it is their total size.
        /// </param>
        /// <param name="inputTokens">
        /// The input tokens the run was billed: the decisions response's `received.input_tokens`. Absent for a run that was not billed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RunReceived(
            long fileBytes,
            int? inputTokens)
        {
            this.FileBytes = fileBytes;
            this.InputTokens = inputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RunReceived" /> class.
        /// </summary>
        public RunReceived()
        {
        }

    }
}