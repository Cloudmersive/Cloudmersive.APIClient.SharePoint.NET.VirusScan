using System.Runtime.Serialization;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model
{
    /// <summary>
    /// Virus positively identified.
    /// </summary>
    [DataContract(Name = "VirusFound")]
    public partial class VirusFound
    {
        public VirusFound() { }

        public VirusFound(string fileName = default(string), string virusName = default(string))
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
