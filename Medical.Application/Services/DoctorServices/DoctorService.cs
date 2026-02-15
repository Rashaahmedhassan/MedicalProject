using Medical.Application.Common;
using Medical.Application.DTOs.DoctorData;
using Medical.Application.Interfaces.IDoctorServices;
using Medical.Domain.Entities;
using Medical.Domain.IRepositories;
using Medical.Domain.Models;

namespace Medical.Application.Services.DoctorServices;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IGenericRepository<UserProfile> _userProfileRepository;

    public DoctorService(IDoctorRepository doctorRepository, IGenericRepository<UserProfile> userProfileRepository)
    {
        _doctorRepository = doctorRepository;
        _userProfileRepository = userProfileRepository;
    }

    public async Task<ResponseResult<PagedResultDto<DoctorListItemDto>>> GetDoctorsNearLocationAsync(string? userId, double? latitude, double? longitude, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        double? userLat = latitude;
        double? userLng = longitude;
        if ((!userLat.HasValue || !userLng.HasValue) && !string.IsNullOrEmpty(userId))
        {
            var profile = await _userProfileRepository.GetOneAsync(u => u.ApplicationUserId == userId, null, false);
            if (profile?.Latitude.HasValue == true && profile.Longitude.HasValue == true)
            {
                userLat = profile.Latitude;
                userLng = profile.Longitude;
            }
        }

        var (items, totalCount) = await _doctorRepository.GetDoctorsForListingAsync(
            searchText: null,
            cityId: null,
            specialtyId: null,
            gender: null,
            availableToday: null,
            page,
            pageSize,
            userLat,
            userLng,
            cancellationToken);

        var dtos = items.Select(Map).ToList();
        return ResponseHandler.Success(new PagedResultDto<DoctorListItemDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<ResponseResult<PagedResultDto<DoctorListItemDto>>> FindDoctorsAsync(FindDoctorsQueryDto query, string? userId, double? userLat, double? userLng, CancellationToken cancellationToken = default)
    {
        double? lat = userLat;
        double? lng = userLng;
        if ((!lat.HasValue || !lng.HasValue) && !string.IsNullOrEmpty(userId))
        {
            var profile = await _userProfileRepository.GetOneAsync(u => u.ApplicationUserId == userId, null, false);
            if (profile?.Latitude.HasValue == true && profile.Longitude.HasValue == true)
            {
                lat = profile.Latitude;
                lng = profile.Longitude;
            }
        }

        var (items, totalCount) = await _doctorRepository.GetDoctorsForListingAsync(
            query.SearchText,
            query.CityId,
            query.SpecialtyId,
            query.Gender,
            query.AvailableToday,
            query.Page,
            query.PageSize,
            lat,
            lng,
            cancellationToken);

        var dtos = items.Select(Map).ToList();
        return ResponseHandler.Success(new PagedResultDto<DoctorListItemDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        });
    }

    public async Task<ResponseResult<bool>> UpdateUserLocationAsync(string userId, UpdateUserLocationDto dto, CancellationToken cancellationToken = default)
    {
        var profile = await _userProfileRepository.GetOneAsync(u => u.ApplicationUserId == userId, null, true);
        if (profile == null)
            return ResponseHandler.NotFound<bool>("User profile not found");

        profile.Latitude = dto.Latitude;
        profile.Longitude = dto.Longitude;
        _userProfileRepository.Edit(profile);
        var ok = await _userProfileRepository.CommitAsync();
        return ok ? ResponseHandler.Success(true, "Location updated") : ResponseHandler.Fail<bool>("Failed to save");
    }

    public async Task<ResponseResult<bool>> AddFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default)
    {
        await _doctorRepository.AddFavoriteAsync(userId, doctorId, cancellationToken);
        return ResponseHandler.Success(true, "Doctor added to favorites");
    }

    public async Task<ResponseResult<bool>> RemoveFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default)
    {
        await _doctorRepository.RemoveFavoriteAsync(userId, doctorId, cancellationToken);
        return ResponseHandler.Success(true, "Doctor removed from favorites");
    }

    public async Task<ResponseResult<IReadOnlyList<DoctorListItemDto>>> GetFavoriteDoctorsAsync(string userId, FavoriteDoctorsFilterDto? filter, CancellationToken cancellationToken = default)
    {
        var items = await _doctorRepository.GetFavoriteDoctorsAsync(
            userId,
            filter?.SpecialtyId,
            filter?.CityId,
            filter?.AvailableToday,
            filter?.SortByRating ?? false,
            cancellationToken);

        var dtos = items.Select(Map).ToList();
        return ResponseHandler.Success<IReadOnlyList<DoctorListItemDto>>(dtos);
    }

    public async Task<ResponseResult<bool>> IsFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default)
    {
        var isFav = await _doctorRepository.IsFavoriteAsync(userId, doctorId, cancellationToken);
        return ResponseHandler.Success(isFav);
    }

    private static DoctorListItemDto Map(DoctorListingResult r)
    {
        return new DoctorListItemDto
        {
            Id = r.Id,
            DoctorName = r.FullName,
            Specialty = r.SpecialtyTitle,
            CityName = r.CityName,
            Rating = r.AverageRating,
            TotalReviews = r.TotalReviews,
            AvailableToday = r.IsAvailableToday,
            DistanceKm = r.DistanceKm,
            Gender = r.Gender,
            YearsOfExperience = r.YearsOfExperience,
            ProfileImage = r.ProfileImage,
            ClinicName = r.ClinicName
        };
    }
}
