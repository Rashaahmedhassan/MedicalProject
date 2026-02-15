using Medical.Application.Common;
using Medical.Application.DTOs.StaticPage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Services.Interface
{
    public interface IStaticPageService
    {
        Task<ResponseResult<IEnumerable<StaticPageReadDto>>> GetActiveByTypeAsync(int pageType);

        Task<ResponseResult<StaticPageReadDto>> GetByIdAsync(int id);

        Task<ResponseResult<int>> CreateAsync(StaticPageCreateDto dto);

        Task<ResponseResult<bool>> UpdateAsync(StaticPageUpdateDto dto);

        Task<ResponseResult<bool>> DeleteAsync(int id);
    }
}
