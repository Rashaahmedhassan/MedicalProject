using Medical.Application.Common;
using Medical.Application.DTOs.Admin.Doctor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Services.Interface
{
    public interface IAdminDoctorService
    {
        Task<ResponseResult<int>> CreateAsync(CreateDoctorDto dto);

        Task<ResponseResult<GetDoctorDto>> GetByIdAsync(int id);

        Task<ResponseResult<bool>> UpdateAsync(UpdateDoctorDto dto);

        Task<ResponseResult<bool>> DeleteAsync(int id);
    }

}
