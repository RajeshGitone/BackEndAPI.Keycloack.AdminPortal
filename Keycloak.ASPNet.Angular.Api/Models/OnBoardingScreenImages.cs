using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class OnBoardingScreenImages
    {
        [Key]
        public int Id { get; set; }
        public int? OrderNo { get; set; }
        public bool IsActive { get; set; }
        public string? Title { get; set; } = String.Empty;
        public string? Ar_Title { get; set; } = String.Empty;
        public string? Description { get; set; } = String.Empty;
        public string? Ar_Description { get; set; } = String.Empty;
        public string? Img_Path { get; set; } = String.Empty;
        public string? Img_File { get; set; } = String.Empty;

        [StringLength(250)]
        public string? DocFileName { get; set; } = String.Empty;

        [StringLength(150)]
        public string? DocContentType { get; set; } = String.Empty;
        public int? DocLength { get; set; }
        public byte[]? Doc { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string? UpdatedBy { get; set; }
    }
}