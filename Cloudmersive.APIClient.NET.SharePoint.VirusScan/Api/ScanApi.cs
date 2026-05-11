using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client;
using Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Api
{
    public interface IScanApiSync : IApiAccessor
    {
        VirusScanResult ScanFile(System.IO.Stream inputFile, int operationIndex = 0);
        ApiResponse<VirusScanResult> ScanFileWithHttpInfo(System.IO.Stream inputFile, int operationIndex = 0);

        VirusScanAdvancedResult ScanFileAdvanced(System.IO.Stream inputFile, string fileName = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0);
        ApiResponse<VirusScanAdvancedResult> ScanFileAdvancedWithHttpInfo(System.IO.Stream inputFile, string fileName = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0);

        WebsiteScanResult ScanWebsite(WebsiteScanRequest input, int operationIndex = 0);
        ApiResponse<WebsiteScanResult> ScanWebsiteWithHttpInfo(WebsiteScanRequest input, int operationIndex = 0);
    }

    public interface IScanApiAsync : IApiAccessor
    {
        Task<VirusScanResult> ScanFileAsync(System.IO.Stream inputFile, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<VirusScanResult>> ScanFileWithHttpInfoAsync(System.IO.Stream inputFile, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<VirusScanAdvancedResult> ScanFileAdvancedAsync(System.IO.Stream inputFile, string fileName = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<VirusScanAdvancedResult>> ScanFileAdvancedWithHttpInfoAsync(System.IO.Stream inputFile, string fileName = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<WebsiteScanResult> ScanWebsiteAsync(WebsiteScanRequest input, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<WebsiteScanResult>> ScanWebsiteWithHttpInfoAsync(WebsiteScanRequest input, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
    }

    public interface IScanApi : IScanApiSync, IScanApiAsync
    {
    }

    public partial class ScanApi : IScanApi
    {
        private ExceptionFactory _exceptionFactory = (name, response) => null;

        public ScanApi() : this((string)null) { }

        public ScanApi(string basePath)
        {
            this.Configuration = global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration.MergeConfigurations(
                GlobalConfiguration.Instance,
                new global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration { BasePath = basePath });
            this.Client = new ApiClient(this.Configuration.BasePath);
            this.AsynchronousClient = new ApiClient(this.Configuration.BasePath);
            this.ExceptionFactory = global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration.DefaultExceptionFactory;
        }

        public ScanApi(global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration configuration)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Configuration = global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration.MergeConfigurations(
                GlobalConfiguration.Instance,
                configuration);
            this.Client = new ApiClient(this.Configuration.BasePath);
            this.AsynchronousClient = new ApiClient(this.Configuration.BasePath);
            this.ExceptionFactory = global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration.DefaultExceptionFactory;
        }

        public ScanApi(ISynchronousClient client, IAsynchronousClient asyncClient, IReadableConfiguration configuration)
        {
            if (client == null) throw new ArgumentNullException("client");
            if (asyncClient == null) throw new ArgumentNullException("asyncClient");
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Client = client;
            this.AsynchronousClient = asyncClient;
            this.Configuration = configuration;
            this.ExceptionFactory = global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration.DefaultExceptionFactory;
        }

        public IAsynchronousClient AsynchronousClient { get; set; }

        public ISynchronousClient Client { get; set; }

        public string GetBasePath()
        {
            return this.Configuration.BasePath;
        }

        public IReadableConfiguration Configuration { get; set; }

        public ExceptionFactory ExceptionFactory
        {
            get
            {
                if (_exceptionFactory != null && _exceptionFactory.GetInvocationList().Length > 1)
                {
                    throw new InvalidOperationException("Multicast delegate for ExceptionFactory is unsupported.");
                }
                return _exceptionFactory;
            }
            set { _exceptionFactory = value; }
        }

        // ----- ScanFile -----

        public VirusScanResult ScanFile(System.IO.Stream inputFile, int operationIndex = 0)
        {
            ApiResponse<VirusScanResult> localVarResponse = ScanFileWithHttpInfo(inputFile);
            return localVarResponse.Data;
        }

        public ApiResponse<VirusScanResult> ScanFileWithHttpInfo(System.IO.Stream inputFile, int operationIndex = 0)
        {
            if (inputFile == null)
                throw new ApiException(400, "Missing required parameter 'inputFile' when calling ScanApi->ScanFile");

            RequestOptions localVarRequestOptions = new RequestOptions();

            string[] _contentTypes = new string[] { "multipart/form-data" };
            string[] _accepts = new string[] { "application/json", "text/json", "application/xml", "text/xml" };

            var localVarContentType = ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null)
                localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null)
                localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.FileParameters.Add("inputFile", inputFile);

            localVarRequestOptions.Operation = "ScanApi.ScanFile";
            localVarRequestOptions.OperationIndex = operationIndex;

            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Apikey")))
                localVarRequestOptions.HeaderParameters.Add("Apikey", this.Configuration.GetApiKeyWithPrefix("Apikey"));

            var localVarResponse = this.Client.Post<VirusScanResult>("/virus/scan/file", localVarRequestOptions, this.Configuration);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ScanFile", localVarResponse);
                if (_exception != null) throw _exception;
            }
            return localVarResponse;
        }

        public async Task<VirusScanResult> ScanFileAsync(System.IO.Stream inputFile, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ApiResponse<VirusScanResult> localVarResponse = await ScanFileWithHttpInfoAsync(inputFile, operationIndex, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        public async Task<ApiResponse<VirusScanResult>> ScanFileWithHttpInfoAsync(System.IO.Stream inputFile, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (inputFile == null)
                throw new ApiException(400, "Missing required parameter 'inputFile' when calling ScanApi->ScanFile");

            RequestOptions localVarRequestOptions = new RequestOptions();

            string[] _contentTypes = new string[] { "multipart/form-data" };
            string[] _accepts = new string[] { "application/json", "text/json", "application/xml", "text/xml" };

            var localVarContentType = ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null)
                localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null)
                localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.FileParameters.Add("inputFile", inputFile);

            localVarRequestOptions.Operation = "ScanApi.ScanFile";
            localVarRequestOptions.OperationIndex = operationIndex;

            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Apikey")))
                localVarRequestOptions.HeaderParameters.Add("Apikey", this.Configuration.GetApiKeyWithPrefix("Apikey"));

            var localVarResponse = await this.AsynchronousClient.PostAsync<VirusScanResult>("/virus/scan/file", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ScanFile", localVarResponse);
                if (_exception != null) throw _exception;
            }
            return localVarResponse;
        }

        // ----- ScanFileAdvanced -----

        public VirusScanAdvancedResult ScanFileAdvanced(System.IO.Stream inputFile, string fileName = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            ApiResponse<VirusScanAdvancedResult> localVarResponse = ScanFileAdvancedWithHttpInfo(inputFile, fileName, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes);
            return localVarResponse.Data;
        }

        public ApiResponse<VirusScanAdvancedResult> ScanFileAdvancedWithHttpInfo(System.IO.Stream inputFile, string fileName = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            if (inputFile == null)
                throw new ApiException(400, "Missing required parameter 'inputFile' when calling ScanApi->ScanFileAdvanced");

            RequestOptions localVarRequestOptions = BuildAdvancedFileScanOptions(inputFile, fileName, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex);

            var localVarResponse = this.Client.Post<VirusScanAdvancedResult>("/virus/scan/file/advanced", localVarRequestOptions, this.Configuration);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ScanFileAdvanced", localVarResponse);
                if (_exception != null) throw _exception;
            }
            return localVarResponse;
        }

        public async Task<VirusScanAdvancedResult> ScanFileAdvancedAsync(System.IO.Stream inputFile, string fileName = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ApiResponse<VirusScanAdvancedResult> localVarResponse = await ScanFileAdvancedWithHttpInfoAsync(inputFile, fileName, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        public async Task<ApiResponse<VirusScanAdvancedResult>> ScanFileAdvancedWithHttpInfoAsync(System.IO.Stream inputFile, string fileName = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (inputFile == null)
                throw new ApiException(400, "Missing required parameter 'inputFile' when calling ScanApi->ScanFileAdvanced");

            RequestOptions localVarRequestOptions = BuildAdvancedFileScanOptions(inputFile, fileName, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex);

            var localVarResponse = await this.AsynchronousClient.PostAsync<VirusScanAdvancedResult>("/virus/scan/file/advanced", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ScanFileAdvanced", localVarResponse);
                if (_exception != null) throw _exception;
            }
            return localVarResponse;
        }

        private RequestOptions BuildAdvancedFileScanOptions(System.IO.Stream inputFile, string fileName, bool? allowExecutables, bool? allowInvalidFiles, bool? allowScripts, bool? allowPasswordProtectedFiles, bool? allowMacros, bool? allowXmlExternalEntities, bool? allowInsecureDeserialization, bool? allowHtml, bool? allowUnsafeArchives, bool? allowOleEmbeddedObject, bool? allowUnwantedAction, string options, string restrictFileTypes, int operationIndex)
        {
            RequestOptions o = new RequestOptions();

            string[] _contentTypes = new string[] { "multipart/form-data" };
            string[] _accepts = new string[] { "application/json", "text/json", "application/xml", "text/xml" };

            var localVarContentType = ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) o.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) o.HeaderParameters.Add("Accept", localVarAccept);

            if (fileName != null) o.HeaderParameters.Add("fileName", ClientUtils.ParameterToString(fileName));
            if (allowExecutables != null) o.HeaderParameters.Add("allowExecutables", ClientUtils.ParameterToString(allowExecutables));
            if (allowInvalidFiles != null) o.HeaderParameters.Add("allowInvalidFiles", ClientUtils.ParameterToString(allowInvalidFiles));
            if (allowScripts != null) o.HeaderParameters.Add("allowScripts", ClientUtils.ParameterToString(allowScripts));
            if (allowPasswordProtectedFiles != null) o.HeaderParameters.Add("allowPasswordProtectedFiles", ClientUtils.ParameterToString(allowPasswordProtectedFiles));
            if (allowMacros != null) o.HeaderParameters.Add("allowMacros", ClientUtils.ParameterToString(allowMacros));
            if (allowXmlExternalEntities != null) o.HeaderParameters.Add("allowXmlExternalEntities", ClientUtils.ParameterToString(allowXmlExternalEntities));
            if (allowInsecureDeserialization != null) o.HeaderParameters.Add("allowInsecureDeserialization", ClientUtils.ParameterToString(allowInsecureDeserialization));
            if (allowHtml != null) o.HeaderParameters.Add("allowHtml", ClientUtils.ParameterToString(allowHtml));
            if (allowUnsafeArchives != null) o.HeaderParameters.Add("allowUnsafeArchives", ClientUtils.ParameterToString(allowUnsafeArchives));
            if (allowOleEmbeddedObject != null) o.HeaderParameters.Add("allowOleEmbeddedObject", ClientUtils.ParameterToString(allowOleEmbeddedObject));
            if (allowUnwantedAction != null) o.HeaderParameters.Add("allowUnwantedAction", ClientUtils.ParameterToString(allowUnwantedAction));
            if (options != null) o.HeaderParameters.Add("options", ClientUtils.ParameterToString(options));
            if (restrictFileTypes != null) o.HeaderParameters.Add("restrictFileTypes", ClientUtils.ParameterToString(restrictFileTypes));

            o.FileParameters.Add("inputFile", inputFile);

            o.Operation = "ScanApi.ScanFileAdvanced";
            o.OperationIndex = operationIndex;

            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Apikey")))
                o.HeaderParameters.Add("Apikey", this.Configuration.GetApiKeyWithPrefix("Apikey"));

            return o;
        }

        // ----- ScanWebsite -----

        public WebsiteScanResult ScanWebsite(WebsiteScanRequest input, int operationIndex = 0)
        {
            ApiResponse<WebsiteScanResult> localVarResponse = ScanWebsiteWithHttpInfo(input);
            return localVarResponse.Data;
        }

        public ApiResponse<WebsiteScanResult> ScanWebsiteWithHttpInfo(WebsiteScanRequest input, int operationIndex = 0)
        {
            if (input == null)
                throw new ApiException(400, "Missing required parameter 'input' when calling ScanApi->ScanWebsite");

            RequestOptions localVarRequestOptions = BuildScanWebsiteOptions(input, operationIndex);

            var localVarResponse = this.Client.Post<WebsiteScanResult>("/virus/scan/website", localVarRequestOptions, this.Configuration);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ScanWebsite", localVarResponse);
                if (_exception != null) throw _exception;
            }
            return localVarResponse;
        }

        public async Task<WebsiteScanResult> ScanWebsiteAsync(WebsiteScanRequest input, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ApiResponse<WebsiteScanResult> localVarResponse = await ScanWebsiteWithHttpInfoAsync(input, operationIndex, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        public async Task<ApiResponse<WebsiteScanResult>> ScanWebsiteWithHttpInfoAsync(WebsiteScanRequest input, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (input == null)
                throw new ApiException(400, "Missing required parameter 'input' when calling ScanApi->ScanWebsite");

            RequestOptions localVarRequestOptions = BuildScanWebsiteOptions(input, operationIndex);

            var localVarResponse = await this.AsynchronousClient.PostAsync<WebsiteScanResult>("/virus/scan/website", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ScanWebsite", localVarResponse);
                if (_exception != null) throw _exception;
            }
            return localVarResponse;
        }

        private RequestOptions BuildScanWebsiteOptions(WebsiteScanRequest input, int operationIndex)
        {
            RequestOptions o = new RequestOptions();

            string[] _contentTypes = new string[] { "application/json", "text/json", "application/xml", "text/xml", "application/x-www-form-urlencoded" };
            string[] _accepts = new string[] { "application/json", "text/json", "application/xml", "text/xml" };

            var localVarContentType = ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) o.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) o.HeaderParameters.Add("Accept", localVarAccept);

            o.Data = input;

            o.Operation = "ScanApi.ScanWebsite";
            o.OperationIndex = operationIndex;

            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Apikey")))
                o.HeaderParameters.Add("Apikey", this.Configuration.GetApiKeyWithPrefix("Apikey"));

            return o;
        }
    }
}
