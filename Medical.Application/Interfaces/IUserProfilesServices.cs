using Medical.Application.DTOs.UserprofileDtos;


namespace Medical.Application.Interfaces
{
    public interface IUserProfilesServices
    {
        Task<Result<GetUserProfileDtos>> GetUserAsync(string usetid);
        Task<Result<int>> ConuDoctorsAsync(string usetid);
        Task<Result<string>> ChangePasswordAsync(string userid, ChangePasswordDtos
            dtos);
        Task<Result<List<GetLanguageDto>>> GetLangaugeAsync();
        Task<Result<string>> ChooseLanguageAsync(int languageId, string userid);
        Task<Result<string>> UpdateUserPrefileAsync(string userid, UpdateUserProfileDtos dtos);
        
        Task<Result<string>> UpdateUserProfileImageAsync(string userid, UpdateUserProfileImageDtos dtos);

        Task<Result<string>> DeleteImageUserProfileAsync(string userid);
    }
}
