namespace Medical.Application.DTOs.DoctorData;

/// Filter and sort for saved/favorite doctors list.</summary>
public class FavoriteDoctorsFilterDto
{
    public int? SpecialtyId { get; set; }
    public int? CityId { get; set; }
    public bool? AvailableToday { get; set; }
    ///If true, sort by rating descending
    public bool SortByRating { get; set; }
}
