using AutoMapper;
using Medical.Application.Common;
using Medical.Application.DTOs.StaticPage;
using Medical.Application.Services.Interface;
using Medical.Domain.Entities;
using Medical.Domain.IRepositories;

namespace Medical.Application.Services.Implementations;

public class StaticPageService : IStaticPageService
{
    private readonly IGenericRepository<StaticPage> _pageRepo;
    private readonly IGenericRepository<PageType> _pageTypeRepo;
    private readonly IMapper _mapper;

    public StaticPageService(
        IGenericRepository<StaticPage> pageRepo,
        IGenericRepository<PageType> pageTypeRepo,
        IMapper mapper)
    {
        _pageRepo = pageRepo;
        _pageTypeRepo = pageTypeRepo;
        _mapper = mapper;
    }

    // ================= CREATE =================
    public async Task<ResponseResult<int>> CreateAsync(StaticPageCreateDto dto)
    {
        // ✅ FK Validation بدون AnyAsync
        var pageType = await _pageTypeRepo
            .GetOneAsync(x => x.Id == dto.PageTypeId);

        if (pageType is null)
            return ResponseHandler.Fail<int>("Invalid Page Type");

        var page = _mapper.Map<StaticPage>(dto);
        page.IsActive = true;

        await _pageRepo.CreateAsync(page);
        var saved = await _pageRepo.CommitAsync();

        if (!saved)
            return ResponseHandler.Fail <int>("Failed to create page");

        return ResponseHandler.Created(page.Id);
    }

    // ================= GET BY ID =================
    public async Task<ResponseResult<StaticPageReadDto>> GetByIdAsync(int id)
    {
        var page = await _pageRepo.GetOneAsync(p => p.Id == id);

        if (page is null)
            return ResponseHandler.NotFound<StaticPageReadDto>("Page not found");

        var dto = _mapper.Map<StaticPageReadDto>(page);
        return ResponseHandler.Success(dto);
    }

    // ================= GET ACTIVE BY TYPE =================
    public async Task<ResponseResult<IEnumerable<StaticPageReadDto>>> GetActiveByTypeAsync(int pageTypeId)
    {
        var pages = await _pageRepo.GetAsync(
            p => p.PageTypeId == pageTypeId && p.IsActive
        );

        var dto = _mapper.Map<IEnumerable<StaticPageReadDto>>(pages);
        return ResponseHandler.Success(dto);
    }

    // ================= UPDATE =================
    public async Task<ResponseResult<bool>> UpdateAsync(StaticPageUpdateDto dto)
    {
        var page = await _pageRepo.GetOneAsync();

        if (page is null)
            return ResponseHandler.NotFound<bool>("Page not found");

        // ✅ Validate PageType لو اتغير
        if (dto.PageTypeId != page.PageTypeId)
        {
            var pageType = await _pageTypeRepo
                .GetOneAsync(x => x.Id == dto.PageTypeId);

            if (pageType is null)
                return ResponseHandler.Fail<bool>("Invalid Page Type");
        }

        _mapper.Map(dto, page);
        page.UpdatedAt = DateTime.UtcNow;

        _pageRepo.Edit(page);
        var saved = await _pageRepo.CommitAsync();

        if (!saved)
            return ResponseHandler.Fail<bool>("Failed to update page");

        return ResponseHandler.Success(true, "Updated successfully");
    }

    // ================= DELETE =================
    public async Task<ResponseResult<bool>> DeleteAsync(int id)
    {
        var page = await _pageRepo.GetOneAsync(p => p.Id == id);

        if (page is null)
            return ResponseHandler.NotFound<bool>("Page not found");

        _pageRepo.Delete(page);
        var saved = await _pageRepo.CommitAsync();

        if (!saved)
            return ResponseHandler.Fail<bool>("Failed to delete page");

        return ResponseHandler.Success(true, "Deleted successfully");
    }
}
