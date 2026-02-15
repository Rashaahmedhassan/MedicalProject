using Mapster;
using Medical.Application.DTOs.UserprofileDtos;
using Medical.Application.Interfaces;
using Medical.Domain.Identity;
using Medical.Domain.IRepositories;
using Microsoft.AspNetCore.Identity;


namespace Medical.Application.Services  
{
 
    public class UserProfileServices : IUserProfilesServices
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserProfileRepository _userProfileRepository;
        private readonly IPatientBokingRepostiory _patientBokingRepostiory;
        private readonly ILanguageRePository _languageRePository;

        public UserProfileServices(UserManager<ApplicationUser> userManager,
            IUserProfileRepository userProfileRepository,
            IPatientBokingRepostiory patientBokingRepostiory,
            ILanguageRePository languageRePository)
        {
            _userManager = userManager;
           _userProfileRepository = userProfileRepository;
            _patientBokingRepostiory = patientBokingRepostiory;
            _languageRePository = languageRePository;
        }
        
        public async Task<Result<GetUserProfileDtos>> GetUserAsync(string usetid)
        {
           var  user = await _userManager.FindByIdAsync(usetid);
            if (user is null)
            {
                return Result<GetUserProfileDtos>.Failure("user is valid");
            }
            var userProfile =await _userProfileRepository
                .GetOneAsync(e=>e.ApplicationUserId ==user.Id , includes: [e=>e.ApplicationUser]);

            if (userProfile is null)
            {
                return Result<GetUserProfileDtos>.Failure("user profile is valid");
            }
          
            var result = userProfile.Adapt<GetUserProfileDtos>();
          
            return Result<GetUserProfileDtos>.Success(result);
        }
        public async Task<Result<int>> ConuDoctorsAsync (string usetid)
        {
            var user =await _userManager.FindByIdAsync(usetid);
            if(user is null)
            {
                return Result<int>.Failure("user is valid");
            }
            var count =await _patientBokingRepostiory.GetCountToDoctors(user.Id);
            return Result<int>.Success(count);
        }
        public async Task<Result<string>> ChangePasswordAsync(string userid, ChangePasswordDtos
            dtos)
        {
            var user = await _userManager.FindByIdAsync(userid);
            if (user is null)
            {
                return Result<string>.Failure("user is valid");
            }
            if (dtos.CurrentPassword == null && dtos.NewPassword == null)
            {
                return Result<string>.Failure("Yuo Must CurrentPassword and New Password");
            }
            var result = await _userManager.ChangePasswordAsync(user, dtos.CurrentPassword, dtos.NewPassword);
            if (!result.Succeeded)
            {
                return Result<string>.Failure($"Failed to change password:" +
                    $" {result.Errors.Select(e=>e.Description).ToList()}");
            }
            return Result<string>.Success("Password changed successfully");
        }
        public async Task<Result<List<GetLanguageDto>>> GetLangaugeAsync()
        {
            var langauge = await _languageRePository.GetAsync(e => e.IsActive);
            var result = langauge.Adapt<List<GetLanguageDto>>();
            return Result<List<GetLanguageDto>>.Success(result);
        }
        public async Task<Result<string>> ChooseLanguageAsync(int languageId, string userid)
        {
            var user =await _userManager.FindByIdAsync(userid);
            if (user == null)
            {
                return Result<string>.Failure("user is valid, not found");
            }
            var language = await _languageRePository.GetOneAsync(e => e.Id == languageId && e.IsActive);
            if(language == null)
            {
                return Result<string>.Failure("Language is valid or language is not Active");
            }

            var userprofile = await _userProfileRepository.GetOneAsync(e=>e.ApplicationUserId == user.Id.ToString());
            if (userprofile == null)
            {
                return Result<string>.Failure("User profile not found");
            }
            userprofile.PreferredLanguageId = languageId;
            await _userProfileRepository.CommitAsync();
            return Result<string>.Success("language updated successfully");

        }
        public async Task<Result<string>> UpdateUserPrefileAsync(string userid , UpdateUserProfileDtos dtos)
        {
            var user = await _userManager.FindByIdAsync(userid);
            if (user == null)
            {
                return Result<string>.Failure("User not found");
            }
            var userProfile = await _userProfileRepository
                            .GetOneAsync(e => e.ApplicationUserId == user.Id, 
                            includes: [e => e.ApplicationUser]);
            if (userProfile == null)
            {
                return Result<string>.Failure("User profile not found");
            }
            userProfile.ApplicationUser.Email = dtos.Email;
            userProfile.ApplicationUser.PhoneNumber = dtos.PhoneNumber;
            userProfile.FullName = dtos.FullName;
            //var result = dtos.Adapt<UserProfile>();
            //_userProfileRepository.Edit(result);

            await _userProfileRepository.CommitAsync();
            return Result<string>.Success("Successful Update User Profiles");

        }
        public async Task<Result<string>> UpdateUserProfileImageAsync(string userid , UpdateUserProfileImageDtos dtos)
        {
           var user = await _userManager.FindByIdAsync (userid);
            if(user == null)
            {
                return Result<string>.Failure("User not found");
            }
            var userprofile = await _userProfileRepository.GetOneAsync(e => e.ApplicationUserId == user.Id ,tracked:false);
            if (userprofile == null)
            {
                return Result<string>.Failure("User Profile is Valid");
            }
           

                if (dtos.Image != null && dtos.Image.Length > 0)
                {
                    var filname = Guid.NewGuid().ToString() + Path.GetExtension(dtos.Image.FileName);
                    var filpath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\ImageUser", filname);
                    // save image in wwwroot
                    using (var streem = System.IO.File.Create(filpath))
                    {
                        await dtos.Image.CopyToAsync(streem);
                    }
                   // delet image in wwwroot
                    if (!string.IsNullOrWhiteSpace(userprofile.Image))
                    {
                    var PathImageOld = Path.Combine(Directory.GetCurrentDirectory(),
                      "wwwroot\\ImageUser", userprofile.Image);

                    if (System.IO.File.Exists(PathImageOld))
                        {
                            System.IO.File.Delete(PathImageOld);
                        }
                    }
                    // save image in db
                    userprofile.Image = filname;

                }
                else
                {
                    userprofile.Image = userprofile.Image;
                }
                _userProfileRepository.Edit(userprofile);
                await _userProfileRepository.CommitAsync();
            
          
            return Result<string>.Success("Sucessfull Update image user profile");
        }
        public async Task<Result<string>> DeleteImageUserProfileAsync(string userid)
        {
            var user = await _userManager.FindByIdAsync(userid);
            if (user == null)
            {
                return Result<string>.Failure("user not found");
            }
            var userprofile =await _userProfileRepository.GetOneAsync(e => e.ApplicationUserId == userid);
            if (userprofile == null)
            {
                return Result<string>.Failure("user profile is valid");
            }
            // delet image in wwwroot
            if (!string.IsNullOrWhiteSpace(userprofile.Image))
            {
                var PathImageOld = Path.Combine(Directory.GetCurrentDirectory(),
                  "wwwroot\\ImageUser", userprofile.Image);

                if (System.IO.File.Exists(PathImageOld))
                {
                    System.IO.File.Delete(PathImageOld);
                }
                // delete image in db
                userprofile.Image = null;
                _userProfileRepository.Edit(userprofile);
               await _userProfileRepository.CommitAsync();
                return Result<string>.Success("sucessfull delete image");
            }
            return Result<string>.Failure("not found");
        }
    }
}
