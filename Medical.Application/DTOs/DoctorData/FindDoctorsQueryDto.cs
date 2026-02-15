namespace Medical.Application.DTOs.DoctorData;

public class FindDoctorsQueryDto
{
    /// Search by doctor name or specialty title.
    public string? SearchText { get; set; }
    public int? CityId { get; set; }
    public int? SpecialtyId { get; set; }
    /// 1=Male, 2=Female (match UserProfile.Gender)
    public byte? Gender { get; set; }
    public bool? AvailableToday { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
