using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model
{
    /// <summary>
    /// Result of running a website scan.
    /// </summary>
    [DataContract(Name = "WebsiteScanResult")]
    public partial class WebsiteScanResult
    {
        /// <summary>
        /// Type of threat returned; can be None, Malware, Phishing, ForcedDownload, or UnableToConnect.
        /// </summary>
        [DataContract(Name = "WebsiteThreatType")]
        public enum WebsiteThreatTypeEnum
        {
            [EnumMember(Value = "None")]
            None = 1,

            [EnumMember(Value = "Malware")]
            Malware = 2,

            [EnumMember(Value = "Phishing")]
            Phishing = 3,

            [EnumMember(Value = "ForcedDownload")]
            ForcedDownload = 4,

            [EnumMember(Value = "UnableToConnect")]
            UnableToConnect = 5
        }

        public WebsiteScanResult() { }

        public WebsiteScanResult(
            bool cleanResult = default(bool),
            WebsiteThreatTypeEnum? websiteThreatType = default(WebsiteThreatTypeEnum?),
            List<VirusFound> foundViruses = default(List<VirusFound>),
            int websiteHttpResponseCode = default(int))
        {
            this.CleanResult = cleanResult;
            this.WebsiteThreatType = websiteThreatType;
            this.FoundViruses = foundViruses;
            this.WebsiteHttpResponseCode = websiteHttpResponseCode;
        }

        [DataMember(Name = "WebsiteThreatType", EmitDefaultValue = false)]
        public WebsiteThreatTypeEnum? WebsiteThreatType { get; set; }

        [DataMember(Name = "CleanResult", EmitDefaultValue = true)]
        public bool CleanResult { get; set; }

        [DataMember(Name = "FoundViruses", EmitDefaultValue = false)]
        public List<VirusFound> FoundViruses { get; set; }

        [DataMember(Name = "WebsiteHttpResponseCode", EmitDefaultValue = false)]
        public int WebsiteHttpResponseCode { get; set; }
    }
}
