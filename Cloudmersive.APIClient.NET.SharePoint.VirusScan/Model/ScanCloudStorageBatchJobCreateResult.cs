using System.Runtime.Serialization;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model
{
    /// <summary>
    /// Result of creating a cloud storage batch scan job.
    /// </summary>
    [DataContract(Name = "ScanCloudStorageBatchJobCreateResult")]
    public partial class ScanCloudStorageBatchJobCreateResult
    {
        public ScanCloudStorageBatchJobCreateResult() { }

        public ScanCloudStorageBatchJobCreateResult(bool successful = default(bool), string asyncJobID = default(string))
        {
            this.Successful = successful;
            this.AsyncJobID = asyncJobID;
        }

        [DataMember(Name = "Successful", EmitDefaultValue = true)]
        public bool Successful { get; set; }

        [DataMember(Name = "AsyncJobID", EmitDefaultValue = false)]
        public string AsyncJobID { get; set; }
    }
}
