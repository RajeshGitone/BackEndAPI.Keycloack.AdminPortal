public class UpdateRequestInstructionsDto
{
    public string? Description { get; set; }
    public string? Ar_Description { get; set; }
    public bool? IsActive { get; set; }
    public int? CityId { get; set; }
    public string? Img_Path { get; set; }
    public string? DocFileName { get; set; }
    public string? DocContentType { get; set; }
    public byte[]? Doc { get; set; }
    public DateTime? UpdatedDateTime { get; set; } = DateTime.UtcNow;
    public string? UpdatedBy { get; set; }
}
