using Medical.Application.Common;
using Medical.Application.DTOs.DoctorData;
using Medical.Application.Interfaces.IDoctorServices;
using Medical.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Medical.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DoctorsController : AppBaseController
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    private static string? GetUserId(HttpContext? httpContext)
    {
        return httpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    /// Doctors near user location (home page). Pass lat/lng or ensure user is logged in with stored location.
    [HttpGet("nearby")]
    [AllowAnonymous]
    public async Task<IActionResult> GetNearby([FromQuery] double? latitude, [FromQuery] double? longitude, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var userId = GetUserId(HttpContext);
        var result = await _doctorService.GetDoctorsNearLocationAsync(userId, latitude, longitude, page, pageSize, cancellationToken);
        return ApiResponse(result);
    }

    /// Find doctors by name/specialty and filters (city, specialty, gender, available today).
    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<IActionResult> FindDoctors([FromQuery] string? searchText, [FromQuery] int? cityId, [FromQuery] int? specialtyId, [FromQuery] byte? gender, [FromQuery] bool? availableToday, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] double? userLat = null, [FromQuery] double? userLng = null, CancellationToken cancellationToken = default)
    {
        var userId = GetUserId(HttpContext);
        var query = new FindDoctorsQueryDto
        {
            SearchText = searchText,
            CityId = cityId,
            SpecialtyId = specialtyId,
            Gender = gender,
            AvailableToday = availableToday,
            Page = page,
            PageSize = pageSize
        };
        var result = await _doctorService.FindDoctorsAsync(query, userId, userLat, userLng, cancellationToken);
        return ApiResponse(result);
    }

    /// Store or update current user's location (lat/lng) for "doctors near me".
    [HttpPut("me/location")]
    [Authorize]
    public async Task<IActionResult> UpdateMyLocation([FromBody] UpdateUserLocationDto dto, CancellationToken cancellationToken = default)
    {
        var userId = GetUserId(HttpContext);
        if (string.IsNullOrEmpty(userId))
            return ApiResponse(ResponseHandler.Unauthorized<bool>());
        var result = await _doctorService.UpdateUserLocationAsync(userId, dto, cancellationToken);
        return ApiResponse(result);
    }

    /// Add a doctor to current user's favorites.
    [HttpPost("{doctorId:int}/favorites")]
    [Authorize]
    public async Task<IActionResult> AddFavorite([FromRoute] int doctorId, CancellationToken cancellationToken = default)
    {
        var userId = GetUserId(HttpContext);
        if (string.IsNullOrEmpty(userId))
            return ApiResponse(ResponseHandler.Unauthorized<bool>());
        var result = await _doctorService.AddFavoriteAsync(userId, doctorId, cancellationToken);
        return ApiResponse(result);
    }

    /// Remove a doctor from current user's favorites.
    [HttpDelete("{doctorId:int}/favorites")]
    [Authorize]
    public async Task<IActionResult> RemoveFavorite([FromRoute] int doctorId, CancellationToken cancellationToken = default)
    {
        var userId = GetUserId(HttpContext);
        if (string.IsNullOrEmpty(userId))
            return ApiResponse(ResponseHandler.Unauthorized<bool>());
        var result = await _doctorService.RemoveFavoriteAsync(userId, doctorId, cancellationToken);
        return ApiResponse(result);
    }

    /// Get current user's favorite doctors. Optional filters: specialty, city, available today; sort by rating.
    [HttpGet("favorites")]
    [Authorize]
    public async Task<IActionResult> GetFavorites([FromQuery] int? specialtyId, [FromQuery] int? cityId, [FromQuery] bool? availableToday, [FromQuery] bool sortByRating = false, CancellationToken cancellationToken = default)
    {
        var userId = GetUserId(HttpContext);
        if (string.IsNullOrEmpty(userId))
            return ApiResponse(ResponseHandler.Unauthorized<IReadOnlyList<DoctorListItemDto>>());
        var filter = new FavoriteDoctorsFilterDto
        {
            SpecialtyId = specialtyId,
            CityId = cityId,
            AvailableToday = availableToday,
            SortByRating = sortByRating
        };
        var result = await _doctorService.GetFavoriteDoctorsAsync(userId, filter, cancellationToken);
        return ApiResponse(result);
    }

    /// Check if a doctor is in current user's favorites.
    [HttpGet("{doctorId:int}/favorite")]
    [Authorize]
    public async Task<IActionResult> IsFavorite([FromRoute] int doctorId, CancellationToken cancellationToken = default)
    {
        var userId = GetUserId(HttpContext);
        if (string.IsNullOrEmpty(userId))
            return ApiResponse(ResponseHandler.Unauthorized<bool>());
        var result = await _doctorService.IsFavoriteAsync(userId, doctorId, cancellationToken);
        return ApiResponse(result);
    }
}
