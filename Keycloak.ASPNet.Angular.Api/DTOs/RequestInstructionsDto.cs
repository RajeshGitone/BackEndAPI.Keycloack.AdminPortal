public class RequestInstructionsDto
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public string? Ar_Description { get; set; }
    public bool? IsActive { get; set; }
    public int? CityId { get; set; }
    public string? CityName { get; set; } // Mapping for CityName
    public string? Img_Path { get; set; }
    public string? DocFileName { get; set; }
    public string? DocContentType { get; set; }
    public int? DocLength { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedDateTime { get; set; } 
    public string? UpdatedBy { get; set; }
}
