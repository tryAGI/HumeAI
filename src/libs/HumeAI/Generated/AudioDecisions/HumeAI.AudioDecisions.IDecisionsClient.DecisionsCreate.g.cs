#nullable enable

namespace HumeAI.AudioDecisions
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Create decision<br/>
        /// Asks questions about one or more audio files and returns an answer to each, with the `run_id` of the model run that produced them. Each answer estimates how human raters would respond, so you choose the thresholds for acting on it.<br/>
        /// All the questions in a request are answered together, so an answer can change when other questions are added, removed or reordered. To compare answers across recordings, send the same questions in the same order. To ask the same questions about many files, send one request per file.<br/>
        /// ## Audio<br/>
        /// Send MP3, WAV, or raw mono PCM in the `file` part. For raw PCM, set the `file` part's `Content-Type` to `audio/pcm` with both `rate` (16000, 44100, or 48000 Hz) and `channels=1`. Send headerless signed 16-bit little-endian mono samples. Capture microphone audio in mono. The model uses one channel, and mono PCM uses half the bandwidth of stereo at the same sample rate. For stereo recordings, downmix to mono before sending raw PCM or upload a WAV or MP3 file. Setting `channels=1` alone does not convert stereo samples to mono.<br/>
        /// This example sends `clip.pcm`, a mono recording at 16 kHz.<br/>
        /// ```bash<br/>
        /// curl https://api.cloud.hume.ai/v0/decisions/file \<br/>
        ///   -H "X-Hume-Api-Key: $HUME_API_KEY" \<br/>
        ///   -F 'request={"questions":{"q":{"type":"noul","instructions":"Is the speaker laughing?"}}};type=application/json' \<br/>
        ///   -F 'file=@clip.pcm;type=audio/pcm;rate=16000;channels=1'<br/>
        /// ```<br/>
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
        /// ## Audio<br/>
        /// Send MP3, WAV, or raw mono PCM in the `file` part. For raw PCM, set the `file` part's `Content-Type` to `audio/pcm` with both `rate` (16000, 44100, or 48000 Hz) and `channels=1`. Send headerless signed 16-bit little-endian mono samples. Capture microphone audio in mono. The model uses one channel, and mono PCM uses half the bandwidth of stereo at the same sample rate. For stereo recordings, downmix to mono before sending raw PCM or upload a WAV or MP3 file. Setting `channels=1` alone does not convert stereo samples to mono.<br/>
        /// This example sends `clip.pcm`, a mono recording at 16 kHz.<br/>
        /// ```bash<br/>
        /// curl https://api.cloud.hume.ai/v0/decisions/file \<br/>
        ///   -H "X-Hume-Api-Key: $HUME_API_KEY" \<br/>
        ///   -F 'request={"questions":{"q":{"type":"noul","instructions":"Is the speaker laughing?"}}};type=application/json' \<br/>
        ///   -F 'file=@clip.pcm;type=audio/pcm;rate=16000;channels=1'<br/>
        /// ```<br/>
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
        /// ## Audio<br/>
        /// Send MP3, WAV, or raw mono PCM in the `file` part. For raw PCM, set the `file` part's `Content-Type` to `audio/pcm` with both `rate` (16000, 44100, or 48000 Hz) and `channels=1`. Send headerless signed 16-bit little-endian mono samples. Capture microphone audio in mono. The model uses one channel, and mono PCM uses half the bandwidth of stereo at the same sample rate. For stereo recordings, downmix to mono before sending raw PCM or upload a WAV or MP3 file. Setting `channels=1` alone does not convert stereo samples to mono.<br/>
        /// This example sends `clip.pcm`, a mono recording at 16 kHz.<br/>
        /// ```bash<br/>
        /// curl https://api.cloud.hume.ai/v0/decisions/file \<br/>
        ///   -H "X-Hume-Api-Key: $HUME_API_KEY" \<br/>
        ///   -F 'request={"questions":{"q":{"type":"noul","instructions":"Is the speaker laughing?"}}};type=application/json' \<br/>
        ///   -F 'file=@clip.pcm;type=audio/pcm;rate=16000;channels=1'<br/>
        /// ```<br/>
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
        /// The audio of a request with one file: an MP3, WAV, or raw mono PCM recording. For PCM, set the part’s content type to `audio/pcm` with `rate` and `channels=1`. Do not send it with named files.
        /// </param>
        /// <param name="filename">
        /// The audio of a request with one file: an MP3, WAV, or raw mono PCM recording. For PCM, set the part’s content type to `audio/pcm` with `rate` and `channels=1`. Do not send it with named files.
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