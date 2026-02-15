using Medical.Domain.Models;

namespace Medical.Domain.IRepositories;

public interface IDoctorRepository
{
    Task<(IReadOnlyList<DoctorListingResult> Items, int TotalCount)> GetDoctorsForListingAsync(
        string? searchText,
        int? cityId,
        int? specialtyId,
        byte? gender,
        bool? availableToday,
        int page,
        int pageSize,
        double? userLat,
        double? userLng,
        CancellationToken cancellationToken = default);

    ///Get favorite doctors for a user with optional filters and sort by rating.
    Task<IReadOnlyList<DoctorListingResult>> GetFavoriteDoctorsAsync(
        string userId,
        int? specialtyId,
        int? cityId,
        bool? availableToday,
        bool sortByRating,
        CancellationToken cancellationToken = default);

    Task<bool> IsFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default);
    Task AddFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default);
    Task RemoveFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default);
}
