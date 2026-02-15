using AutoMapper;
using Medical.Application.Common;
using Medical.Application.DTOs.FAQ;
using Medical.Application.Services.Interface;
using Medical.Domain.Entities;
using Medical.Domain.IRepositories;

public class FaqService : IFaqService
{
    private readonly IGenericRepository<FAQQuestion> _faqRepo;
    private readonly IMapper _mapper;

    public FaqService(
        IGenericRepository<FAQQuestion> faqRepo,
        IMapper mapper)
    {
        _faqRepo = faqRepo;
        _mapper = mapper;
    }

    public async Task<ResponseResult<IEnumerable<FaqReadDto>>> GetActiveAsync()
    {
        var faqs = await _faqRepo.GetAsync(f => f.IsActive);
        var dto = _mapper.Map<IEnumerable<FaqReadDto>>(faqs);
        return ResponseHandler.Success(dto);
    }

    public async Task<ResponseResult<FaqReadDto>> GetByIdAsync(int id)
    {
        var faq = await _faqRepo.GetOneAsync(f => f.Id == id);

        if (faq is null)
            return ResponseHandler.NotFound<FaqReadDto>("FAQ not found");

        return ResponseHandler.Success(_mapper.Map<FaqReadDto>(faq));
    }

    public async Task<ResponseResult<int>> CreateAsync(FaqCreateDto dto)
    {
        var faq = _mapper.Map<FAQQuestion>(dto);

        await _faqRepo.CreateAsync(faq);
        var saved = await _faqRepo.CommitAsync();

        if (!saved)
            return ResponseHandler.ServerError<int>("Failed to create FAQ");

        return ResponseHandler.Created(faq.Id);
    }

    public async Task<ResponseResult<bool>> UpdateAsync(int id, FaqUpdateDto dto)
    {
        var faq = await _faqRepo.GetOneAsync(f => f.Id == id);

        if (faq is null)
            return ResponseHandler.NotFound<bool>("FAQ not found");

        _mapper.Map(dto, faq);

        _faqRepo.Edit(faq);
        var saved = await _faqRepo.CommitAsync();

        if (!saved)
            return ResponseHandler.ServerError<bool>("Failed to update FAQ");

        return ResponseHandler.Success(true);
    }

    public async Task<ResponseResult<bool>> DeleteAsync(int id)
    {
        var faq = await _faqRepo.GetOneAsync(f => f.Id == id);

        if (faq is null)
            return ResponseHandler.NotFound<bool>("FAQ not found");

        _faqRepo.Delete(faq);
        var saved = await _faqRepo.CommitAsync();

        if (!saved)
            return ResponseHandler.ServerError<bool>("Failed to delete FAQ");

        return ResponseHandler.Success(true);
    }
}
