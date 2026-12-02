
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// One page of runs.
    /// </summary>
    public sealed partial class RunsPage
    {
        /// <summary>
        /// The runs, newest first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::HumeAI.AudioDecisions.RunSummary> Runs { get; set; }

        /// <summary>
        /// Absent on the last page. Pass it back as `cursor` for the next one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RunsPage" /> class.
        /// </summary>
        /// <param name="runs">
        /// The runs, newest first.
        /// </param>
        /// <param name="nextCursor">
        /// Absent on the last page. Pass it back as `cursor` for the next one.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RunsPage(
            global::System.Collections.Generic.IList<global::HumeAI.AudioDecisions.RunSummary> runs,
            string? nextCursor)
        {
            this.Runs = runs ?? throw new global::System.ArgumentNullException(nameof(runs));
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RunsPage" /> class.
        /// </summary>
        public RunsPage()
        {
        }

    }
}