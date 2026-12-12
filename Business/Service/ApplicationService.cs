
using Business.FormModel;
using Database.Context;
using Database.Model;
using Microsoft.EntityFrameworkCore;

namespace Business.Service
{
    public class ApplicationService
    {
        private readonly JobPortalContext jobPortalContext = new();

        // Apply For Job
        public Result Apply(Application application, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                if (string.IsNullOrWhiteSpace(application.JobId))
                    return new Result(false, "Job ID is required!");

                if (application.ExpectedSalary < 0)
                    return new Result(false, "Invalid expected salary!");

                // Check User
                User? user = jobPortalContext.Users.FirstOrDefault(
                    x => x.UserId == userId && x.IsActive
                );

                if (user == null)
                    return new Result(false, "User not found or inactive!");

                // Check Job
                Job? job = jobPortalContext.Jobs
                    .Include(x => x.Company)
                    .FirstOrDefault(x => x.JobId == application.JobId);

                if (job == null)
                    return new Result(false, "Job not found!");

                if (job.Status != "Active")
                    return new Result(false, "This job is not available!");

                if (job.Deadline.HasValue &&
                    job.Deadline.Value.Date < DateTime.Today)
                    return new Result(false, "Application deadline has expired!");

                if (job.Company == null ||
                    !job.Company.Verified ||
                    job.Company.VerificationStatus != "Verified")
                    return new Result(false, "Company is not verified!");

                // Check Duplicate Application
                bool exists = jobPortalContext.Applications.Any(
                    x => x.JobId == application.JobId &&
                         x.UserId == userId
                );

                if (exists)
                    return new Result(false, "You have already applied for this job!");

                // Create Application
                Application applicationInfo = new()
                {
                    ApplicationId = Guid.NewGuid().ToString(),

                    JobId = application.JobId,

                    UserId = userId,

                    CoverLetter = application.CoverLetter,

                    ExpectedSalary = application.ExpectedSalary,

                    Status = "Pending"
                };

                jobPortalContext.Applications.Add(applicationInfo);

                var data = new
                {
                    applicationInfo.ApplicationId,
                    applicationInfo.JobId,
                    applicationInfo.UserId,
                    applicationInfo.Status
                };

                return Result.DBCommit(
                    jobPortalContext,
                    "Application Submitted Successfully!",
                    null,
                    data
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Update Application
        public Result Update(Application application, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(application.ApplicationId))
                    return new Result(false, "Application ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                if (application.ExpectedSalary < 0)
                    return new Result(false, "Invalid expected salary!");

                Application? applicationInfo =
                    jobPortalContext.Applications.FirstOrDefault(
                        x => x.ApplicationId == application.ApplicationId &&
                             x.UserId == userId
                    );

                if (applicationInfo == null)
                    return new Result(false, "Application not found!");

                if (applicationInfo.Status != "Pending")
                    return new Result(false, "Only pending applications can be updated!");

                applicationInfo.CoverLetter = application.CoverLetter;

                applicationInfo.ExpectedSalary = application.ExpectedSalary;

                var data = new
                {
                    applicationInfo.ApplicationId,
                    applicationInfo.CoverLetter,
                    applicationInfo.ExpectedSalary,
                    applicationInfo.Status
                };

                return Result.DBCommit(
                    jobPortalContext,
                    "Application Updated Successfully!",
                    null,
                    data
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Withdraw Application
        public Result Withdraw(string applicationId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(applicationId))
                    return new Result(false, "Application ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                Application? application = jobPortalContext.Applications
                    .FirstOrDefault(
                        x => x.ApplicationId == applicationId &&
                             x.UserId == userId
                    );

                if (application == null)
                    return new Result(false, "Application not found!");

                if (application.Status != "Pending" &&
                    application.Status != "Reviewed")
                    return new Result(false, "Application cannot be withdrawn!");

                application.Status = "Withdrawn";

                return Result.DBCommit(
                    jobPortalContext,
                    "Application Withdrawn Successfully!",
                    null,
                    application.ApplicationId
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // JobSeeker Application List
        public Result MyApplications(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                var applications = jobPortalContext.Applications
                    .AsNoTracking()
                    .Where(x => x.UserId == userId)
                    .Select(x => new
                    {
                        x.ApplicationId,
                        x.JobId,
                        JobTitle = x.Job!.Title,
                        x.Job!.Company!.CompanyName,
                        CompanyLogo = x.Job!.Company!.Logo,
                        x.CoverLetter,
                        x.ExpectedSalary,
                        x.Status
                    })
                    .ToList();

                return new Result(true, "Success", applications);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Employer Job-wise Applicant List
        public Result JobApplications(string jobId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(jobId))
                    return new Result(false, "Job ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                // Check Job Ownership
                bool jobExists = jobPortalContext.Jobs.Any(
                    x => x.JobId == jobId &&
                         x.Company != null &&
                         x.Company.UserId == userId
                );

                if (!jobExists)
                    return new Result(false, "Job not found!");

                var applications = jobPortalContext.Applications
                    .AsNoTracking()
                    .Where(x => x.JobId == jobId)
                    .Select(x => new
                    {
                        x.ApplicationId,
                        x.UserId,
                        ApplicantName = x.User!.UserName,
                        ApplicantEmail = x.User!.UserEmail,
                        x.CoverLetter,
                        x.ExpectedSalary,
                        x.Status
                    })
                    .ToList();

                return new Result(true, "Success", applications);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single Application
        public Result Single(string applicationId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(applicationId))
                    return new Result(false, "Application ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                var application = jobPortalContext.Applications
                    .AsNoTracking()
                    .Where(x =>
                        x.ApplicationId == applicationId &&
                        (
                            x.UserId == userId ||
                            (x.Job != null &&
                             x.Job.Company != null &&
                             x.Job.Company.UserId == userId)
                        )
                    )
                    .Select(x => new
                    {
                        x.ApplicationId,
                        x.JobId,
                        JobTitle = x.Job!.Title,
                        x.Job!.Company!.CompanyName,
                        x.UserId,
                        ApplicantName = x.User!.UserName,
                        ApplicantEmail = x.User!.UserEmail,
                        x.CoverLetter,
                        x.ExpectedSalary,
                        x.Status
                    })
                    .FirstOrDefault();

                if (application == null)
                    return new Result(false, "Application not found!");

                return new Result(true, "Success", application);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Update Application Status (Employer)
        public Result UpdateStatus(
            string applicationId,
            string userId,
            string status)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(applicationId))
                    return new Result(false, "Application ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                string[] allowedStatuses =
                [
                    "Reviewed",
                    "Shortlisted",
                    "Rejected"
                ];

                string? selectedStatus = allowedStatuses.FirstOrDefault(
                    x => x.Equals(
                        status,
                        StringComparison.OrdinalIgnoreCase
                    )
                );

                if (selectedStatus == null)
                    return new Result(false, "Invalid application status!");

                Application? application = jobPortalContext.Applications
                    .Include(x => x.Job)
                    .ThenInclude(x => x!.Company)
                    .FirstOrDefault(
                        x => x.ApplicationId == applicationId &&
                             x.Job != null &&
                             x.Job.Company != null &&
                             x.Job.Company.UserId == userId
                    );

                if (application == null)
                    return new Result(false, "Application not found!");

                if (application.Status == "Withdrawn" ||
                    application.Status == "Rejected")
                    return new Result(false, "Application status cannot be changed!");

                application.Status = selectedStatus;

                return Result.DBCommit(
                    jobPortalContext,
                    "Application Status Updated Successfully!",
                    null,
                    application.ApplicationId
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }
    }
}
