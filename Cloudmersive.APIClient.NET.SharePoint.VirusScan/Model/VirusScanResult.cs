using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model
{
    /// <summary>
    /// Result of running a virus scan.
    /// </summary>
    [DataContract(Name = "VirusScanResult")]
    public partial class VirusScanResult
    {
        public VirusScanResult() { }

        public VirusScanResult(bool cleanResult = default(bool), List<VirusFound> foundViruses = default(List<VirusFound>))
        {
            this.CleanResult = cleanResult;
            this.FoundViruses = foundViruses;
        }

        [DataMember(Name = "CleanResult", EmitDefaultValue = true)]
        public bool CleanResult { get; set; }

        [DataMember(Name = "FoundViruses", EmitDefaultValue = false)]
        public List<VirusFound> FoundViruses { get; set; }
    }
}
