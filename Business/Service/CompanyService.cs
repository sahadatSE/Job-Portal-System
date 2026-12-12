
using System.ComponentModel.DataAnnotations;
using Database.Context;
using Database.Model;
using Database.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Business.Service
{
    public class CompanyService
    {
        private readonly JobPortalContext jobPortalContext = new();

        private readonly string uploadFolder = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "uploads",
            "companies"
        );

        // Allowed Logo Extensions
        private static readonly string[] LogoExtensions =
        [
            ".jpg", ".jpeg", ".png", ".webp"
        ];

        // Create Company
        public Result Create(CompanyViewModel company, string userId)
        {
            string? logoPath = null;

            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                if (string.IsNullOrWhiteSpace(company.CompanyName))
                    return new Result(false, "Company name is required!");

                if (string.IsNullOrWhiteSpace(company.Address))
                    return new Result(false, "Address is required!");

                if (string.IsNullOrWhiteSpace(company.Website))
                    return new Result(false, "Website is required!");

                if (string.IsNullOrWhiteSpace(company.Industry))
                    return new Result(false, "Industry is required!");

                if (string.IsNullOrWhiteSpace(company.ContactEmail))
                    return new Result(false, "Contact email is required!");

                if (string.IsNullOrWhiteSpace(company.ContactPhone))
                    return new Result(false, "Contact phone is required!");

                if (!new EmailAddressAttribute().IsValid(company.ContactEmail))
                    return new Result(false, "Invalid contact email!");

                if (!new UrlAttribute().IsValid(company.Website))
                    return new Result(false, "Invalid website URL!");

                // Check User
                User? user = jobPortalContext.Users.FirstOrDefault(
                    x => x.UserId == userId && x.IsActive
                );

                if (user == null)
                    return new Result(false, "User not found or inactive!");

                // Validate Logo
                ValidateLogo(company.LogoFile);

                // Upload Logo
                logoPath = SaveLogo(company.LogoFile);

                // Create Company
                Company companyInfo = new()
                {
                    CompanyId = Guid.NewGuid().ToString(),

                    CompanyName = company.CompanyName.Trim(),

                    Logo = logoPath,

                    Description = company.Description,

                    Address = company.Address.Trim(),

                    Website = company.Website.Trim(),

                    Industry = company.Industry.Trim(),

                    CompanySize = company.CompanySize,

                    ContactEmail = company.ContactEmail.Trim(),

                    ContactPhone = company.ContactPhone.Trim(),

                    // Admin Verification
                    Verified = false,

                    VerificationStatus = "Pending",

                    // User Foreign Key
                    UserId = userId
                };

                jobPortalContext.Companies.Add(companyInfo);

                var data = new
                {
                    companyInfo.CompanyId,
                    companyInfo.CompanyName,
                    companyInfo.Logo,
                    companyInfo.Address,
                    companyInfo.Website,
                    companyInfo.Industry,
                    companyInfo.Verified,
                    companyInfo.VerificationStatus,
                    companyInfo.UserId
                };

                Result result = Result.DBCommit(
                    jobPortalContext,
                    "Company Registered Successfully!",
                    null,
                    data
                );

                if (!result.Success)
                    DeleteFile(logoPath);

                return result;
            }
            catch (Exception ex)
            {
                DeleteFile(logoPath);

                return new Result(false, ex.Message);
            }
        }

        // Update Company
        public Result Update(CompanyViewModel company, string userId)
        {
            string? newLogoPath = null;

            try
            {
                if (string.IsNullOrWhiteSpace(company.CompanyId))
                    return new Result(false, "Company ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                Company? companyInfo = jobPortalContext.Companies
                    .FirstOrDefault(
                        x => x.CompanyId == company.CompanyId &&
                             x.UserId == userId
                    );

                if (companyInfo == null)
                    return new Result(false, "Company not found!");

                if (string.IsNullOrWhiteSpace(company.CompanyName))
                    return new Result(false, "Company name is required!");

                if (string.IsNullOrWhiteSpace(company.Address))
                    return new Result(false, "Address is required!");

                if (string.IsNullOrWhiteSpace(company.Website))
                    return new Result(false, "Website is required!");

                if (string.IsNullOrWhiteSpace(company.Industry))
                    return new Result(false, "Industry is required!");

                if (string.IsNullOrWhiteSpace(company.ContactEmail))
                    return new Result(false, "Contact email is required!");

                if (string.IsNullOrWhiteSpace(company.ContactPhone))
                    return new Result(false, "Contact phone is required!");

                if (!new EmailAddressAttribute().IsValid(company.ContactEmail))
                    return new Result(false, "Invalid contact email!");

                if (!new UrlAttribute().IsValid(company.Website))
                    return new Result(false, "Invalid website URL!");

                // Validate New Logo
                ValidateLogo(company.LogoFile);

                string? oldLogoPath = companyInfo.Logo;

                // Upload New Logo
                newLogoPath = SaveLogo(company.LogoFile);

                // Update Company Information
                companyInfo.CompanyName = company.CompanyName.Trim();

                companyInfo.Description = company.Description;

                companyInfo.Address = company.Address.Trim();

                companyInfo.Website = company.Website.Trim();

                companyInfo.Industry = company.Industry.Trim();

                companyInfo.CompanySize = company.CompanySize;

                companyInfo.ContactEmail = company.ContactEmail.Trim();

                companyInfo.ContactPhone = company.ContactPhone.Trim();

                // Keep Old Logo If No New Logo Uploaded
                if (newLogoPath != null)
                    companyInfo.Logo = newLogoPath;

                // Verification fields are controlled by Admin.

                var data = new
                {
                    companyInfo.CompanyId,
                    companyInfo.CompanyName,
                    companyInfo.Logo,
                    companyInfo.Address,
                    companyInfo.Website,
                    companyInfo.Industry,
                    companyInfo.Verified,
                    companyInfo.VerificationStatus
                };

                Result result = Result.DBCommit(
                    jobPortalContext,
                    "Company Updated Successfully!",
                    null,
                    data
                );

                if (result.Success)
                {
                    if (newLogoPath != null)
                        DeleteFile(oldLogoPath);
                }
                else
                {
                    DeleteFile(newLogoPath);
                }

                return result;
            }
            catch (Exception ex)
            {
                DeleteFile(newLogoPath);

                return new Result(false, ex.Message);
            }
        }

        // Company List
        public Result List()
        {
            try
            {
                var companies = jobPortalContext.Companies
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.CompanyId,
                        x.CompanyName,
                        x.Logo,
                        x.Description,
                        x.Address,
                        x.Website,
                        x.Industry,
                        x.CompanySize,
                        x.ContactEmail,
                        x.ContactPhone,
                        x.Verified,
                        x.VerificationStatus,
                        x.UserId
                    })
                    .ToList();

                return new Result(true, "Success", companies);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single Company
        public Result Single(string Id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Id))
                    return new Result(false, "Company ID is required!");

                var company = jobPortalContext.Companies
                    .AsNoTracking()
                    .Where(x => x.CompanyId == Id)
                    .Select(x => new
                    {
                        x.CompanyId,
                        x.CompanyName,
                        x.Logo,
                        x.Description,
                        x.Address,
                        x.Website,
                        x.Industry,
                        x.CompanySize,
                        x.ContactEmail,
                        x.ContactPhone,
                        x.Verified,
                        x.VerificationStatus,
                        x.UserId
                    })
                    .FirstOrDefault();

                if (company == null)
                    return new Result(false, "Company not found!");

                return new Result(true, "Success", company);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Admin Company Verification
        public Result UpdateVerification(string companyId, bool verified)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(companyId))
                    return new Result(false, "Company ID is required!");

                Company? company = jobPortalContext.Companies
                    .FirstOrDefault(x => x.CompanyId == companyId);

                if (company == null)
                    return new Result(false, "Company not found!");

                company.Verified = verified;

                company.VerificationStatus = verified
                    ? "Verified"
                    : "Rejected";

                return Result.DBCommit(
                    jobPortalContext,
                    verified
                        ? "Company Verified Successfully!"
                        : "Company Rejected Successfully!",
                    null,
                    company
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Validate Logo
        private static void ValidateLogo(IFormFile? file)
        {
            if (file == null)
                return;

            if (file.Length == 0)
                throw new Exception("Logo file is empty!");

            if (file.Length > 5 * 1024 * 1024)
                throw new Exception("Logo size must not exceed 5 MB!");

            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!LogoExtensions.Contains(extension))
                throw new Exception("Invalid logo file format!");
        }

        // Save Logo
        private string? SaveLogo(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            Directory.CreateDirectory(uploadFolder);

            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            string fileName = Guid.NewGuid().ToString("N") + extension;

            string fullPath = Path.Combine(uploadFolder, fileName);

            using FileStream stream = new(
                fullPath,
                FileMode.CreateNew
            );

            file.CopyTo(stream);

            return "/uploads/companies/" + fileName;
        }

        // Delete Old Logo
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
