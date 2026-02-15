using Medical.Application.Common;
using Medical.Application.DTOs.DoctorData;

namespace Medical.Application.Interfaces.IDoctorServices;

public interface IDoctorService
{
    /// <summary>Doctors near user location (for home page). Uses stored user location or provided lat/lng.
    Task<ResponseResult<PagedResultDto<DoctorListItemDto>>> GetDoctorsNearLocationAsync(string? userId, double? latitude, double? longitude, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);

    /// Find doctors with search and filters (name, city, specialty, gender, available today).
    Task<ResponseResult<PagedResultDto<DoctorListItemDto>>> FindDoctorsAsync(FindDoctorsQueryDto query, string? userId, double? userLat, double? userLng, CancellationToken cancellationToken = default);

    /// Store or update user location (lat/lng) for "doctors near me".
    Task<ResponseResult<bool>> UpdateUserLocationAsync(string userId, UpdateUserLocationDto dto, CancellationToken cancellationToken = default);

    /// Add doctor to user's favorites.
    Task<ResponseResult<bool>> AddFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default);

    /// Remove doctor from user's favorites.
    Task<ResponseResult<bool>> RemoveFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default);

    /// Get user's favorite doctors with optional filter and sort by rating.
    Task<ResponseResult<IReadOnlyList<DoctorListItemDto>>> GetFavoriteDoctorsAsync(string userId, FavoriteDoctorsFilterDto? filter, CancellationToken cancellationToken = default);

    ///Check if a doctor is in user's favorites
    Task<ResponseResult<bool>> IsFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default);
}
