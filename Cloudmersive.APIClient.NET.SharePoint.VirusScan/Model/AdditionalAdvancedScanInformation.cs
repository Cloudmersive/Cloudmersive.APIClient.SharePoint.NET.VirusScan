using System.Runtime.Serialization;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model
{
    /// <summary>
    /// Additional advanced information about the contents of the file scanned.
    /// </summary>
    [DataContract(Name = "AdditionalAdvancedScanInformation")]
    public partial class AdditionalAdvancedScanInformation
    {
        public AdditionalAdvancedScanInformation() { }

        public AdditionalAdvancedScanInformation(
            bool containsJSON = default(bool),
            bool containsXML = default(bool),
            bool containsImage = default(bool),
            string hashSHA1 = default(string),
            string relevantSubfileName = default(string),
            string relevantSubfileHashSHA1 = default(string),
            bool isAuthenticodeSigned = default(bool))
        {
            this.ContainsJSON = containsJSON;
            this.ContainsXML = containsXML;
            this.ContainsImage = containsImage;
            this.HashSHA1 = hashSHA1;
            this.RelevantSubfileName = relevantSubfileName;
            this.RelevantSubfileHashSHA1 = relevantSubfileHashSHA1;
            this.IsAuthenticodeSigned = isAuthenticodeSigned;
        }

        [DataMember(Name = "ContainsJSON", EmitDefaultValue = true)]
        public bool ContainsJSON { get; set; }

        [DataMember(Name = "ContainsXML", EmitDefaultValue = true)]
        public bool ContainsXML { get; set; }

        [DataMember(Name = "ContainsImage", EmitDefaultValue = true)]
        public bool ContainsImage { get; set; }

        [DataMember(Name = "Hash_SHA1", EmitDefaultValue = false)]
        public string HashSHA1 { get; set; }

        [DataMember(Name = "RelevantSubfileName", EmitDefaultValue = false)]
        public string RelevantSubfileName { get; set; }

        [DataMember(Name = "RelevantSubfileHash_SHA1", EmitDefaultValue = false)]
        public string RelevantSubfileHashSHA1 { get; set; }

        [DataMember(Name = "IsAuthenticodeSigned", EmitDefaultValue = true)]
        public bool IsAuthenticodeSigned { get; set; }
    }
}
