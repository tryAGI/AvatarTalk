#nullable enable

namespace AvatarTalk
{
    public partial interface IAvatarTalkClient
    {
        /// <summary>
        /// Request video via Lightning Network (audio)<br/>
        /// Request an avatar video generation using Bitcoin Lightning Network payment.<br/>
        /// Submit an audio file to generate a Lightning invoice for payment.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AvatarTalk.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::AvatarTalk.LightningInvoiceResponse> RequestVideoByAudioAsync(

            global::AvatarTalk.RequestVideoByAudioRequest request,
            global::AvatarTalk.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Request video via Lightning Network (audio)<br/>
        /// Request an avatar video generation using Bitcoin Lightning Network payment.<br/>
        /// Submit an audio file to generate a Lightning invoice for payment.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AvatarTalk.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::AvatarTalk.AutoSDKHttpResponse<global::AvatarTalk.LightningInvoiceResponse>> RequestVideoByAudioAsResponseAsync(

            global::AvatarTalk.RequestVideoByAudioRequest request,
            global::AvatarTalk.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Request video via Lightning Network (audio)<br/>
        /// Request an avatar video generation using Bitcoin Lightning Network payment.<br/>
        /// Submit an audio file to generate a Lightning invoice for payment.
        /// </summary>
        /// <param name="audio">
        /// Audio file for avatar lip-sync
        /// </param>
        /// <param name="audioname">
        /// Audio file for avatar lip-sync
        /// </param>
        /// <param name="avatar">
        /// Avatar name to use
        /// </param>
        /// <param name="emotion">
        /// Emotion state for the avatar
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::AvatarTalk.LightningInvoiceResponse> RequestVideoByAudioAsync(
            byte[] audio,
            string audioname,
            string avatar,
            string? emotion = default,
            global::AvatarTalk.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Request video via Lightning Network (audio)<br/>
        /// Request an avatar video generation using Bitcoin Lightning Network payment.<br/>
        /// Submit an audio file to generate a Lightning invoice for payment.
        /// </summary>
        /// <param name="audio">
        /// Audio file for avatar lip-sync
        /// </param>
        /// <param name="audioname">
        /// Audio file for avatar lip-sync
        /// </param>
        /// <param name="avatar">
        /// Avatar name to use
        /// </param>
        /// <param name="emotion">
        /// Emotion state for the avatar
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AvatarTalk.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::AvatarTalk.LightningInvoiceResponse> RequestVideoByAudioAsync(
            global::System.IO.Stream audio,
            string audioname,
            string avatar,
            string? emotion = default,
            global::AvatarTalk.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Request video via Lightning Network (audio)<br/>
        /// Request an avatar video generation using Bitcoin Lightning Network payment.<br/>
        /// Submit an audio file to generate a Lightning invoice for payment.
        /// </summary>
        /// <param name="audio">
        /// Audio file for avatar lip-sync
        /// </param>
        /// <param name="audioname">
        /// Audio file for avatar lip-sync
        /// </param>
        /// <param name="avatar">
        /// Avatar name to use
        /// </param>
        /// <param name="emotion">
        /// Emotion state for the avatar
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AvatarTalk.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::AvatarTalk.AutoSDKHttpResponse<global::AvatarTalk.LightningInvoiceResponse>> RequestVideoByAudioAsResponseAsync(
            global::System.IO.Stream audio,
            string audioname,
            string avatar,
            string? emotion = default,
            global::AvatarTalk.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Request video via Lightning Network (audio)<br/>
        /// Request an avatar video generation using Bitcoin Lightning Network payment.<br/>
        /// Submit an audio file to generate a Lightning invoice for payment.
        /// </summary>
        /// <param name="audio">
        /// The memory to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// Audio file for avatar lip-sync
        /// </param>
        /// <param name="avatar">
        /// Avatar name to use
        /// </param>
        /// <param name="emotion">
        /// Emotion state for the avatar
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AvatarTalk.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::AvatarTalk.LightningInvoiceResponse> RequestVideoByAudioAsync(
            global::System.ReadOnlyMemory<byte> audio,
            string audioname,
            string avatar,
            string? emotion = default,
            global::AvatarTalk.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Request video via Lightning Network (audio)<br/>
        /// Request an avatar video generation using Bitcoin Lightning Network payment.<br/>
        /// Submit an audio file to generate a Lightning invoice for payment.
        /// </summary>
        /// <param name="audio">
        /// The sequence to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// Audio file for avatar lip-sync
        /// </param>
        /// <param name="avatar">
        /// Avatar name to use
        /// </param>
        /// <param name="emotion">
        /// Emotion state for the avatar
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::AvatarTalk.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::AvatarTalk.LightningInvoiceResponse> RequestVideoByAudioAsync(
            global::System.Buffers.ReadOnlySequence<byte> audio,
            string audioname,
            string avatar,
            string? emotion = default,
            global::AvatarTalk.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}