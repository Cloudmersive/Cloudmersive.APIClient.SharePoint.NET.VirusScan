using System.Runtime.Serialization;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model
{
    /// <summary>
    /// Request to scan a website for malicious content.
    /// </summary>
    [DataContract(Name = "WebsiteScanRequest")]
    public partial class WebsiteScanRequest
    {
        public WebsiteScanRequest() { }

        public WebsiteScanRequest(string url = default(string))
        {
            this.Url = url;
        }

        [DataMember(Name = "Url", EmitDefaultValue = false)]
        public string Url { get; set; }
    }
}
