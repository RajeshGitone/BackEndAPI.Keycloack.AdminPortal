namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class OnBoardingScreenImagesDto
    {
        // Unique identifier for the image (required)
        public int Id { get; set; }

        // Sequence number for ordering (optional)
        public int? OrderNo { get; set; }

        // Indicates if the image is active (required)
        public bool IsActive { get; set; }

        // Title of the image (optional)
        public string? Title { get; set; }

        // Arabic title of the image (optional)
        public string? Ar_Title { get; set; }

        // Description of the image (optional)
        public string? Description { get; set; }

        // Arabic description of the image (optional)
        public string? Ar_Description { get; set; }

        // Path to the image (optional)
        public string? Img_Path { get; set; }

        // Name of the image file (optional)
        public string? Img_File { get; set; }

        // Document file name (optional)
        public string? DocFileName { get; set; }

        // Content type of the document (optional)
        public string? DocContentType { get; set; }

        // Length of the document (optional)
        public int? DocLength { get; set; }

        // Document content (optional)
        public byte[]? Doc { get; set; }

        // Created date and time (optional)
        public DateTime? CreatedDateTime { get; set; }

        // Created by user (optional)
        public string? CreatedBy { get; set; }

        // Updated date and time (optional)
        public DateTime? UpdatedDateTime { get; set; }

        // Updated by user (optional)
        public string? UpdatedBy { get; set; }
    }
}
