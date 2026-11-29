using System.ComponentModel.DataAnnotations;
using System;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class ForceUpdateVersion
    {
        [Key]
        public int VersionId { get; set; }

        public string? AndroidVersion { get; set; }

        public string? IosVersion { get; set; }

        public string? AndroidBuildNumber { get; set; }

        public string? IosBuildNumber { get; set; }

        public bool IsActive { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string? AppStoreURL { get; set; }

        public string? PlaystoreURL { get; set; }

        public DateTime? ReleaseDate { get; set; }
        public string? AndroidBuildNumberOptional { get; set; }
        public string? AndroidVersionOptional { get; set; }
        public string? IosBuildNumberOptional { get; set; }
        public string? IosVersionOptional { get; set; }
    }
}