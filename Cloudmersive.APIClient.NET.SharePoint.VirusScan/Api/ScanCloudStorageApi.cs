using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client;
using Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Api
{
    public interface IScanCloudStorageApiSync : IApiAccessor
    {
        ScanCloudStorageJobStatusResult ScanCloudStorageGetAsyncJobStatus(string asyncJobID, int operationIndex = 0);
        ApiResponse<ScanCloudStorageJobStatusResult> ScanCloudStorageGetAsyncJobStatusWithHttpInfo(string asyncJobID, int operationIndex = 0);

        CloudStorageVirusScanResult ScanCloudStorageScanAwsS3File(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), int operationIndex = 0);
        ApiResponse<CloudStorageVirusScanResult> ScanCloudStorageScanAwsS3FileWithHttpInfo(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), int operationIndex = 0);

        CloudStorageAdvancedVirusScanResult ScanCloudStorageScanAwsS3FileAdvanced(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0);
        ApiResponse<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanAwsS3FileAdvancedWithHttpInfo(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0);

        CloudStorageVirusScanResult ScanCloudStorageScanAzureBlob(string connectionString, string containerName, string blobPath, int operationIndex = 0);
        ApiResponse<CloudStorageVirusScanResult> ScanCloudStorageScanAzureBlobWithHttpInfo(string connectionString, string containerName, string blobPath, int operationIndex = 0);

        CloudStorageAdvancedVirusScanResult ScanCloudStorageScanAzureBlobAdvanced(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0);
        ApiResponse<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanAzureBlobAdvancedWithHttpInfo(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0);

        ScanCloudStorageBatchJobCreateResult ScanCloudStorageScanAzureBlobAdvancedBatchJob(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0);
        ApiResponse<ScanCloudStorageBatchJobCreateResult> ScanCloudStorageScanAzureBlobAdvancedBatchJobWithHttpInfo(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0);

        CloudStorageVirusScanResult ScanCloudStorageScanGcpStorageFile(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, int operationIndex = 0);
        ApiResponse<CloudStorageVirusScanResult> ScanCloudStorageScanGcpStorageFileWithHttpInfo(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, int operationIndex = 0);

        CloudStorageAdvancedVirusScanResult ScanCloudStorageScanGcpStorageFileAdvanced(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0);
        ApiResponse<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanGcpStorageFileAdvancedWithHttpInfo(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0);

        CloudStorageVirusScanResult ScanCloudStorageScanSharePointOnlineFile(string clientID, string clientSecret, string sharepointDomainName, string siteID, string filePath, string tenantID = default(string), string itemID = default(string), int operationIndex = 0);
        ApiResponse<CloudStorageVirusScanResult> ScanCloudStorageScanSharePointOnlineFileWithHttpInfo(string clientID, string clientSecret, string sharepointDomainName, string siteID, string filePath, string tenantID = default(string), string itemID = default(string), int operationIndex = 0);

        CloudStorageAdvancedVirusScanResult ScanCloudStorageScanSharePointOnlineFileAdvanced(string clientID, string clientSecret, string sharepointDomainName, string siteID, string tenantID = default(string), string filePath = default(string), string itemID = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string restrictFileTypes = default(string), int operationIndex = 0);
        ApiResponse<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanSharePointOnlineFileAdvancedWithHttpInfo(string clientID, string clientSecret, string sharepointDomainName, string siteID, string tenantID = default(string), string filePath = default(string), string itemID = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string restrictFileTypes = default(string), int operationIndex = 0);
    }

    public interface IScanCloudStorageApiAsync : IApiAccessor
    {
        Task<ScanCloudStorageJobStatusResult> ScanCloudStorageGetAsyncJobStatusAsync(string asyncJobID, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<ScanCloudStorageJobStatusResult>> ScanCloudStorageGetAsyncJobStatusWithHttpInfoAsync(string asyncJobID, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<CloudStorageVirusScanResult> ScanCloudStorageScanAwsS3FileAsync(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<CloudStorageVirusScanResult>> ScanCloudStorageScanAwsS3FileWithHttpInfoAsync(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanAwsS3FileAdvancedAsync(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<CloudStorageAdvancedVirusScanResult>> ScanCloudStorageScanAwsS3FileAdvancedWithHttpInfoAsync(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<CloudStorageVirusScanResult> ScanCloudStorageScanAzureBlobAsync(string connectionString, string containerName, string blobPath, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<CloudStorageVirusScanResult>> ScanCloudStorageScanAzureBlobWithHttpInfoAsync(string connectionString, string containerName, string blobPath, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanAzureBlobAdvancedAsync(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<CloudStorageAdvancedVirusScanResult>> ScanCloudStorageScanAzureBlobAdvancedWithHttpInfoAsync(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<ScanCloudStorageBatchJobCreateResult> ScanCloudStorageScanAzureBlobAdvancedBatchJobAsync(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<ScanCloudStorageBatchJobCreateResult>> ScanCloudStorageScanAzureBlobAdvancedBatchJobWithHttpInfoAsync(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<CloudStorageVirusScanResult> ScanCloudStorageScanGcpStorageFileAsync(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<CloudStorageVirusScanResult>> ScanCloudStorageScanGcpStorageFileWithHttpInfoAsync(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanGcpStorageFileAdvancedAsync(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<CloudStorageAdvancedVirusScanResult>> ScanCloudStorageScanGcpStorageFileAdvancedWithHttpInfoAsync(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<CloudStorageVirusScanResult> ScanCloudStorageScanSharePointOnlineFileAsync(string clientID, string clientSecret, string sharepointDomainName, string siteID, string filePath, string tenantID = default(string), string itemID = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<CloudStorageVirusScanResult>> ScanCloudStorageScanSharePointOnlineFileWithHttpInfoAsync(string clientID, string clientSecret, string sharepointDomainName, string siteID, string filePath, string tenantID = default(string), string itemID = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));

        Task<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanSharePointOnlineFileAdvancedAsync(string clientID, string clientSecret, string sharepointDomainName, string siteID, string tenantID = default(string), string filePath = default(string), string itemID = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
        Task<ApiResponse<CloudStorageAdvancedVirusScanResult>> ScanCloudStorageScanSharePointOnlineFileAdvancedWithHttpInfoAsync(string clientID, string clientSecret, string sharepointDomainName, string siteID, string tenantID = default(string), string filePath = default(string), string itemID = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken));
    }

    public interface IScanCloudStorageApi : IScanCloudStorageApiSync, IScanCloudStorageApiAsync
    {
    }

    public partial class ScanCloudStorageApi : IScanCloudStorageApi
    {
        private ExceptionFactory _exceptionFactory = (name, response) => null;

        public ScanCloudStorageApi() : this((string)null) { }

        public ScanCloudStorageApi(string basePath)
        {
            this.Configuration = global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration.MergeConfigurations(
                GlobalConfiguration.Instance,
                new global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration { BasePath = basePath });
            this.Client = new ApiClient(this.Configuration.BasePath);
            this.AsynchronousClient = new ApiClient(this.Configuration.BasePath);
            this.ExceptionFactory = global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration.DefaultExceptionFactory;
        }

        public ScanCloudStorageApi(global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration configuration)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Configuration = global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration.MergeConfigurations(
                GlobalConfiguration.Instance,
                configuration);
            this.Client = new ApiClient(this.Configuration.BasePath);
            this.AsynchronousClient = new ApiClient(this.Configuration.BasePath);
            this.ExceptionFactory = global::Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client.Configuration.DefaultExceptionFactory;
        }

        public ScanCloudStorageApi(ISynchronousClient client, IAsynchronousClient asyncClient, IReadableConfiguration configuration)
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

        // ------ helpers ------

        private void AddDefaultHeaders(RequestOptions o, string[] contentTypes, string[] accepts)
        {
            var ct = ClientUtils.SelectHeaderContentType(contentTypes);
            if (ct != null) o.HeaderParameters.Add("Content-Type", ct);
            var ac = ClientUtils.SelectHeaderAccept(accepts);
            if (ac != null) o.HeaderParameters.Add("Accept", ac);
        }

        private void AddApiKey(RequestOptions o)
        {
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Apikey")))
                o.HeaderParameters.Add("Apikey", this.Configuration.GetApiKeyWithPrefix("Apikey"));
        }

        private void AddAdvancedHeaders(RequestOptions o, bool? allowExecutables, bool? allowInvalidFiles, bool? allowScripts, bool? allowPasswordProtectedFiles, bool? allowMacros, bool? allowXmlExternalEntities, bool? allowInsecureDeserialization, bool? allowHtml, bool? allowUnsafeArchives, bool? allowOleEmbeddedObject, bool? allowUnwantedAction, string options, string restrictFileTypes)
        {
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
        }

        private static readonly string[] _multipartContentTypes = new[] { "multipart/form-data" };
        private static readonly string[] _emptyContentTypes = new string[] { };
        private static readonly string[] _jsonAccepts = new[] { "application/json", "text/json", "application/xml", "text/xml" };

        // ====== Job status ======

        public ScanCloudStorageJobStatusResult ScanCloudStorageGetAsyncJobStatus(string asyncJobID, int operationIndex = 0)
        {
            return ScanCloudStorageGetAsyncJobStatusWithHttpInfo(asyncJobID, operationIndex).Data;
        }

        public ApiResponse<ScanCloudStorageJobStatusResult> ScanCloudStorageGetAsyncJobStatusWithHttpInfo(string asyncJobID, int operationIndex = 0)
        {
            if (asyncJobID == null) throw new ApiException(400, "Missing required parameter 'asyncJobID' when calling ScanCloudStorageApi->ScanCloudStorageGetAsyncJobStatus");
            var o = BuildJobStatusOptions(asyncJobID, operationIndex);
            var r = this.Client.Get<ScanCloudStorageJobStatusResult>("/virus/scan/cloud-storage/batch-job/status", o, this.Configuration);
            ThrowIfException("ScanCloudStorageGetAsyncJobStatus", r);
            return r;
        }

        public async Task<ScanCloudStorageJobStatusResult> ScanCloudStorageGetAsyncJobStatusAsync(string asyncJobID, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            return (await ScanCloudStorageGetAsyncJobStatusWithHttpInfoAsync(asyncJobID, operationIndex, cancellationToken).ConfigureAwait(false)).Data;
        }

        public async Task<ApiResponse<ScanCloudStorageJobStatusResult>> ScanCloudStorageGetAsyncJobStatusWithHttpInfoAsync(string asyncJobID, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (asyncJobID == null) throw new ApiException(400, "Missing required parameter 'asyncJobID' when calling ScanCloudStorageApi->ScanCloudStorageGetAsyncJobStatus");
            var o = BuildJobStatusOptions(asyncJobID, operationIndex);
            var r = await this.AsynchronousClient.GetAsync<ScanCloudStorageJobStatusResult>("/virus/scan/cloud-storage/batch-job/status", o, this.Configuration, cancellationToken).ConfigureAwait(false);
            ThrowIfException("ScanCloudStorageGetAsyncJobStatus", r);
            return r;
        }

        private RequestOptions BuildJobStatusOptions(string asyncJobID, int operationIndex)
        {
            var o = new RequestOptions();
            AddDefaultHeaders(o, _emptyContentTypes, _jsonAccepts);
            o.HeaderParameters.Add("asyncJobID", ClientUtils.ParameterToString(asyncJobID));
            o.Operation = "ScanCloudStorageApi.ScanCloudStorageGetAsyncJobStatus";
            o.OperationIndex = operationIndex;
            AddApiKey(o);
            return o;
        }

        // ====== AWS S3 single ======

        public CloudStorageVirusScanResult ScanCloudStorageScanAwsS3File(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), int operationIndex = 0)
        {
            return ScanCloudStorageScanAwsS3FileWithHttpInfo(accessKey, secretKey, bucketRegion, bucketName, keyName, roleArn, operationIndex).Data;
        }

        public ApiResponse<CloudStorageVirusScanResult> ScanCloudStorageScanAwsS3FileWithHttpInfo(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), int operationIndex = 0)
        {
            ValidateAwsS3Required(accessKey, secretKey, bucketRegion, bucketName, keyName);
            var o = BuildAwsS3Options(accessKey, secretKey, bucketRegion, bucketName, keyName, roleArn, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanAwsS3File");
            var r = this.Client.Post<CloudStorageVirusScanResult>("/virus/scan/cloud-storage/aws-s3/single", o, this.Configuration);
            ThrowIfException("ScanCloudStorageScanAwsS3File", r);
            return r;
        }

        public async Task<CloudStorageVirusScanResult> ScanCloudStorageScanAwsS3FileAsync(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            return (await ScanCloudStorageScanAwsS3FileWithHttpInfoAsync(accessKey, secretKey, bucketRegion, bucketName, keyName, roleArn, operationIndex, cancellationToken).ConfigureAwait(false)).Data;
        }

        public async Task<ApiResponse<CloudStorageVirusScanResult>> ScanCloudStorageScanAwsS3FileWithHttpInfoAsync(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ValidateAwsS3Required(accessKey, secretKey, bucketRegion, bucketName, keyName);
            var o = BuildAwsS3Options(accessKey, secretKey, bucketRegion, bucketName, keyName, roleArn, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanAwsS3File");
            var r = await this.AsynchronousClient.PostAsync<CloudStorageVirusScanResult>("/virus/scan/cloud-storage/aws-s3/single", o, this.Configuration, cancellationToken).ConfigureAwait(false);
            ThrowIfException("ScanCloudStorageScanAwsS3File", r);
            return r;
        }

        // ====== AWS S3 advanced ======

        public CloudStorageAdvancedVirusScanResult ScanCloudStorageScanAwsS3FileAdvanced(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            return ScanCloudStorageScanAwsS3FileAdvancedWithHttpInfo(accessKey, secretKey, bucketRegion, bucketName, keyName, roleArn, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex).Data;
        }

        public ApiResponse<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanAwsS3FileAdvancedWithHttpInfo(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            ValidateAwsS3Required(accessKey, secretKey, bucketRegion, bucketName, keyName);
            var o = BuildAwsS3Options(accessKey, secretKey, bucketRegion, bucketName, keyName, roleArn, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanAwsS3FileAdvanced");
            AddAdvancedHeaders(o, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes);
            var r = this.Client.Post<CloudStorageAdvancedVirusScanResult>("/virus/scan/cloud-storage/aws-s3/single/advanced", o, this.Configuration);
            ThrowIfException("ScanCloudStorageScanAwsS3FileAdvanced", r);
            return r;
        }

        public async Task<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanAwsS3FileAdvancedAsync(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            return (await ScanCloudStorageScanAwsS3FileAdvancedWithHttpInfoAsync(accessKey, secretKey, bucketRegion, bucketName, keyName, roleArn, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex, cancellationToken).ConfigureAwait(false)).Data;
        }

        public async Task<ApiResponse<CloudStorageAdvancedVirusScanResult>> ScanCloudStorageScanAwsS3FileAdvancedWithHttpInfoAsync(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ValidateAwsS3Required(accessKey, secretKey, bucketRegion, bucketName, keyName);
            var o = BuildAwsS3Options(accessKey, secretKey, bucketRegion, bucketName, keyName, roleArn, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanAwsS3FileAdvanced");
            AddAdvancedHeaders(o, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes);
            var r = await this.AsynchronousClient.PostAsync<CloudStorageAdvancedVirusScanResult>("/virus/scan/cloud-storage/aws-s3/single/advanced", o, this.Configuration, cancellationToken).ConfigureAwait(false);
            ThrowIfException("ScanCloudStorageScanAwsS3FileAdvanced", r);
            return r;
        }

        private static void ValidateAwsS3Required(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName)
        {
            if (accessKey == null) throw new ApiException(400, "Missing required parameter 'accessKey' when calling ScanCloudStorageApi");
            if (secretKey == null) throw new ApiException(400, "Missing required parameter 'secretKey' when calling ScanCloudStorageApi");
            if (bucketRegion == null) throw new ApiException(400, "Missing required parameter 'bucketRegion' when calling ScanCloudStorageApi");
            if (bucketName == null) throw new ApiException(400, "Missing required parameter 'bucketName' when calling ScanCloudStorageApi");
            if (keyName == null) throw new ApiException(400, "Missing required parameter 'keyName' when calling ScanCloudStorageApi");
        }

        private RequestOptions BuildAwsS3Options(string accessKey, string secretKey, string bucketRegion, string bucketName, string keyName, string roleArn, int operationIndex, string operationName)
        {
            var o = new RequestOptions();
            AddDefaultHeaders(o, _emptyContentTypes, _jsonAccepts);
            o.HeaderParameters.Add("accessKey", ClientUtils.ParameterToString(accessKey));
            o.HeaderParameters.Add("secretKey", ClientUtils.ParameterToString(secretKey));
            o.HeaderParameters.Add("bucketRegion", ClientUtils.ParameterToString(bucketRegion));
            o.HeaderParameters.Add("bucketName", ClientUtils.ParameterToString(bucketName));
            o.HeaderParameters.Add("keyName", ClientUtils.ParameterToString(keyName));
            if (roleArn != null) o.HeaderParameters.Add("roleArn", ClientUtils.ParameterToString(roleArn));
            o.Operation = operationName;
            o.OperationIndex = operationIndex;
            AddApiKey(o);
            return o;
        }

        // ====== Azure Blob single ======

        public CloudStorageVirusScanResult ScanCloudStorageScanAzureBlob(string connectionString, string containerName, string blobPath, int operationIndex = 0)
        {
            return ScanCloudStorageScanAzureBlobWithHttpInfo(connectionString, containerName, blobPath, operationIndex).Data;
        }

        public ApiResponse<CloudStorageVirusScanResult> ScanCloudStorageScanAzureBlobWithHttpInfo(string connectionString, string containerName, string blobPath, int operationIndex = 0)
        {
            ValidateAzureBlobRequired(connectionString, containerName, blobPath);
            var o = BuildAzureBlobOptions(connectionString, containerName, blobPath, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanAzureBlob");
            var r = this.Client.Post<CloudStorageVirusScanResult>("/virus/scan/cloud-storage/azure-blob/single", o, this.Configuration);
            ThrowIfException("ScanCloudStorageScanAzureBlob", r);
            return r;
        }

        public async Task<CloudStorageVirusScanResult> ScanCloudStorageScanAzureBlobAsync(string connectionString, string containerName, string blobPath, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            return (await ScanCloudStorageScanAzureBlobWithHttpInfoAsync(connectionString, containerName, blobPath, operationIndex, cancellationToken).ConfigureAwait(false)).Data;
        }

        public async Task<ApiResponse<CloudStorageVirusScanResult>> ScanCloudStorageScanAzureBlobWithHttpInfoAsync(string connectionString, string containerName, string blobPath, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ValidateAzureBlobRequired(connectionString, containerName, blobPath);
            var o = BuildAzureBlobOptions(connectionString, containerName, blobPath, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanAzureBlob");
            var r = await this.AsynchronousClient.PostAsync<CloudStorageVirusScanResult>("/virus/scan/cloud-storage/azure-blob/single", o, this.Configuration, cancellationToken).ConfigureAwait(false);
            ThrowIfException("ScanCloudStorageScanAzureBlob", r);
            return r;
        }

        // ====== Azure Blob advanced ======

        public CloudStorageAdvancedVirusScanResult ScanCloudStorageScanAzureBlobAdvanced(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            return ScanCloudStorageScanAzureBlobAdvancedWithHttpInfo(connectionString, containerName, blobPath, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex).Data;
        }

        public ApiResponse<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanAzureBlobAdvancedWithHttpInfo(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            ValidateAzureBlobRequired(connectionString, containerName, blobPath);
            var o = BuildAzureBlobOptions(connectionString, containerName, blobPath, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanAzureBlobAdvanced");
            AddAdvancedHeaders(o, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes);
            var r = this.Client.Post<CloudStorageAdvancedVirusScanResult>("/virus/scan/cloud-storage/azure-blob/single/advanced", o, this.Configuration);
            ThrowIfException("ScanCloudStorageScanAzureBlobAdvanced", r);
            return r;
        }

        public async Task<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanAzureBlobAdvancedAsync(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            return (await ScanCloudStorageScanAzureBlobAdvancedWithHttpInfoAsync(connectionString, containerName, blobPath, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex, cancellationToken).ConfigureAwait(false)).Data;
        }

        public async Task<ApiResponse<CloudStorageAdvancedVirusScanResult>> ScanCloudStorageScanAzureBlobAdvancedWithHttpInfoAsync(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ValidateAzureBlobRequired(connectionString, containerName, blobPath);
            var o = BuildAzureBlobOptions(connectionString, containerName, blobPath, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanAzureBlobAdvanced");
            AddAdvancedHeaders(o, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes);
            var r = await this.AsynchronousClient.PostAsync<CloudStorageAdvancedVirusScanResult>("/virus/scan/cloud-storage/azure-blob/single/advanced", o, this.Configuration, cancellationToken).ConfigureAwait(false);
            ThrowIfException("ScanCloudStorageScanAzureBlobAdvanced", r);
            return r;
        }

        // ====== Azure Blob advanced batch job ======

        public ScanCloudStorageBatchJobCreateResult ScanCloudStorageScanAzureBlobAdvancedBatchJob(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            return ScanCloudStorageScanAzureBlobAdvancedBatchJobWithHttpInfo(connectionString, containerName, blobPath, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex).Data;
        }

        public ApiResponse<ScanCloudStorageBatchJobCreateResult> ScanCloudStorageScanAzureBlobAdvancedBatchJobWithHttpInfo(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            ValidateAzureBlobRequired(connectionString, containerName, blobPath);
            var o = BuildAzureBlobOptions(connectionString, containerName, blobPath, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanAzureBlobAdvancedBatchJob");
            AddAdvancedHeaders(o, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes);
            var r = this.Client.Post<ScanCloudStorageBatchJobCreateResult>("/virus/scan/cloud-storage/azure-blob/single/advanced/batch-job", o, this.Configuration);
            ThrowIfException("ScanCloudStorageScanAzureBlobAdvancedBatchJob", r);
            return r;
        }

        public async Task<ScanCloudStorageBatchJobCreateResult> ScanCloudStorageScanAzureBlobAdvancedBatchJobAsync(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            return (await ScanCloudStorageScanAzureBlobAdvancedBatchJobWithHttpInfoAsync(connectionString, containerName, blobPath, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex, cancellationToken).ConfigureAwait(false)).Data;
        }

        public async Task<ApiResponse<ScanCloudStorageBatchJobCreateResult>> ScanCloudStorageScanAzureBlobAdvancedBatchJobWithHttpInfoAsync(string connectionString, string containerName, string blobPath, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ValidateAzureBlobRequired(connectionString, containerName, blobPath);
            var o = BuildAzureBlobOptions(connectionString, containerName, blobPath, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanAzureBlobAdvancedBatchJob");
            AddAdvancedHeaders(o, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes);
            var r = await this.AsynchronousClient.PostAsync<ScanCloudStorageBatchJobCreateResult>("/virus/scan/cloud-storage/azure-blob/single/advanced/batch-job", o, this.Configuration, cancellationToken).ConfigureAwait(false);
            ThrowIfException("ScanCloudStorageScanAzureBlobAdvancedBatchJob", r);
            return r;
        }

        private static void ValidateAzureBlobRequired(string connectionString, string containerName, string blobPath)
        {
            if (connectionString == null) throw new ApiException(400, "Missing required parameter 'connectionString' when calling ScanCloudStorageApi");
            if (containerName == null) throw new ApiException(400, "Missing required parameter 'containerName' when calling ScanCloudStorageApi");
            if (blobPath == null) throw new ApiException(400, "Missing required parameter 'blobPath' when calling ScanCloudStorageApi");
        }

        private RequestOptions BuildAzureBlobOptions(string connectionString, string containerName, string blobPath, int operationIndex, string operationName)
        {
            var o = new RequestOptions();
            AddDefaultHeaders(o, _emptyContentTypes, _jsonAccepts);
            o.HeaderParameters.Add("connectionString", ClientUtils.ParameterToString(connectionString));
            o.HeaderParameters.Add("containerName", ClientUtils.ParameterToString(containerName));
            o.HeaderParameters.Add("blobPath", ClientUtils.ParameterToString(blobPath));
            o.Operation = operationName;
            o.OperationIndex = operationIndex;
            AddApiKey(o);
            return o;
        }

        // ====== GCP Storage single ======

        public CloudStorageVirusScanResult ScanCloudStorageScanGcpStorageFile(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, int operationIndex = 0)
        {
            return ScanCloudStorageScanGcpStorageFileWithHttpInfo(bucketName, objectName, jsonCredentialFile, operationIndex).Data;
        }

        public ApiResponse<CloudStorageVirusScanResult> ScanCloudStorageScanGcpStorageFileWithHttpInfo(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, int operationIndex = 0)
        {
            ValidateGcpRequired(bucketName, objectName, jsonCredentialFile);
            var o = BuildGcpOptions(bucketName, objectName, jsonCredentialFile, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanGcpStorageFile");
            var r = this.Client.Post<CloudStorageVirusScanResult>("/virus/scan/cloud-storage/gcp-storage/single", o, this.Configuration);
            ThrowIfException("ScanCloudStorageScanGcpStorageFile", r);
            return r;
        }

        public async Task<CloudStorageVirusScanResult> ScanCloudStorageScanGcpStorageFileAsync(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            return (await ScanCloudStorageScanGcpStorageFileWithHttpInfoAsync(bucketName, objectName, jsonCredentialFile, operationIndex, cancellationToken).ConfigureAwait(false)).Data;
        }

        public async Task<ApiResponse<CloudStorageVirusScanResult>> ScanCloudStorageScanGcpStorageFileWithHttpInfoAsync(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ValidateGcpRequired(bucketName, objectName, jsonCredentialFile);
            var o = BuildGcpOptions(bucketName, objectName, jsonCredentialFile, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanGcpStorageFile");
            var r = await this.AsynchronousClient.PostAsync<CloudStorageVirusScanResult>("/virus/scan/cloud-storage/gcp-storage/single", o, this.Configuration, cancellationToken).ConfigureAwait(false);
            ThrowIfException("ScanCloudStorageScanGcpStorageFile", r);
            return r;
        }

        // ====== GCP Storage advanced ======

        public CloudStorageAdvancedVirusScanResult ScanCloudStorageScanGcpStorageFileAdvanced(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            return ScanCloudStorageScanGcpStorageFileAdvancedWithHttpInfo(bucketName, objectName, jsonCredentialFile, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex).Data;
        }

        public ApiResponse<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanGcpStorageFileAdvancedWithHttpInfo(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            ValidateGcpRequired(bucketName, objectName, jsonCredentialFile);
            var o = BuildGcpOptions(bucketName, objectName, jsonCredentialFile, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanGcpStorageFileAdvanced");
            AddAdvancedHeaders(o, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes);
            var r = this.Client.Post<CloudStorageAdvancedVirusScanResult>("/virus/scan/cloud-storage/gcp-storage/single/advanced", o, this.Configuration);
            ThrowIfException("ScanCloudStorageScanGcpStorageFileAdvanced", r);
            return r;
        }

        public async Task<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanGcpStorageFileAdvancedAsync(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            return (await ScanCloudStorageScanGcpStorageFileAdvancedWithHttpInfoAsync(bucketName, objectName, jsonCredentialFile, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes, operationIndex, cancellationToken).ConfigureAwait(false)).Data;
        }

        public async Task<ApiResponse<CloudStorageAdvancedVirusScanResult>> ScanCloudStorageScanGcpStorageFileAdvancedWithHttpInfoAsync(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string options = default(string), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ValidateGcpRequired(bucketName, objectName, jsonCredentialFile);
            var o = BuildGcpOptions(bucketName, objectName, jsonCredentialFile, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanGcpStorageFileAdvanced");
            AddAdvancedHeaders(o, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, options, restrictFileTypes);
            var r = await this.AsynchronousClient.PostAsync<CloudStorageAdvancedVirusScanResult>("/virus/scan/cloud-storage/gcp-storage/single/advanced", o, this.Configuration, cancellationToken).ConfigureAwait(false);
            ThrowIfException("ScanCloudStorageScanGcpStorageFileAdvanced", r);
            return r;
        }

        private static void ValidateGcpRequired(string bucketName, string objectName, System.IO.Stream jsonCredentialFile)
        {
            if (bucketName == null) throw new ApiException(400, "Missing required parameter 'bucketName' when calling ScanCloudStorageApi");
            if (objectName == null) throw new ApiException(400, "Missing required parameter 'objectName' when calling ScanCloudStorageApi");
            if (jsonCredentialFile == null) throw new ApiException(400, "Missing required parameter 'jsonCredentialFile' when calling ScanCloudStorageApi");
        }

        private RequestOptions BuildGcpOptions(string bucketName, string objectName, System.IO.Stream jsonCredentialFile, int operationIndex, string operationName)
        {
            var o = new RequestOptions();
            AddDefaultHeaders(o, _multipartContentTypes, _jsonAccepts);
            o.HeaderParameters.Add("bucketName", ClientUtils.ParameterToString(bucketName));
            o.HeaderParameters.Add("objectName", ClientUtils.ParameterToString(objectName));
            o.FileParameters.Add("jsonCredentialFile", jsonCredentialFile);
            o.Operation = operationName;
            o.OperationIndex = operationIndex;
            AddApiKey(o);
            return o;
        }

        // ====== SharePoint Online single ======

        public CloudStorageVirusScanResult ScanCloudStorageScanSharePointOnlineFile(string clientID, string clientSecret, string sharepointDomainName, string siteID, string filePath, string tenantID = default(string), string itemID = default(string), int operationIndex = 0)
        {
            return ScanCloudStorageScanSharePointOnlineFileWithHttpInfo(clientID, clientSecret, sharepointDomainName, siteID, filePath, tenantID, itemID, operationIndex).Data;
        }

        public ApiResponse<CloudStorageVirusScanResult> ScanCloudStorageScanSharePointOnlineFileWithHttpInfo(string clientID, string clientSecret, string sharepointDomainName, string siteID, string filePath, string tenantID = default(string), string itemID = default(string), int operationIndex = 0)
        {
            ValidateSharePointRequired(clientID, clientSecret, sharepointDomainName, siteID);
            if (filePath == null) throw new ApiException(400, "Missing required parameter 'filePath' when calling ScanCloudStorageApi->ScanCloudStorageScanSharePointOnlineFile");
            var o = BuildSharePointBaseOptions(clientID, clientSecret, sharepointDomainName, siteID, tenantID, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanSharePointOnlineFile");
            o.HeaderParameters.Add("filePath", ClientUtils.ParameterToString(filePath));
            if (itemID != null) o.HeaderParameters.Add("itemID", ClientUtils.ParameterToString(itemID));
            AddApiKey(o);
            var r = this.Client.Post<CloudStorageVirusScanResult>("/virus/scan/cloud-storage/sharepoint-online/site/single", o, this.Configuration);
            ThrowIfException("ScanCloudStorageScanSharePointOnlineFile", r);
            return r;
        }

        public async Task<CloudStorageVirusScanResult> ScanCloudStorageScanSharePointOnlineFileAsync(string clientID, string clientSecret, string sharepointDomainName, string siteID, string filePath, string tenantID = default(string), string itemID = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            return (await ScanCloudStorageScanSharePointOnlineFileWithHttpInfoAsync(clientID, clientSecret, sharepointDomainName, siteID, filePath, tenantID, itemID, operationIndex, cancellationToken).ConfigureAwait(false)).Data;
        }

        public async Task<ApiResponse<CloudStorageVirusScanResult>> ScanCloudStorageScanSharePointOnlineFileWithHttpInfoAsync(string clientID, string clientSecret, string sharepointDomainName, string siteID, string filePath, string tenantID = default(string), string itemID = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ValidateSharePointRequired(clientID, clientSecret, sharepointDomainName, siteID);
            if (filePath == null) throw new ApiException(400, "Missing required parameter 'filePath' when calling ScanCloudStorageApi->ScanCloudStorageScanSharePointOnlineFile");
            var o = BuildSharePointBaseOptions(clientID, clientSecret, sharepointDomainName, siteID, tenantID, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanSharePointOnlineFile");
            o.HeaderParameters.Add("filePath", ClientUtils.ParameterToString(filePath));
            if (itemID != null) o.HeaderParameters.Add("itemID", ClientUtils.ParameterToString(itemID));
            AddApiKey(o);
            var r = await this.AsynchronousClient.PostAsync<CloudStorageVirusScanResult>("/virus/scan/cloud-storage/sharepoint-online/site/single", o, this.Configuration, cancellationToken).ConfigureAwait(false);
            ThrowIfException("ScanCloudStorageScanSharePointOnlineFile", r);
            return r;
        }

        // ====== SharePoint Online advanced ======

        public CloudStorageAdvancedVirusScanResult ScanCloudStorageScanSharePointOnlineFileAdvanced(string clientID, string clientSecret, string sharepointDomainName, string siteID, string tenantID = default(string), string filePath = default(string), string itemID = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            return ScanCloudStorageScanSharePointOnlineFileAdvancedWithHttpInfo(clientID, clientSecret, sharepointDomainName, siteID, tenantID, filePath, itemID, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, restrictFileTypes, operationIndex).Data;
        }

        public ApiResponse<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanSharePointOnlineFileAdvancedWithHttpInfo(string clientID, string clientSecret, string sharepointDomainName, string siteID, string tenantID = default(string), string filePath = default(string), string itemID = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string restrictFileTypes = default(string), int operationIndex = 0)
        {
            ValidateSharePointRequired(clientID, clientSecret, sharepointDomainName, siteID);
            var o = BuildSharePointAdvancedOptions(clientID, clientSecret, sharepointDomainName, siteID, tenantID, filePath, itemID, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, restrictFileTypes, operationIndex);
            var r = this.Client.Post<CloudStorageAdvancedVirusScanResult>("/virus/scan/cloud-storage/sharepoint-online/site/advanced", o, this.Configuration);
            ThrowIfException("ScanCloudStorageScanSharePointOnlineFileAdvanced", r);
            return r;
        }

        public async Task<CloudStorageAdvancedVirusScanResult> ScanCloudStorageScanSharePointOnlineFileAdvancedAsync(string clientID, string clientSecret, string sharepointDomainName, string siteID, string tenantID = default(string), string filePath = default(string), string itemID = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            return (await ScanCloudStorageScanSharePointOnlineFileAdvancedWithHttpInfoAsync(clientID, clientSecret, sharepointDomainName, siteID, tenantID, filePath, itemID, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, restrictFileTypes, operationIndex, cancellationToken).ConfigureAwait(false)).Data;
        }

        public async Task<ApiResponse<CloudStorageAdvancedVirusScanResult>> ScanCloudStorageScanSharePointOnlineFileAdvancedWithHttpInfoAsync(string clientID, string clientSecret, string sharepointDomainName, string siteID, string tenantID = default(string), string filePath = default(string), string itemID = default(string), bool? allowExecutables = default(bool?), bool? allowInvalidFiles = default(bool?), bool? allowScripts = default(bool?), bool? allowPasswordProtectedFiles = default(bool?), bool? allowMacros = default(bool?), bool? allowXmlExternalEntities = default(bool?), bool? allowInsecureDeserialization = default(bool?), bool? allowHtml = default(bool?), bool? allowUnsafeArchives = default(bool?), bool? allowOleEmbeddedObject = default(bool?), bool? allowUnwantedAction = default(bool?), string restrictFileTypes = default(string), int operationIndex = 0, CancellationToken cancellationToken = default(CancellationToken))
        {
            ValidateSharePointRequired(clientID, clientSecret, sharepointDomainName, siteID);
            var o = BuildSharePointAdvancedOptions(clientID, clientSecret, sharepointDomainName, siteID, tenantID, filePath, itemID, allowExecutables, allowInvalidFiles, allowScripts, allowPasswordProtectedFiles, allowMacros, allowXmlExternalEntities, allowInsecureDeserialization, allowHtml, allowUnsafeArchives, allowOleEmbeddedObject, allowUnwantedAction, restrictFileTypes, operationIndex);
            var r = await this.AsynchronousClient.PostAsync<CloudStorageAdvancedVirusScanResult>("/virus/scan/cloud-storage/sharepoint-online/site/advanced", o, this.Configuration, cancellationToken).ConfigureAwait(false);
            ThrowIfException("ScanCloudStorageScanSharePointOnlineFileAdvanced", r);
            return r;
        }

        private static void ValidateSharePointRequired(string clientID, string clientSecret, string sharepointDomainName, string siteID)
        {
            if (clientID == null) throw new ApiException(400, "Missing required parameter 'clientID' when calling ScanCloudStorageApi");
            if (clientSecret == null) throw new ApiException(400, "Missing required parameter 'clientSecret' when calling ScanCloudStorageApi");
            if (sharepointDomainName == null) throw new ApiException(400, "Missing required parameter 'sharepointDomainName' when calling ScanCloudStorageApi");
            if (siteID == null) throw new ApiException(400, "Missing required parameter 'siteID' when calling ScanCloudStorageApi");
        }

        private RequestOptions BuildSharePointBaseOptions(string clientID, string clientSecret, string sharepointDomainName, string siteID, string tenantID, int operationIndex, string operationName)
        {
            var o = new RequestOptions();
            AddDefaultHeaders(o, _emptyContentTypes, _jsonAccepts);
            o.HeaderParameters.Add("clientID", ClientUtils.ParameterToString(clientID));
            o.HeaderParameters.Add("clientSecret", ClientUtils.ParameterToString(clientSecret));
            o.HeaderParameters.Add("sharepointDomainName", ClientUtils.ParameterToString(sharepointDomainName));
            o.HeaderParameters.Add("siteID", ClientUtils.ParameterToString(siteID));
            if (tenantID != null) o.HeaderParameters.Add("tenantID", ClientUtils.ParameterToString(tenantID));
            o.Operation = operationName;
            o.OperationIndex = operationIndex;
            return o;
        }

        private RequestOptions BuildSharePointAdvancedOptions(string clientID, string clientSecret, string sharepointDomainName, string siteID, string tenantID, string filePath, string itemID, bool? allowExecutables, bool? allowInvalidFiles, bool? allowScripts, bool? allowPasswordProtectedFiles, bool? allowMacros, bool? allowXmlExternalEntities, bool? allowInsecureDeserialization, bool? allowHtml, bool? allowUnsafeArchives, bool? allowOleEmbeddedObject, bool? allowUnwantedAction, string restrictFileTypes, int operationIndex)
        {
            var o = BuildSharePointBaseOptions(clientID, clientSecret, sharepointDomainName, siteID, tenantID, operationIndex, "ScanCloudStorageApi.ScanCloudStorageScanSharePointOnlineFileAdvanced");
            if (filePath != null) o.HeaderParameters.Add("filePath", ClientUtils.ParameterToString(filePath));
            if (itemID != null) o.HeaderParameters.Add("itemID", ClientUtils.ParameterToString(itemID));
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
            if (restrictFileTypes != null) o.HeaderParameters.Add("restrictFileTypes", ClientUtils.ParameterToString(restrictFileTypes));
            AddApiKey(o);
            return o;
        }

        private void ThrowIfException(string methodName, IApiResponse response)
        {
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory(methodName, response);
                if (_exception != null) throw _exception;
            }
        }
    }
}
