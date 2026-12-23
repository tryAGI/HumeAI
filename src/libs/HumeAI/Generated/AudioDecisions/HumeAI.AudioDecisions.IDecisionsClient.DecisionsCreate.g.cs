#nullable enable

namespace HumeAI.AudioDecisions
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Create decision<br/>
        /// Asks questions about one or more audio files and returns an answer to each, with the `run_id` of the model run that produced them. Each answer estimates how human raters would respond, so you choose the thresholds for acting on it.<br/>
        /// All the questions in a request are answered together, so an answer can change when other questions are added, removed or reordered. To compare answers across recordings, send the same questions in the same order. To ask the same questions about many files, send one request per file.<br/>
        /// ## Several files<br/>
        /// To compare files, upload each MP3 or WAV file in a part you name, in place of the `file` part, and mark where each one plays by writing its part name in double braces, such as `{{take_a}}`. A marker can go in a question's `instructions`, in a `noul` question's `true` or `false`, or be the whole `description` of a `choice` option, which makes the file that option.<br/>
        /// ```bash<br/>
        /// curl https://api.cloud.hume.ai/v0/decisions/file \<br/>
        ///   -H "X-Hume-Api-Key: $HUME_API_KEY" \<br/>
        ///   -F 'request={"questions":{"natural":{"type":"choice","instructions":"Which take sounds more natural?","criteria":[{"name":"take_a","description":"{{take_a}}"},{"name":"take_b","description":"{{take_b}}"}]}}};type=application/json' \<br/>
        ///   -F take_a=@take_a.wav \<br/>
        ///   -F take_b=@take_b.wav<br/>
        /// ```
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
        /// Asks questions about one or more audio files and returns an answer to each, with the `run_id` of the model run that produced them. Each answer estimates how human raters would respond, so you choose the thresholds for acting on it.<br/>
        /// All the questions in a request are answered together, so an answer can change when other questions are added, removed or reordered. To compare answers across recordings, send the same questions in the same order. To ask the same questions about many files, send one request per file.<br/>
        /// ## Several files<br/>
        /// To compare files, upload each MP3 or WAV file in a part you name, in place of the `file` part, and mark where each one plays by writing its part name in double braces, such as `{{take_a}}`. A marker can go in a question's `instructions`, in a `noul` question's `true` or `false`, or be the whole `description` of a `choice` option, which makes the file that option.<br/>
        /// ```bash<br/>
        /// curl https://api.cloud.hume.ai/v0/decisions/file \<br/>
        ///   -H "X-Hume-Api-Key: $HUME_API_KEY" \<br/>
        ///   -F 'request={"questions":{"natural":{"type":"choice","instructions":"Which take sounds more natural?","criteria":[{"name":"take_a","description":"{{take_a}}"},{"name":"take_b","description":"{{take_b}}"}]}}};type=application/json' \<br/>
        ///   -F take_a=@take_a.wav \<br/>
        ///   -F take_b=@take_b.wav<br/>
        /// ```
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
        /// Asks questions about one or more audio files and returns an answer to each, with the `run_id` of the model run that produced them. Each answer estimates how human raters would respond, so you choose the thresholds for acting on it.<br/>
        /// All the questions in a request are answered together, so an answer can change when other questions are added, removed or reordered. To compare answers across recordings, send the same questions in the same order. To ask the same questions about many files, send one request per file.<br/>
        /// ## Several files<br/>
        /// To compare files, upload each MP3 or WAV file in a part you name, in place of the `file` part, and mark where each one plays by writing its part name in double braces, such as `{{take_a}}`. A marker can go in a question's `instructions`, in a `noul` question's `true` or `false`, or be the whole `description` of a `choice` option, which makes the file that option.<br/>
        /// ```bash<br/>
        /// curl https://api.cloud.hume.ai/v0/decisions/file \<br/>
        ///   -H "X-Hume-Api-Key: $HUME_API_KEY" \<br/>
        ///   -F 'request={"questions":{"natural":{"type":"choice","instructions":"Which take sounds more natural?","criteria":[{"name":"take_a","description":"{{take_a}}"},{"name":"take_b","description":"{{take_b}}"}]}}};type=application/json' \<br/>
        ///   -F take_a=@take_a.wav \<br/>
        ///   -F take_b=@take_b.wav<br/>
        /// ```
        /// </summary>
        /// <param name="request">
        /// The `request` part: the questions to answer and optional context.
        /// </param>
        /// <param name="file">
        /// The audio of a request with one file, MP3 or WAV, in a part named `file`. Do not send it with named files.
        /// </param>
        /// <param name="filename">
        /// The audio of a request with one file, MP3 or WAV, in a part named `file`. Do not send it with named files.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::HumeAI.AudioDecisions.DecisionsResponse> DecisionsCreateAsync(
            global::HumeAI.AudioDecisions.DecisionsRequest request,
            byte[]? file = default,
            string? filename = default,
            global::HumeAI.AudioDecisions.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}