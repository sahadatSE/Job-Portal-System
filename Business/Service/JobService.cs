
using Database.Context;
using Database.Model;
using Database.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace Business.Service
{
    public class JobService
    {
        private readonly JobPortalContext jobPortalContext = new();

        // Validate Job Information
        private static string? ValidateJob(JobViewModel job)
        {
            if (string.IsNullOrWhiteSpace(job.Title))
                return "Job title is required!";

            if (string.IsNullOrWhiteSpace(job.Description))
                return "Job description is required!";

            if (job.Vacancy < 1)
                return "Vacancy must be at least 1!";

            if (job.Deadline.HasValue &&
                job.Deadline.Value.Date < DateTime.Today)
                return "Deadline cannot be in the past!";

            if (job.SalaryMin.HasValue &&
                job.SalaryMax.HasValue &&
                job.SalaryMin > job.SalaryMax)
                return "Minimum salary cannot exceed maximum salary!";

            if (job.ExperienceMin.HasValue &&
                job.ExperienceMax.HasValue &&
                job.ExperienceMin > job.ExperienceMax)
                return "Minimum experience cannot exceed maximum experience!";

            return null;
        }

        // Create Job
        public Result Create(JobViewModel job, string companyId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                if (string.IsNullOrWhiteSpace(companyId))
                    return new Result(false, "Company ID is required!");

                string? validationMessage = ValidateJob(job);

                if (validationMessage != null)
                    return new Result(false, validationMessage);

                // Check Company Ownership
                Company? company = jobPortalContext.Companies
                    .FirstOrDefault(
                        x => x.CompanyId == companyId &&
                             x.UserId == userId
                    );

                if (company == null)
                    return new Result(false, "Company not found!");

                // Check Company Verification
                if (!company.Verified ||
                    company.VerificationStatus != "Verified")
                    return new Result(false, "Company is not verified!");

                // Create Job
                Job jobInfo = new()
                {
                    JobId = Guid.NewGuid().ToString(),

                    Title = job.Title.Trim(),

                    Category = job.Category,

                    Industry = job.Industry,

                    Description = job.Description.Trim(),

                    Requirements = job.Requirements,

                    RequiredSkills = job.RequiredSkills,

                    Responsibilities = job.Responsibilities,

                    Salary = job.Salary,

                    SalaryMin = job.SalaryMin,

                    SalaryMax = job.SalaryMax,

                    Location = job.Location,

                    Workplace = job.Workplace,

                    Experience = job.Experience,

                    ExperienceMin = job.ExperienceMin,

                    ExperienceMax = job.ExperienceMax,

                    Education = job.Education,

                    JobType = job.JobType,

                    Deadline = job.Deadline,

                    Vacancy = job.Vacancy,

                    Status = "Active",

                    CompanyId = companyId
                };

                jobPortalContext.Jobs.Add(jobInfo);

                var data = new
                {
                    jobInfo.JobId,
                    jobInfo.Title,
                    jobInfo.Category,
                    jobInfo.Salary,
                    jobInfo.Location,
                    jobInfo.Status,
                    jobInfo.CompanyId
                };

                return Result.DBCommit(
                    jobPortalContext,
                    "Job Posted Successfully!",
                    null,
                    data
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Update Job
        public Result Update(JobViewModel job, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(job.JobId))
                    return new Result(false, "Job ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                string? validationMessage = ValidateJob(job);

                if (validationMessage != null)
                    return new Result(false, validationMessage);

                // Check Job Ownership
                Job? jobInfo = jobPortalContext.Jobs
                    .Include(x => x.Company)
                    .FirstOrDefault(
                        x => x.JobId == job.JobId &&
                             x.Company != null &&
                             x.Company.UserId == userId
                    );

                if (jobInfo == null)
                    return new Result(false, "Job not found!");

                if (jobInfo.Status == "Closed")
                    return new Result(false, "Closed job cannot be updated!");

                if (jobInfo.Company == null ||
                    !jobInfo.Company.Verified)
                    return new Result(false, "Company is not verified!");

                // Update Job Information
                jobInfo.Title = job.Title.Trim();

                jobInfo.Category = job.Category;

                jobInfo.Industry = job.Industry;

                jobInfo.Description = job.Description.Trim();

                jobInfo.Requirements = job.Requirements;

                jobInfo.RequiredSkills = job.RequiredSkills;

                jobInfo.Responsibilities = job.Responsibilities;

                jobInfo.Salary = job.Salary;

                jobInfo.SalaryMin = job.SalaryMin;

                jobInfo.SalaryMax = job.SalaryMax;

                jobInfo.Location = job.Location;

                jobInfo.Workplace = job.Workplace;

                jobInfo.Experience = job.Experience;

                jobInfo.ExperienceMin = job.ExperienceMin;

                jobInfo.ExperienceMax = job.ExperienceMax;

                jobInfo.Education = job.Education;

                jobInfo.JobType = job.JobType;

                jobInfo.Deadline = job.Deadline;

                jobInfo.Vacancy = job.Vacancy;

                var data = new
                {
                    jobInfo.JobId,
                    jobInfo.Title,
                    jobInfo.Category,
                    jobInfo.Salary,
                    jobInfo.Location,
                    jobInfo.Status,
                    jobInfo.CompanyId
                };

                return Result.DBCommit(
                    jobPortalContext,
                    "Job Updated Successfully!",
                    null,
                    data
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // All Active Jobs
        public Result List()
        {
            try
            {
                var jobs = jobPortalContext.Jobs
                    .AsNoTracking()
                    .Where(x =>
                        x.Status == "Active" &&
                        x.Company != null &&
                        x.Company.Verified
                    )
                    .Select(x => new
                    {
                        x.JobId,
                        x.Title,
                        x.Category,
                        x.Industry,
                        x.Description,
                        x.RequiredSkills,
                        x.Salary,
                        x.SalaryMin,
                        x.SalaryMax,
                        x.Location,
                        x.Workplace,
                        x.Experience,
                        x.ExperienceMin,
                        x.ExperienceMax,
                        x.Education,
                        x.JobType,
                        x.Deadline,
                        x.Vacancy,
                        x.Status,
                        x.CompanyId,
                        x.Company!.CompanyName,
                        CompanyLogo = x.Company.Logo
                    })
                    .ToList();

                return new Result(true, "Success", jobs);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single Job
        public Result Single(string Id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Id))
                    return new Result(false, "Job ID is required!");

                var job = jobPortalContext.Jobs
                    .AsNoTracking()
                    .Where(x =>
                        x.JobId == Id &&
                        x.Status == "Active" &&
                        x.Company != null &&
                        x.Company.Verified
                    )
                    .Select(x => new
                    {
                        x.JobId,
                        x.Title,
                        x.Category,
                        x.Industry,
                        x.Description,
                        x.Requirements,
                        x.RequiredSkills,
                        x.Responsibilities,
                        x.Salary,
                        x.SalaryMin,
                        x.SalaryMax,
                        x.Location,
                        x.Workplace,
                        x.Experience,
                        x.ExperienceMin,
                        x.ExperienceMax,
                        x.Education,
                        x.JobType,
                        x.Deadline,
                        x.Vacancy,
                        x.Status,
                        x.CompanyId,
                        x.Company!.CompanyName,
                        CompanyLogo = x.Company.Logo,
                        CompanyWebsite = x.Company.Website
                    })
                    .FirstOrDefault();

                if (job == null)
                    return new Result(false, "Job not found!");

                return new Result(true, "Success", job);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Search Jobs
        public Result Search(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return new Result(false, "Search keyword is required!");

                string keyword = $"%{searchTerm.Trim()}%";

                var jobs = jobPortalContext.Jobs
                    .AsNoTracking()
                    .Where(x =>
                        x.Status == "Active" &&
                        x.Company != null &&
                        x.Company.Verified &&
                        (
                            EF.Functions.ILike(x.Title, keyword) ||
                            (x.Category != null &&
                             EF.Functions.ILike(x.Category, keyword)) ||
                            (x.Industry != null &&
                             EF.Functions.ILike(x.Industry, keyword)) ||
                            (x.Location != null &&
                             EF.Functions.ILike(x.Location, keyword)) ||
                            (x.RequiredSkills != null &&
                             EF.Functions.ILike(x.RequiredSkills, keyword))
                        )
                    )
                    .Select(x => new
                    {
                        x.JobId,
                        x.Title,
                        x.Category,
                        x.Salary,
                        x.Location,
                        x.JobType,
                        x.Deadline,
                        x.CompanyId,
                        x.Company!.CompanyName,
                        CompanyLogo = x.Company.Logo
                    })
                    .ToList();

                return new Result(true, "Success", jobs);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Company Wise Job List
        public Result CompanyJobs(string companyId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(companyId))
                    return new Result(false, "Company ID is required!");

                var jobs = jobPortalContext.Jobs
                    .AsNoTracking()
                    .Where(x =>
                        x.CompanyId == companyId &&
                        x.Status == "Active" &&
                        x.Company != null &&
                        x.Company.Verified
                    )
                    .Select(x => new
                    {
                        x.JobId,
                        x.Title,
                        x.Category,
                        x.Salary,
                        x.Location,
                        x.JobType,
                        x.Deadline,
                        x.Vacancy,
                        x.Status
                    })
                    .ToList();

                return new Result(true, "Success", jobs);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Employer's Own Job List
        public Result MyJobs(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                var jobs = jobPortalContext.Jobs
                    .AsNoTracking()
                    .Where(x =>
                        x.Company != null &&
                        x.Company.UserId == userId
                    )
                    .Select(x => new
                    {
                        x.JobId,
                        x.Title,
                        x.Category,
                        x.Salary,
                        x.Location,
                        x.JobType,
                        x.Deadline,
                        x.Vacancy,
                        x.Status,
                        x.CompanyId
                    })
                    .ToList();

                return new Result(true, "Success", jobs);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Close Job
        public Result Close(string jobId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(jobId))
                    return new Result(false, "Job ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                Job? job = jobPortalContext.Jobs
                    .Include(x => x.Company)
                    .FirstOrDefault(
                        x => x.JobId == jobId &&
                             x.Company != null &&
                             x.Company.UserId == userId
                    );

                if (job == null)
                    return new Result(false, "Job not found!");

                if (job.Status == "Closed")
                    return new Result(false, "Job is already closed!");

                job.Status = "Closed";

                return Result.DBCommit(
                    jobPortalContext,
                    "Job Closed Successfully!",
                    null,
                    job.JobId
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }
    }
}
