namespace Medical.Application.DTOs.DoctorData;

/// Store user's location (lat/lng) for "doctors near me".
public class UpdateUserLocationDto
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
