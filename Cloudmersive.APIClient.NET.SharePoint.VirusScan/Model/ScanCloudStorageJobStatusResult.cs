using System.Runtime.Serialization;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model
{
    /// <summary>
    /// Status result of an asynchronous cloud storage scan job.
    /// </summary>
    [DataContract(Name = "ScanCloudStorageJobStatusResult")]
    public partial class ScanCloudStorageJobStatusResult
    {
        public ScanCloudStorageJobStatusResult() { }

        public ScanCloudStorageJobStatusResult(
            bool successful = default(bool),
            string asyncJobStatus = default(string),
            string asyncJobID = default(string),
            CloudStorageAdvancedVirusScanResult result = default(CloudStorageAdvancedVirusScanResult),
            string jobDuration = default(string),
            string errorMessage = default(string))
        {
            this.Successful = successful;
            this.AsyncJobStatus = asyncJobStatus;
            this.AsyncJobID = asyncJobID;
            this.Result = result;
            this.JobDuration = jobDuration;
            this.ErrorMessage = errorMessage;
        }

        [DataMember(Name = "Successful", EmitDefaultValue = true)]
        public bool Successful { get; set; }

        [DataMember(Name = "AsyncJobStatus", EmitDefaultValue = false)]
        public string AsyncJobStatus { get; set; }

        [DataMember(Name = "AsyncJobID", EmitDefaultValue = false)]
        public string AsyncJobID { get; set; }

        [DataMember(Name = "Result", EmitDefaultValue = false)]
        public CloudStorageAdvancedVirusScanResult Result { get; set; }

        [DataMember(Name = "JobDuration", EmitDefaultValue = false)]
        public string JobDuration { get; set; }

        [DataMember(Name = "ErrorMessage", EmitDefaultValue = false)]
        public string ErrorMessage { get; set; }
    }
}
