
using Database.Context;
using Database.Model;
using Microsoft.EntityFrameworkCore;

namespace Business.Service
{
    public class SavedJobService
    {
        private readonly JobPortalContext jobPortalContext = new();

        // Save Job
        public Result Save(string jobId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                if (string.IsNullOrWhiteSpace(jobId))
                    return new Result(false, "Job ID is required!");

                // Check User
                bool userExists = jobPortalContext.Users.Any(
                    x => x.UserId == userId && x.IsActive
                );

                if (!userExists)
                    return new Result(false, "User not found or inactive!");

                // Check Job
                Job? job = jobPortalContext.Jobs
                    .Include(x => x.Company)
                    .FirstOrDefault(x => x.JobId == jobId);

                if (job == null)
                    return new Result(false, "Job not found!");

                if (job.Status != "Active")
                    return new Result(false, "This job is not available!");

                if (job.Deadline.HasValue &&
                    job.Deadline.Value.Date < DateTime.Today)
                    return new Result(false, "Job deadline has expired!");

                if (job.Company == null ||
                    !job.Company.Verified ||
                    job.Company.VerificationStatus != "Verified")
                    return new Result(false, "Company is not verified!");

                // Check Already Saved
                bool exists = jobPortalContext.SavedJobs.Any(
                    x => x.UserId == userId &&
                         x.JobId == jobId
                );

                if (exists)
                    return new Result(false, "Job already saved!");

                // Create Saved Job
                SavedJob savedJob = new()
                {
                    SavedJobId = Guid.NewGuid().ToString(),
                    UserId = userId,
                    JobId = jobId
                };

                jobPortalContext.SavedJobs.Add(savedJob);

                var data = new
                {
                    savedJob.SavedJobId,
                    savedJob.UserId,
                    savedJob.JobId
                };

                return Result.DBCommit(
                    jobPortalContext,
                    "Job Saved Successfully!",
                    null,
                    data
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Remove Saved Job
        public Result Remove(string jobId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(jobId))
                    return new Result(false, "Job ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                SavedJob? savedJob = jobPortalContext.SavedJobs
                    .FirstOrDefault(
                        x => x.JobId == jobId &&
                             x.UserId == userId
                    );

                if (savedJob == null)
                    return new Result(false, "Saved job not found!");

                jobPortalContext.SavedJobs.Remove(savedJob);

                return Result.DBCommit(
                    jobPortalContext,
                    "Saved Job Removed Successfully!",
                    null,
                    savedJob.SavedJobId
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // My Saved Jobs
        public Result List(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                var savedJobs = jobPortalContext.SavedJobs
                    .AsNoTracking()
                    .Where(x => x.UserId == userId)
                    .Select(x => new
                    {
                        x.SavedJobId,
                        x.JobId,
                        x.UserId,

                        x.Job!.Title,
                        x.Job!.Category,
                        x.Job!.Salary,
                        x.Job!.SalaryMin,
                        x.Job!.SalaryMax,
                        x.Job!.Location,
                        x.Job!.JobType,
                        x.Job!.Deadline,
                        JobStatus = x.Job!.Status,

                        x.Job!.Company!.CompanyName,
                        CompanyLogo = x.Job!.Company!.Logo,
                        CompanyVerified = x.Job!.Company!.Verified
                    })
                    .ToList();

                return new Result(true, "Success", savedJobs);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single Saved Job

        public Result Single(string savedJobId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(savedJobId))
                    return new Result(false, "Saved Job ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                var savedJob = jobPortalContext.SavedJobs
                    .AsNoTracking()
                    .Where(x =>
                        x.SavedJobId == savedJobId &&
                        x.UserId == userId
                    )
                    .Select(x => new
                    {
                        x.SavedJobId,
                        x.JobId,
                        x.UserId,

                        JobTitle = x.Job!.Title,
                        x.Job!.Description,
                        x.Job!.Requirements,
                        x.Job!.RequiredSkills,
                        x.Job!.Salary,
                        x.Job!.Location,
                        x.Job!.JobType,
                        x.Job!.Experience,
                        x.Job!.Education,
                        x.Job!.Deadline,
                        JobStatus = x.Job!.Status,

                        x.Job!.Company!.CompanyName,
                        CompanyLogo = x.Job!.Company!.Logo,
                        CompanyWebsite = x.Job!.Company!.Website
                    })
                    .FirstOrDefault();

                if (savedJob == null)
                    return new Result(false, "Saved job not found!");

                return new Result(true, "Success", savedJob);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }


        // Check Saved Job
        public Result IsSaved(string jobId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(jobId))
                    return new Result(false, "Job ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                bool isSaved = jobPortalContext.SavedJobs.Any(
                    x => x.JobId == jobId &&
                         x.UserId == userId
                );

                return new Result(
                    true,
                    "Success",
                    isSaved
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }
    }
}
