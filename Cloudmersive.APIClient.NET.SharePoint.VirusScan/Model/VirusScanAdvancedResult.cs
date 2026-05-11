using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model
{
    /// <summary>
    /// Advanced Result of running a virus scan, including viruses, threats, and content verification.
    /// </summary>
    [DataContract(Name = "VirusScanAdvancedResult")]
    public partial class VirusScanAdvancedResult
    {
        public VirusScanAdvancedResult() { }

        public VirusScanAdvancedResult(
            bool cleanResult = default(bool),
            bool containsExecutable = default(bool),
            bool containsInvalidFile = default(bool),
            bool containsScript = default(bool),
            bool containsPasswordProtectedFile = default(bool),
            bool containsRestrictedFileFormat = default(bool),
            bool containsMacros = default(bool),
            bool containsXmlExternalEntities = default(bool),
            bool containsInsecureDeserialization = default(bool),
            bool containsHtml = default(bool),
            bool containsUnsafeArchive = default(bool),
            bool containsOleEmbeddedObject = default(bool),
            bool containsUnwantedAction = default(bool),
            string verifiedFileFormat = default(string),
            List<VirusFound> foundViruses = default(List<VirusFound>),
            AdditionalAdvancedScanInformation contentInformation = default(AdditionalAdvancedScanInformation))
        {
            this.CleanResult = cleanResult;
            this.ContainsExecutable = containsExecutable;
            this.ContainsInvalidFile = containsInvalidFile;
            this.ContainsScript = containsScript;
            this.ContainsPasswordProtectedFile = containsPasswordProtectedFile;
            this.ContainsRestrictedFileFormat = containsRestrictedFileFormat;
            this.ContainsMacros = containsMacros;
            this.ContainsXmlExternalEntities = containsXmlExternalEntities;
            this.ContainsInsecureDeserialization = containsInsecureDeserialization;
            this.ContainsHtml = containsHtml;
            this.ContainsUnsafeArchive = containsUnsafeArchive;
            this.ContainsOleEmbeddedObject = containsOleEmbeddedObject;
            this.ContainsUnwantedAction = containsUnwantedAction;
            this.VerifiedFileFormat = verifiedFileFormat;
            this.FoundViruses = foundViruses;
            this.ContentInformation = contentInformation;
        }

        [DataMember(Name = "CleanResult", EmitDefaultValue = true)]
        public bool CleanResult { get; set; }

        [DataMember(Name = "ContainsExecutable", EmitDefaultValue = true)]
        public bool ContainsExecutable { get; set; }

        [DataMember(Name = "ContainsInvalidFile", EmitDefaultValue = true)]
        public bool ContainsInvalidFile { get; set; }

        [DataMember(Name = "ContainsScript", EmitDefaultValue = true)]
        public bool ContainsScript { get; set; }

        [DataMember(Name = "ContainsPasswordProtectedFile", EmitDefaultValue = true)]
        public bool ContainsPasswordProtectedFile { get; set; }

        [DataMember(Name = "ContainsRestrictedFileFormat", EmitDefaultValue = true)]
        public bool ContainsRestrictedFileFormat { get; set; }

        [DataMember(Name = "ContainsMacros", EmitDefaultValue = true)]
        public bool ContainsMacros { get; set; }

        [DataMember(Name = "ContainsXmlExternalEntities", EmitDefaultValue = true)]
        public bool ContainsXmlExternalEntities { get; set; }

        [DataMember(Name = "ContainsInsecureDeserialization", EmitDefaultValue = true)]
        public bool ContainsInsecureDeserialization { get; set; }

        [DataMember(Name = "ContainsHtml", EmitDefaultValue = true)]
        public bool ContainsHtml { get; set; }

        [DataMember(Name = "ContainsUnsafeArchive", EmitDefaultValue = true)]
        public bool ContainsUnsafeArchive { get; set; }

        [DataMember(Name = "ContainsOleEmbeddedObject", EmitDefaultValue = true)]
        public bool ContainsOleEmbeddedObject { get; set; }

        [DataMember(Name = "ContainsUnwantedAction", EmitDefaultValue = true)]
        public bool ContainsUnwantedAction { get; set; }

        [DataMember(Name = "VerifiedFileFormat", EmitDefaultValue = false)]
        public string VerifiedFileFormat { get; set; }

        [DataMember(Name = "FoundViruses", EmitDefaultValue = false)]
        public List<VirusFound> FoundViruses { get; set; }

        [DataMember(Name = "ContentInformation", EmitDefaultValue = false)]
        public AdditionalAdvancedScanInformation ContentInformation { get; set; }
    }
}
