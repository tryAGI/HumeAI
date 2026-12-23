#nullable enable

namespace HumeAI.AudioDecisions
{
    public partial interface IRunsClient
    {
        /// <summary>
        /// List runs<br/>
        /// Your organization's runs, newest first, one page at a time. The filters combine.<br/>
        /// A run is one decisions request that reached the model. A successful decisions request is recorded as a run, which can take a moment to appear in this list, and under heavy load may not be recorded. A decisions request that fails before its input reaches the model, including every request rejected with a `4xx` status, has none.
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 50
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="userId"></param>
        /// <param name="status">
        /// How a run ended: `ended` if it returned answers, and `errored` if it returned none because inference failed or the client closed the connection first.
        /// </param>
        /// <param name="startedBefore"></param>
        /// <param name="startedAfter"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HumeAI.AudioDecisions.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.RunsPage> RunsListAsync(
            int? pageSize = default,
            string? cursor = default,
            string? userId = default,
            global::HumeAI.AudioDecisions.RunStatus? status = default,
            global::System.DateTime? startedBefore = default,
            global::System.DateTime? startedAfter = default,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List runs<br/>
        /// Your organization's runs, newest first, one page at a time. The filters combine.<br/>
        /// A run is one decisions request that reached the model. A successful decisions request is recorded as a run, which can take a moment to appear in this list, and under heavy load may not be recorded. A decisions request that fails before its input reaches the model, including every request rejected with a `4xx` status, has none.
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 50
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="userId"></param>
        /// <param name="status">
        /// How a run ended: `ended` if it returned answers, and `errored` if it returned none because inference failed or the client closed the connection first.
        /// </param>
        /// <param name="startedBefore"></param>
        /// <param name="startedAfter"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HumeAI.AudioDecisions.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.AutoSDKHttpResponse<global::HumeAI.AudioDecisions.RunsPage>> RunsListAsResponseAsync(
            int? pageSize = default,
            string? cursor = default,
            string? userId = default,
            global::HumeAI.AudioDecisions.RunStatus? status = default,
            global::System.DateTime? startedBefore = default,
            global::System.DateTime? startedAfter = default,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}