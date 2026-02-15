namespace Medical.Application.DTOs.DoctorData;

public class DoctorListItemDto
{
    public int Id { get; set; }
    public string DoctorName { get; set; } = null!;
    public string Specialty { get; set; } = null!;
    public string? CityName { get; set; }
    public decimal? Rating { get; set; }
    public int? TotalReviews { get; set; }
    public bool AvailableToday { get; set; }
    public double? DistanceKm { get; set; }
    public byte? Gender { get; set; }
    public int? YearsOfExperience { get; set; }
    public string? ProfileImage { get; set; }
    public string? ClinicName { get; set; }
}
