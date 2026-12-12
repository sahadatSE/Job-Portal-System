
using Database.Context;
using Database.Model;
using Database.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Business.Service
{
    public class ProfileService
    {
        private readonly JobPortalContext jobPortalContext = new();

        private readonly string uploadFolder = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "uploads",
            "profiles"
        );

        private static readonly string[] PhotoExtensions =
            [".jpg", ".jpeg", ".png", ".webp"];

        private static readonly string[] CvExtensions =
            [".pdf", ".doc", ".docx"];

        // Create Profile
        public Result Create(ProfileViewModel profile, string userId)
        {
            string? photoPath = null;
            string? cvPath = null;

            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                if (string.IsNullOrWhiteSpace(profile.FullName))
                    return new Result(false, "Full name is required!");

                if (string.IsNullOrWhiteSpace(profile.Phone))
                    return new Result(false, "Phone is required!");

                if (string.IsNullOrWhiteSpace(profile.Gender))
                    return new Result(false, "Gender is required!");

                if (!profile.DateOfBirth.HasValue ||
                    profile.DateOfBirth.Value.Date > DateTime.Today)
                    return new Result(false, "Valid date of birth is required!");

                bool userExists = jobPortalContext.Users.Any(
                    x => x.UserId == userId && x.IsActive
                );

                if (!userExists)
                    return new Result(false, "User not found!");

                bool profileExists = jobPortalContext.Profiles.Any(
                    x => x.UserId == userId
                );

                if (profileExists)
                    return new Result(false, "Profile already exists!");

                // Validate Files
                ValidateFile(profile.PhotoFile, PhotoExtensions, 5 * 1024 * 1024, "Photo");
                ValidateFile(profile.CvFile, CvExtensions, 10 * 1024 * 1024, "CV");

                // Upload Files
                photoPath = SaveFile(profile.PhotoFile);
                cvPath = SaveFile(profile.CvFile);

                // Create Profile
                Profile profileInfo = new()
                {
                    ProfileId = Guid.NewGuid().ToString(),

                    UserId = userId,

                    FullName = profile.FullName.Trim(),
                    Phone = profile.Phone.Trim(),
                    Gender = profile.Gender,

                    DateOfBirth = profile.DateOfBirth.Value,

                    PhotoPath = photoPath,
                    CvPath = cvPath,

                    PresentAddress = profile.PresentAddress,
                    PermanentAddress = profile.PermanentAddress,

                    Education = profile.Education,
                    Skills = profile.Skills,
                    Experience = profile.Experience,

                    ExpectedSalary = profile.ExpectedSalary,

                    LinkedIn = profile.LinkedIn,
                    Portfolio = profile.Portfolio,

                    PreferredLocation = profile.PreferredLocation,
                    PreferredJobCategory = profile.PreferredJobCategory,
                    PreferredJobType = profile.PreferredJobType,
                    PreferredWorkplace = profile.PreferredWorkplace
                };

                jobPortalContext.Profiles.Add(profileInfo);

                var data = new
                {
                    profileInfo.ProfileId,
                    profileInfo.UserId,
                    profileInfo.FullName,
                    profileInfo.Phone,
                    profileInfo.PhotoPath,
                    profileInfo.CvPath
                };

                Result result = Result.DBCommit(
                    jobPortalContext,
                    "Profile Created Successfully!",
                    null,
                    data
                );

                if (!result.Success)
                {
                    DeleteFile(photoPath);
                    DeleteFile(cvPath);
                }

                return result;
            }
            catch (Exception ex)
            {
                DeleteFile(photoPath);
                DeleteFile(cvPath);

                return new Result(false, ex.Message);
            }
        }

        // Update Profile
        public Result Update(ProfileViewModel profile, string userId)
        {
            string? newPhotoPath = null;
            string? newCvPath = null;

            try
            {
                if (string.IsNullOrWhiteSpace(profile.ProfileId))
                    return new Result(false, "Profile ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                Profile? profileInfo = jobPortalContext.Profiles
                    .FirstOrDefault(
                        x => x.ProfileId == profile.ProfileId &&
                             x.UserId == userId
                    );

                if (profileInfo == null)
                    return new Result(false, "Profile not found!");

                if (string.IsNullOrWhiteSpace(profile.FullName))
                    return new Result(false, "Full name is required!");

                if (string.IsNullOrWhiteSpace(profile.Phone))
                    return new Result(false, "Phone is required!");

                if (string.IsNullOrWhiteSpace(profile.Gender))
                    return new Result(false, "Gender is required!");

                if (!profile.DateOfBirth.HasValue ||
                    profile.DateOfBirth.Value.Date > DateTime.Today)
                    return new Result(false, "Valid date of birth is required!");

                // Validate New Files
                ValidateFile(profile.PhotoFile, PhotoExtensions, 5 * 1024 * 1024, "Photo");
                ValidateFile(profile.CvFile, CvExtensions, 10 * 1024 * 1024, "CV");

                string? oldPhotoPath = profileInfo.PhotoPath;
                string? oldCvPath = profileInfo.CvPath;

                // Upload New Files
                newPhotoPath = SaveFile(profile.PhotoFile);
                newCvPath = SaveFile(profile.CvFile);

                // Update Information
                profileInfo.FullName = profile.FullName.Trim();
                profileInfo.Phone = profile.Phone.Trim();
                profileInfo.Gender = profile.Gender;

                profileInfo.DateOfBirth = profile.DateOfBirth.Value;

                profileInfo.PresentAddress = profile.PresentAddress;
                profileInfo.PermanentAddress = profile.PermanentAddress;

                profileInfo.Education = profile.Education;
                profileInfo.Skills = profile.Skills;
                profileInfo.Experience = profile.Experience;

                profileInfo.ExpectedSalary = profile.ExpectedSalary;

                profileInfo.LinkedIn = profile.LinkedIn;
                profileInfo.Portfolio = profile.Portfolio;

                profileInfo.PreferredLocation = profile.PreferredLocation;
                profileInfo.PreferredJobCategory = profile.PreferredJobCategory;
                profileInfo.PreferredJobType = profile.PreferredJobType;
                profileInfo.PreferredWorkplace = profile.PreferredWorkplace;

                // Keep Old File If No New File Is Uploaded
                if (newPhotoPath != null)
                    profileInfo.PhotoPath = newPhotoPath;

                if (newCvPath != null)
                    profileInfo.CvPath = newCvPath;

                var data = new
                {
                    profileInfo.ProfileId,
                    profileInfo.UserId,
                    profileInfo.FullName,
                    profileInfo.Phone,
                    profileInfo.PhotoPath,
                    profileInfo.CvPath
                };

                Result result = Result.DBCommit(
                    jobPortalContext,
                    "Profile Updated Successfully!",
                    null,
                    data
                );

                if (result.Success)
                {
                    if (newPhotoPath != null)
                        DeleteFile(oldPhotoPath);

                    if (newCvPath != null)
                        DeleteFile(oldCvPath);
                }
                else
                {
                    DeleteFile(newPhotoPath);
                    DeleteFile(newCvPath);
                }

                return result;
            }
            catch (Exception ex)
            {
                DeleteFile(newPhotoPath);
                DeleteFile(newCvPath);

                return new Result(false, ex.Message);
            }
        }

        // Profile List
        public Result List()
        {
            try
            {
                var profiles = jobPortalContext.Profiles
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.ProfileId,
                        x.UserId,
                        x.FullName,
                        x.Phone,
                        x.Gender,
                        x.DateOfBirth,
                        x.PhotoPath,
                        x.CvPath,
                        x.PresentAddress,
                        x.PermanentAddress,
                        x.Education,
                        x.Skills,
                        x.Experience,
                        x.ExpectedSalary,
                        x.LinkedIn,
                        x.Portfolio,
                        x.PreferredLocation,
                        x.PreferredJobCategory,
                        x.PreferredJobType,
                        x.PreferredWorkplace
                    })
                    .ToList();

                return new Result(true, "Success", profiles);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single Profile
        public Result Single(string Id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Id))
                    return new Result(false, "Profile ID is required!");

                var profile = jobPortalContext.Profiles
                    .AsNoTracking()
                    .Where(x => x.ProfileId == Id)
                    .Select(x => new
                    {
                        x.ProfileId,
                        x.UserId,
                        x.FullName,
                        x.Phone,
                        x.Gender,
                        x.DateOfBirth,
                        x.PhotoPath,
                        x.CvPath,
                        x.PresentAddress,
                        x.PermanentAddress,
                        x.Education,
                        x.Skills,
                        x.Experience,
                        x.ExpectedSalary,
                        x.LinkedIn,
                        x.Portfolio,
                        x.PreferredLocation,
                        x.PreferredJobCategory,
                        x.PreferredJobType,
                        x.PreferredWorkplace
                    })
                    .FirstOrDefault();

                if (profile == null)
                    return new Result(false, "Profile not found!");

                return new Result(true, "Success", profile);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Validate Uploaded File
        private static void ValidateFile(
            IFormFile? file,
            string[] allowedExtensions,
            long maxSize,
            string fileType)
        {
            if (file == null)
                return;

            if (file.Length == 0)
                throw new Exception($"{fileType} file is empty!");

            if (file.Length > maxSize)
                throw new Exception($"{fileType} file size is too large!");

            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                throw new Exception($"Invalid {fileType} file format!");
        }

        // Save Uploaded File
        private string? SaveFile(IFormFile? file)
        {
            if (file == null)
                return null;

            Directory.CreateDirectory(uploadFolder);

            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            string fileName = Guid.NewGuid().ToString("N") + extension;

            string fullPath = Path.Combine(uploadFolder, fileName);

            try
            {
                using FileStream stream = new(
                    fullPath,
                    FileMode.CreateNew
                );

                file.CopyTo(stream);

                return "/uploads/profiles/" + fileName;
            }
            catch
            {
                if (File.Exists(fullPath))
                    File.Delete(fullPath);

                throw;
            }
        }

        // Delete Old File
        private void DeleteFile(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return;

            string fileName = Path.GetFileName(filePath);
            string fullPath = Path.Combine(uploadFolder, fileName);

            try
            {
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch (IOException)
            {
                // File cleanup can be retried later.
            }
            catch (UnauthorizedAccessException)
            {
                // File cleanup can be retried later.
            }
        }
    }
}
