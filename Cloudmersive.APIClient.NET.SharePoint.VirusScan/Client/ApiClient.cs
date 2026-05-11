using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client
{
    /// <summary>
    /// Provides a default HttpClient-based implementation of <see cref="ISynchronousClient"/>
    /// and <see cref="IAsynchronousClient"/>. Has zero NuGet dependencies and uses
    /// <see cref="System.Net.Http.HttpClient"/> for transport and
    /// <see cref="System.Runtime.Serialization.Json.DataContractJsonSerializer"/> for JSON.
    /// </summary>
    public partial class ApiClient : ISynchronousClient, IAsynchronousClient
    {
        private static readonly System.Net.Http.HttpClient _sharedHttpClient = CreateSharedHttpClient();

        private static readonly HashSet<string> _contentHeaderNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Allow",
            "Content-Disposition",
            "Content-Encoding",
            "Content-Language",
            "Content-Length",
            "Content-Location",
            "Content-MD5",
            "Content-Range",
            "Content-Type",
            "Expires",
            "Last-Modified",
        };

        private readonly string _baseUrl;

        public ApiClient() : this((string)null)
        {
        }

        public ApiClient(string basePath)
        {
            _baseUrl = string.IsNullOrEmpty(basePath) ? "https://api.cloudmersive.com" : basePath;
        }

        private static System.Net.Http.HttpClient CreateSharedHttpClient()
        {
            var handler = new HttpClientHandler();
            try
            {
                if (handler.SupportsAutomaticDecompression)
                {
                    handler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                }
            }
            catch
            {
            }

            var client = new System.Net.Http.HttpClient(handler, true);
            client.Timeout = System.Threading.Timeout.InfiniteTimeSpan;
            return client;
        }

        #region ISynchronousClient

        public ApiResponse<T> Get<T>(string path, RequestOptions options, IReadableConfiguration configuration = null)
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Get, path, options, configuration, CancellationToken.None).GetAwaiter().GetResult();
        }

        public ApiResponse<T> Post<T>(string path, RequestOptions options, IReadableConfiguration configuration = null)
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Post, path, options, configuration, CancellationToken.None).GetAwaiter().GetResult();
        }

        public ApiResponse<T> Put<T>(string path, RequestOptions options, IReadableConfiguration configuration = null)
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Put, path, options, configuration, CancellationToken.None).GetAwaiter().GetResult();
        }

        public ApiResponse<T> Delete<T>(string path, RequestOptions options, IReadableConfiguration configuration = null)
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Delete, path, options, configuration, CancellationToken.None).GetAwaiter().GetResult();
        }

        public ApiResponse<T> Head<T>(string path, RequestOptions options, IReadableConfiguration configuration = null)
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Head, path, options, configuration, CancellationToken.None).GetAwaiter().GetResult();
        }

        public ApiResponse<T> Options<T>(string path, RequestOptions options, IReadableConfiguration configuration = null)
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Options, path, options, configuration, CancellationToken.None).GetAwaiter().GetResult();
        }

        public ApiResponse<T> Patch<T>(string path, RequestOptions options, IReadableConfiguration configuration = null)
        {
            return ExecAsync<T>(new System.Net.Http.HttpMethod("PATCH"), path, options, configuration, CancellationToken.None).GetAwaiter().GetResult();
        }

        #endregion

        #region IAsynchronousClient

        public Task<ApiResponse<T>> GetAsync<T>(string path, RequestOptions options, IReadableConfiguration configuration = null, CancellationToken cancellationToken = default(CancellationToken))
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Get, path, options, configuration, cancellationToken);
        }

        public Task<ApiResponse<T>> PostAsync<T>(string path, RequestOptions options, IReadableConfiguration configuration = null, CancellationToken cancellationToken = default(CancellationToken))
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Post, path, options, configuration, cancellationToken);
        }

        public Task<ApiResponse<T>> PutAsync<T>(string path, RequestOptions options, IReadableConfiguration configuration = null, CancellationToken cancellationToken = default(CancellationToken))
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Put, path, options, configuration, cancellationToken);
        }

        public Task<ApiResponse<T>> DeleteAsync<T>(string path, RequestOptions options, IReadableConfiguration configuration = null, CancellationToken cancellationToken = default(CancellationToken))
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Delete, path, options, configuration, cancellationToken);
        }

        public Task<ApiResponse<T>> HeadAsync<T>(string path, RequestOptions options, IReadableConfiguration configuration = null, CancellationToken cancellationToken = default(CancellationToken))
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Head, path, options, configuration, cancellationToken);
        }

        public Task<ApiResponse<T>> OptionsAsync<T>(string path, RequestOptions options, IReadableConfiguration configuration = null, CancellationToken cancellationToken = default(CancellationToken))
        {
            return ExecAsync<T>(System.Net.Http.HttpMethod.Options, path, options, configuration, cancellationToken);
        }

        public Task<ApiResponse<T>> PatchAsync<T>(string path, RequestOptions options, IReadableConfiguration configuration = null, CancellationToken cancellationToken = default(CancellationToken))
        {
            return ExecAsync<T>(new System.Net.Http.HttpMethod("PATCH"), path, options, configuration, cancellationToken);
        }

        #endregion

        private async Task<ApiResponse<T>> ExecAsync<T>(
            System.Net.Http.HttpMethod method,
            string path,
            RequestOptions options,
            IReadableConfiguration configuration,
            CancellationToken cancellationToken)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));

            var config = configuration ?? GlobalConfiguration.Instance;
            var basePath = !string.IsNullOrEmpty(_baseUrl) ? _baseUrl : config.BasePath;

            string opServer = config.GetOperationServerUrl(options.Operation, options.OperationIndex);
            if (!string.IsNullOrEmpty(opServer)) basePath = opServer;

            string url = BuildUrl(basePath, path, options.PathParameters, options.QueryParameters);

            using (var request = new HttpRequestMessage(method, url))
            {
                ApplyHeaders(request, options, config);

                request.Content = BuildContent(options, request);

                var requestTimeout = config.Timeout;
                using (var timeoutCts = requestTimeout > TimeSpan.Zero && requestTimeout != System.Threading.Timeout.InfiniteTimeSpan
                    ? new CancellationTokenSource(requestTimeout)
                    : new CancellationTokenSource())
                using (var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token))
                {
                    HttpResponseMessage response;
                    try
                    {
                        response = await _sharedHttpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, linkedCts.Token).ConfigureAwait(false);
                    }
                    catch (TaskCanceledException) when (timeoutCts.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
                    {
                        throw new ApiException(0, "The HTTP request timed out after " + requestTimeout + ".");
                    }

                    using (response)
                    {
                        return await BuildResponse<T>(response).ConfigureAwait(false);
                    }
                }
            }
        }

        private static string BuildUrl(string basePath, string path, IDictionary<string, string> pathParameters, Multimap<string, string> queryParameters)
        {
            if (string.IsNullOrEmpty(basePath)) basePath = "https://api.cloudmersive.com";

            string resolvedPath = path ?? string.Empty;
            if (pathParameters != null)
            {
                foreach (var kv in pathParameters)
                {
                    resolvedPath = resolvedPath.Replace("{" + kv.Key + "}", Uri.EscapeDataString(kv.Value ?? string.Empty));
                }
            }

            string url = basePath.TrimEnd('/') + (resolvedPath.StartsWith("/") ? resolvedPath : "/" + resolvedPath);

            if (queryParameters != null && queryParameters.Count > 0)
            {
                var sb = new StringBuilder(url);
                bool first = !url.Contains("?");
                sb.Append(first ? '?' : '&');
                bool firstParam = true;
                foreach (var key in queryParameters.Keys)
                {
                    foreach (var val in queryParameters[key])
                    {
                        if (!firstParam) sb.Append('&');
                        sb.Append(Uri.EscapeDataString(key));
                        sb.Append('=');
                        sb.Append(Uri.EscapeDataString(val ?? string.Empty));
                        firstParam = false;
                    }
                }
                url = sb.ToString();
            }

            return url;
        }

        private static void ApplyHeaders(HttpRequestMessage request, RequestOptions options, IReadableConfiguration config)
        {
            if (config.DefaultHeaders != null)
            {
                foreach (var kv in config.DefaultHeaders)
                {
                    if (_contentHeaderNames.Contains(kv.Key)) continue;
                    request.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
                }
            }

            if (!string.IsNullOrEmpty(config.UserAgent))
            {
                request.Headers.TryAddWithoutValidation("User-Agent", config.UserAgent);
            }

            if (options.HeaderParameters != null)
            {
                foreach (var key in options.HeaderParameters.Keys)
                {
                    if (_contentHeaderNames.Contains(key)) continue;
                    foreach (var value in options.HeaderParameters[key])
                    {
                        request.Headers.TryAddWithoutValidation(key, value);
                    }
                }
            }

            if (options.Cookies != null && options.Cookies.Count > 0)
            {
                var cookieHeader = string.Join("; ", options.Cookies.Select(c => c.Name + "=" + c.Value));
                request.Headers.TryAddWithoutValidation("Cookie", cookieHeader);
            }
        }

        private static HttpContent BuildContent(RequestOptions options, HttpRequestMessage request)
        {
            string desiredContentType = null;
            if (options.HeaderParameters != null
                && options.HeaderParameters.TryGetValue("Content-Type", out var ctList)
                && ctList != null && ctList.Count > 0)
            {
                desiredContentType = ctList[0];
            }

            bool hasFiles = options.FileParameters != null && options.FileParameters.Count > 0;
            bool hasFormParams = options.FormParameters != null && options.FormParameters.Count > 0;
            bool isMultipart = hasFiles
                || (desiredContentType != null && desiredContentType.IndexOf("multipart/", StringComparison.OrdinalIgnoreCase) >= 0);

            if (isMultipart)
            {
                var multipart = new MultipartFormDataContent("--------" + Guid.NewGuid().ToString("N"));
                if (hasFiles)
                {
                    foreach (var key in options.FileParameters.Keys)
                    {
                        foreach (var stream in options.FileParameters[key])
                        {
                            if (stream == null) continue;
                            var fileContent = new StreamContent(stream);
                            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                            string fileName = key;
                            if (stream is FileStream fs && !string.IsNullOrEmpty(fs.Name))
                            {
                                fileName = ClientUtils.SanitizeFilename(fs.Name);
                            }
                            multipart.Add(fileContent, key, fileName);
                        }
                    }
                }
                if (hasFormParams)
                {
                    foreach (var kv in options.FormParameters)
                    {
                        multipart.Add(new StringContent(kv.Value ?? string.Empty), kv.Key);
                    }
                }
                return multipart;
            }

            if (hasFormParams)
            {
                return new FormUrlEncodedContent(options.FormParameters);
            }

            if (options.Data != null)
            {
                if (options.Data is string s)
                {
                    var c = new StringContent(s, Encoding.UTF8);
                    if (!string.IsNullOrEmpty(desiredContentType))
                    {
                        c.Headers.ContentType = MediaTypeHeaderValue.Parse(desiredContentType);
                    }
                    return c;
                }
                if (options.Data is byte[] bytes)
                {
                    var c = new ByteArrayContent(bytes);
                    if (!string.IsNullOrEmpty(desiredContentType))
                    {
                        c.Headers.ContentType = MediaTypeHeaderValue.Parse(desiredContentType);
                    }
                    return c;
                }
                if (options.Data is Stream stream)
                {
                    var c = new StreamContent(stream);
                    if (!string.IsNullOrEmpty(desiredContentType))
                    {
                        c.Headers.ContentType = MediaTypeHeaderValue.Parse(desiredContentType);
                    }
                    return c;
                }

                string json = ClientUtils.Serialize(options.Data);
                var jsonContent = new StringContent(json ?? string.Empty, Encoding.UTF8, string.IsNullOrEmpty(desiredContentType) ? "application/json" : StripCharset(desiredContentType));
                return jsonContent;
            }

            return null;
        }

        private static string StripCharset(string mediaType)
        {
            if (string.IsNullOrEmpty(mediaType)) return mediaType;
            int semi = mediaType.IndexOf(';');
            return semi > 0 ? mediaType.Substring(0, semi).Trim() : mediaType.Trim();
        }

        private static async Task<ApiResponse<T>> BuildResponse<T>(HttpResponseMessage response)
        {
            string raw = response.Content != null
                ? await response.Content.ReadAsStringAsync().ConfigureAwait(false)
                : string.Empty;

            var headers = new Multimap<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var h in response.Headers)
            {
                foreach (var v in h.Value) headers.Add(h.Key, v);
            }
            if (response.Content != null)
            {
                foreach (var h in response.Content.Headers)
                {
                    foreach (var v in h.Value) headers.Add(h.Key, v);
                }
            }

            T data;
            try
            {
                if (typeof(T) == typeof(string))
                {
                    data = (T)(object)raw;
                }
                else if (typeof(T) == typeof(byte[]))
                {
                    data = (T)(object)(response.Content != null
                        ? await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false)
                        : new byte[0]);
                }
                else if (typeof(T) == typeof(Stream))
                {
                    var ms = new MemoryStream();
                    if (response.Content != null)
                    {
                        var bytes = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                        ms.Write(bytes, 0, bytes.Length);
                        ms.Position = 0;
                    }
                    data = (T)(object)ms;
                }
                else if (string.IsNullOrEmpty(raw))
                {
                    data = default(T);
                }
                else
                {
                    data = ClientUtils.Deserialize<T>(raw);
                }
            }
            catch (Exception)
            {
                data = default(T);
            }

            return new ApiResponse<T>(response.StatusCode, headers, data, raw);
        }
    }
}
