#nullable enable

namespace HumeAI.AudioDecisions
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Create decision<br/>
        /// Asks questions about one audio file and returns an answer to each, with the `run_id` of the model run that produced them. Each answer estimates how human raters would respond, so you choose the thresholds for acting on it.<br/>
        /// All the questions in a request are answered in one model inference, so an answer can change when other questions are added, removed or reordered. To compare answers across recordings, send the same questions in the same order. To evaluate several files, send one request per file.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HumeAI.AudioDecisions.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.DecisionsResponse> DecisionsCreateAsync(

            global::HumeAI.AudioDecisions.DecisionsCreateRequest request,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create decision<br/>
        /// Asks questions about one audio file and returns an answer to each, with the `run_id` of the model run that produced them. Each answer estimates how human raters would respond, so you choose the thresholds for acting on it.<br/>
        /// All the questions in a request are answered in one model inference, so an answer can change when other questions are added, removed or reordered. To compare answers across recordings, send the same questions in the same order. To evaluate several files, send one request per file.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HumeAI.AudioDecisions.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.AutoSDKHttpResponse<global::HumeAI.AudioDecisions.DecisionsResponse>> DecisionsCreateAsResponseAsync(

            global::HumeAI.AudioDecisions.DecisionsCreateRequest request,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create decision<br/>
        /// Asks questions about one audio file and returns an answer to each, with the `run_id` of the model run that produced them. Each answer estimates how human raters would respond, so you choose the thresholds for acting on it.<br/>
        /// All the questions in a request are answered in one model inference, so an answer can change when other questions are added, removed or reordered. To compare answers across recordings, send the same questions in the same order. To evaluate several files, send one request per file.
        /// </summary>
        /// <param name="request">
        /// The `request` part: the questions to answer and optional context.
        /// </param>
        /// <param name="file">
        /// The audio file, MP3 or WAV, in a part named `file`.
        /// </param>
        /// <param name="filename">
        /// The audio file, MP3 or WAV, in a part named `file`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.DecisionsResponse> DecisionsCreateAsync(
            global::HumeAI.AudioDecisions.DecisionsRequest request,
            byte[] file,
            string filename,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create decision<br/>
        /// Asks questions about one audio file and returns an answer to each, with the `run_id` of the model run that produced them. Each answer estimates how human raters would respond, so you choose the thresholds for acting on it.<br/>
        /// All the questions in a request are answered in one model inference, so an answer can change when other questions are added, removed or reordered. To compare answers across recordings, send the same questions in the same order. To evaluate several files, send one request per file.
        /// </summary>
        /// <param name="requestPart">
        /// The `request` part: the questions to answer and optional context.
        /// </param>
        /// <param name="file">
        /// The audio file, MP3 or WAV, in a part named `file`.
        /// </param>
        /// <param name="filename">
        /// The audio file, MP3 or WAV, in a part named `file`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HumeAI.AudioDecisions.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.DecisionsResponse> DecisionsCreateAsync(
            global::HumeAI.AudioDecisions.DecisionsRequest requestPart,
            global::System.IO.Stream file,
            string filename,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create decision<br/>
        /// Asks questions about one audio file and returns an answer to each, with the `run_id` of the model run that produced them. Each answer estimates how human raters would respond, so you choose the thresholds for acting on it.<br/>
        /// All the questions in a request are answered in one model inference, so an answer can change when other questions are added, removed or reordered. To compare answers across recordings, send the same questions in the same order. To evaluate several files, send one request per file.
        /// </summary>
        /// <param name="requestPart">
        /// The `request` part: the questions to answer and optional context.
        /// </param>
        /// <param name="file">
        /// The audio file, MP3 or WAV, in a part named `file`.
        /// </param>
        /// <param name="filename">
        /// The audio file, MP3 or WAV, in a part named `file`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HumeAI.AudioDecisions.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.AutoSDKHttpResponse<global::HumeAI.AudioDecisions.DecisionsResponse>> DecisionsCreateAsResponseAsync(
            global::HumeAI.AudioDecisions.DecisionsRequest requestPart,
            global::System.IO.Stream file,
            string filename,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}