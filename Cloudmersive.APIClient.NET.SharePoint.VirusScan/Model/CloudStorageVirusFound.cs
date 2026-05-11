using System.Runtime.Serialization;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model
{
    /// <summary>
    /// Virus found in a cloud storage scan.
    /// </summary>
    [DataContract(Name = "CloudStorageVirusFound")]
    public partial class CloudStorageVirusFound
    {
        public CloudStorageVirusFound() { }

        public CloudStorageVirusFound(string fileName = default(string), string virusName = default(string))
        {
            this.FileName = fileName;
            this.VirusName = virusName;
        }

        [DataMember(Name = "FileName", EmitDefaultValue = false)]
        public string FileName { get; set; }

        [DataMember(Name = "VirusName", EmitDefaultValue = false)]
        public string VirusName { get; set; }
    }
}
