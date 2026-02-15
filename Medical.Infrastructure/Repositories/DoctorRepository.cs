using Medical.Domain.Entities;
using Medical.Domain.Enums;
using Medical.Domain.IRepositories;
using Medical.Domain.Models;
using Medical.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Medical.Infrastructure.Repositories;

public class DoctorRepository : IDoctorRepository
{
    private readonly MedicalDbContext _context;

    public DoctorRepository(MedicalDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<DoctorListingResult> Items, int TotalCount)> GetDoctorsForListingAsync(
        string? searchText,
        int? cityId,
        int? specialtyId,
        byte? gender,
        bool? availableToday,
        int page,
        int pageSize,
        double? userLat,
        double? userLng,
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today;
        var dayOfWeek = (BookingWeekDay)today.DayOfWeek;; // Sunday=0, Monday=1, ...

        var withNav = from d in _context.DoctorProfiles.AsNoTracking()
                          .Include(d => d.City)
                          .Include(d => d.Specialty)
                          .Include(d => d.DoctorWorkingHours)
                      join u in _context.UserProfiles.AsNoTracking() on d.UserId equals u.ApplicationUserId
                      where d.IsActive
                      select new { Doctor = d, User = u };

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim().ToLower();
            withNav = withNav.Where(x =>
                (x.User.FullName != null && x.User.FullName.ToLower().Contains(term)) ||
                (x.Doctor.Specialty != null && x.Doctor.Specialty.Title != null && x.Doctor.Specialty.Title.ToLower().Contains(term)));
        }
        if (cityId.HasValue)
            withNav = withNav.Where(x => x.Doctor.CityId == cityId.Value);
        if (specialtyId.HasValue)
            withNav = withNav.Where(x => x.Doctor.SpecialtyId == specialtyId.Value);
        if (gender.HasValue)
            withNav = withNav.Where(x => x.User.Gender == gender.Value);
        if (availableToday == true)
        {
            var doctorIdsAvailableToday = await _context.DoctorWorkingHours
                .AsNoTracking()
                .Where(wh => wh.DayOfWeek == dayOfWeek && wh.IsActive == true)
                .Select(wh => wh.DoctorId)
                .Distinct()
                .ToListAsync(cancellationToken);
            withNav = withNav.Where(x => doctorIdsAvailableToday.Contains(x.Doctor.Id));
        }

        var totalCount = await withNav.CountAsync(cancellationToken);

        var all = await withNav.OrderBy(x => x.Doctor.Id).ToListAsync(cancellationToken);

        var items = all.Select(x =>
        {
            var hasToday = x.Doctor.DoctorWorkingHours?.Any(wh => wh.DayOfWeek == dayOfWeek && wh.IsActive == true) ?? false;
            var r = new DoctorListingResult
            {
                Id = x.Doctor.Id,
                UserId = x.Doctor.UserId,
                FullName = x.User.FullName ?? "",
                Gender = x.User.Gender,
                CityName = x.Doctor.City?.Title,
                CityId = x.Doctor.CityId,
                SpecialtyTitle = x.Doctor.Specialty?.Title ?? "",
                SpecialtyId = x.Doctor.SpecialtyId ?? 0,
                AverageRating = x.Doctor.AverageRating,
                TotalReviews = x.Doctor.TotalReviews,
                Latitude = x.Doctor.Latitude,
                Longitude = x.Doctor.Longitude,
                YearsOfExperience = x.Doctor.YearsOfExperience,
                ProfileImage = x.Doctor.ProfileImage,
                ClinicName = x.Doctor.ClinicName,
                IsAvailableToday = hasToday
            };
            if (userLat.HasValue && userLng.HasValue && x.Doctor.Latitude.HasValue && x.Doctor.Longitude.HasValue)
                r.DistanceKm = HaversineKm(userLat.Value, userLng.Value, x.Doctor.Latitude.Value, x.Doctor.Longitude.Value);
            return r;
        }).ToList();

        if (userLat.HasValue && userLng.HasValue)
            items = items.OrderBy(x => x.DistanceKm ?? double.MaxValue).ToList();

        var paged = items.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return (paged, totalCount);
    }

    public async Task<IReadOnlyList<DoctorListingResult>> GetFavoriteDoctorsAsync(
        string userId,
        int? specialtyId,
        int? cityId,
        bool? availableToday,
        bool sortByRating,
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today;
        var dayOfWeek = (byte)today.DayOfWeek;

        var query = from f in _context.PatientFavoriteDoctors.AsNoTracking()
                    where f.UserId == userId
                    join d in _context.DoctorProfiles.AsNoTracking()
                        .Include(d => d.City)
                        .Include(d => d.Specialty)
                        .Include(d => d.DoctorWorkingHours)
                    on f.DoctorId equals d.Id
                    join u in _context.UserProfiles.AsNoTracking() on d.UserId equals u.ApplicationUserId
                    where d.IsActive
                    select new { Doctor = d, User = u };

        if (specialtyId.HasValue)
            query = query.Where(x => x.Doctor.SpecialtyId == specialtyId.Value);
        if (cityId.HasValue)
            query = query.Where(x => x.Doctor.CityId == cityId.Value);
        if (availableToday == true)
            query = query.Where(x => x.Doctor.DoctorWorkingHours != null &&
                x.Doctor.DoctorWorkingHours.Any(wh => wh.DayOfWeek == (BookingWeekDay)dayOfWeek && wh.IsActive == true));

        var ordered = sortByRating
            ? query.OrderByDescending(x => x.Doctor.AverageRating ?? 0).ThenBy(x => x.Doctor.Id)
            : query.OrderBy(x => x.Doctor.Id);

        var list = await ordered.ToListAsync(cancellationToken);

        return list.Select(x =>
        {
            var hasToday = x.Doctor.DoctorWorkingHours?.Any(wh => wh.DayOfWeek == (BookingWeekDay)dayOfWeek && wh.IsActive == true) ?? false;
            return new DoctorListingResult
            {
                Id = x.Doctor.Id,
                UserId = x.Doctor.UserId,
                FullName = x.User.FullName ?? "",
                Gender = x.User.Gender,
                CityName = x.Doctor.City?.Title,
                CityId = x.Doctor.CityId,
                SpecialtyTitle = x.Doctor.Specialty?.Title ?? "",
                SpecialtyId = x.Doctor.SpecialtyId ?? 0,
                AverageRating = x.Doctor.AverageRating,
                TotalReviews = x.Doctor.TotalReviews,
                Latitude = x.Doctor.Latitude,
                Longitude = x.Doctor.Longitude,
                YearsOfExperience = x.Doctor.YearsOfExperience,
                ProfileImage = x.Doctor.ProfileImage,
                ClinicName = x.Doctor.ClinicName,
                IsAvailableToday = hasToday
            };
        }).ToList();
    }

    public async Task<bool> IsFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default)
    {
        return await _context.PatientFavoriteDoctors
            .AsNoTracking()
            .AnyAsync(f => f.UserId == userId && f.DoctorId == doctorId, cancellationToken);
    }

    public async Task AddFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default)
    {
        var exists = await _context.PatientFavoriteDoctors
            .AnyAsync(f => f.UserId == userId && f.DoctorId == doctorId, cancellationToken);
        if (exists) return;

        _context.PatientFavoriteDoctors.Add(new PatientFavoriteDoctor
        {
            UserId = userId,
            DoctorId = doctorId
        });
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveFavoriteAsync(string userId, int doctorId, CancellationToken cancellationToken = default)
    {
        var fav = await _context.PatientFavoriteDoctors
            .FirstOrDefaultAsync(f => f.UserId == userId && f.DoctorId == doctorId, cancellationToken);
        if (fav != null)
        {
            _context.PatientFavoriteDoctors.Remove(fav);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371; // Earth radius in km
        var dLat = ToRad(lat2 - lat1);
        var dLon = ToRad(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRad(double deg) => deg * Math.PI / 180;
}
