using AutoMapper;
using Medical.Application.Common;
using Medical.Application.DTOs.Admin.Doctor;
using Medical.Application.Services.Interface;
using Medical.Domain.Entities;
using Medical.Domain.IRepositories;
using System.Numerics;

namespace Medical.Application.Services.Implementations;

public class AdminDoctorService : IAdminDoctorService
{
    private readonly IGenericRepository<DoctorProfile> _doctorRepo;
    private readonly IMapper _mapper;

    public AdminDoctorService(
        IGenericRepository<DoctorProfile> doctorRepo,
        IMapper mapper)
    {
        _doctorRepo = doctorRepo;
        _mapper = mapper;
    }

    public async Task<ResponseResult<int>> CreateAsync(CreateDoctorDto dto)
    {
        var doctor = _mapper.Map<DoctorProfile>(dto);

        await _doctorRepo.CreateAsync(doctor);
        var saved = await _doctorRepo.CommitAsync();

        if (!saved)
            return ResponseHandler.ServerError<int>("Failed to create doctor");

        return ResponseHandler.Created(doctor.Id);
    }

    public async Task<ResponseResult<GetDoctorDto>> GetByIdAsync(int id)
    {
        var doctor = await _doctorRepo.GetOneAsync(d => d.Id == id);

        if (doctor is null)
            return ResponseHandler.NotFound<GetDoctorDto>("Doctor not found");

        var dto = _mapper.Map<GetDoctorDto>(doctor);
        return ResponseHandler.Success(dto);
    }

    public async Task<ResponseResult<bool>> UpdateAsync(UpdateDoctorDto dto)
    {
        var doctor = await _doctorRepo.GetOneAsync();

        if (doctor is null)
            return ResponseHandler.NotFound<bool>("Doctor not found");

        _mapper.Map(dto, doctor);

        _doctorRepo.Edit(doctor);
        var saved = await _doctorRepo.CommitAsync();

        if (!saved)
            return ResponseHandler.ServerError<bool>("Failed to update doctor");

        return ResponseHandler.Success(true, "Updated successfully");
    }

    public async Task<ResponseResult<bool>> DeleteAsync(int id)
    {
        var doctor = await _doctorRepo.GetOneAsync(d => d.Id == id);

        if (doctor is null)
            return ResponseHandler.NotFound<bool>("Doctor not found");

        _doctorRepo.Delete(doctor);
        var saved = await _doctorRepo.CommitAsync();

        if (!saved)
            return ResponseHandler.ServerError<bool>("Failed to delete doctor");

        return ResponseHandler.Success(true, "Deleted successfully");
    }

   
}
