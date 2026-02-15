using Medical.Application.Common;
using Medical.Application.DTOs.FAQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Services.Interface
{
    public interface IFaqService
    {
        Task<ResponseResult<IEnumerable<FaqReadDto>>> GetActiveAsync();
        Task<ResponseResult<FaqReadDto>> GetByIdAsync(int id);
        Task<ResponseResult<int>> CreateAsync(FaqCreateDto dto);
        Task<ResponseResult<bool>> UpdateAsync(int id, FaqUpdateDto dto);
        Task<ResponseResult<bool>> DeleteAsync(int id);
    }
}
