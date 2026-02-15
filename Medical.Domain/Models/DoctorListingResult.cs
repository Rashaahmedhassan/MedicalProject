namespace Medical.Domain.Models;

public class DoctorListingResult
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public byte? Gender { get; set; }
    public string? CityName { get; set; }
    public int? CityId { get; set; }
    public string SpecialtyTitle { get; set; } = null!;
    public int SpecialtyId { get; set; }
    public decimal? AverageRating { get; set; }
    public int? TotalReviews { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int? YearsOfExperience { get; set; }
    public string? ProfileImage { get; set; }
    public string? ClinicName { get; set; }
    public bool IsAvailableToday { get; set; }
    public double? DistanceKm { get; set; }
}
