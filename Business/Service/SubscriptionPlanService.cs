
using Database.Context;
using Database.Model;
using Microsoft.EntityFrameworkCore;

namespace Business.Service
{
    public class SubscriptionPlanService
    {
        private readonly JobPortalContext jobPortalContext = new();

        // Escape PostgreSQL LIKE special characters
        private static string EscapeLikePattern(string value)
        {
            return value.Replace("!", "!!")
                        .Replace("%", "!%")
                        .Replace("_", "!_");
        }

        // Validate Subscription Plan
        private static string? ValidatePlan(SubscriptionPlan plan)
        {
            if (string.IsNullOrWhiteSpace(plan.PlanName))
                return "Plan name is required!";

            if (string.IsNullOrWhiteSpace(plan.TargetRole))
                return "Target role is required!";

            if (string.IsNullOrWhiteSpace(plan.BillingCycle))
                return "Billing cycle is required!";

            if (plan.Price < 0)
                return "Price cannot be negative!";

            if (plan.DurationDays <= 0)
                return "Duration must be greater than zero!";

            if (plan.JobPostLimit < 0 ||
                plan.AiMatchLimit < 0 ||
                plan.AiEvaluationLimit < 0)
                return "Plan limits cannot be negative!";

            return null;
        }

        // Create Subscription Plan
        public Result Create(SubscriptionPlan plan)
        {
            try
            {
                string? validationMessage = ValidatePlan(plan);

                if (validationMessage != null)
                    return new Result(false, validationMessage);

                string planName = EscapeLikePattern(plan.PlanName.Trim());
                string targetRole = EscapeLikePattern(plan.TargetRole.Trim());

                bool exists = jobPortalContext.SubscriptionPlans.Any(
                    x => EF.Functions.ILike(x.PlanName, planName, "!") &&
                         EF.Functions.ILike(x.TargetRole, targetRole, "!")
                );

                if (exists)
                    return new Result(false, "Subscription plan already exists!");

                SubscriptionPlan planInfo = new()
                {
                    SubscriptionPlanId = Guid.NewGuid().ToString(),

                    PlanName = plan.PlanName.Trim(),

                    TargetRole = plan.TargetRole.Trim(),

                    Description = plan.Description?.Trim(),

                    Price = plan.Price,

                    BillingCycle = plan.BillingCycle.Trim(),

                    DurationDays = plan.DurationDays,

                    JobPostLimit = plan.JobPostLimit,

                    AiMatchLimit = plan.AiMatchLimit,

                    AiEvaluationLimit = plan.AiEvaluationLimit,

                    Features = plan.Features,

                    IsActive = plan.IsActive
                };

                jobPortalContext.SubscriptionPlans.Add(planInfo);

                var data = new
                {
                    planInfo.SubscriptionPlanId,
                    planInfo.PlanName,
                    planInfo.TargetRole,
                    planInfo.Price,
                    planInfo.BillingCycle,
                    planInfo.DurationDays,
                    planInfo.IsActive
                };

                return Result.DBCommit(
                    jobPortalContext,
                    "Subscription Plan Created Successfully!",
                    null,
                    data
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Update Subscription Plan
        public Result Update(SubscriptionPlan plan)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(plan.SubscriptionPlanId))
                    return new Result(false, "Subscription Plan ID is required!");

                string? validationMessage = ValidatePlan(plan);

                if (validationMessage != null)
                    return new Result(false, validationMessage);

                SubscriptionPlan? planInfo =
                    jobPortalContext.SubscriptionPlans.FirstOrDefault(
                        x => x.SubscriptionPlanId == plan.SubscriptionPlanId
                    );

                if (planInfo == null)
                    return new Result(false, "Subscription plan not found!");

                string planName = EscapeLikePattern(plan.PlanName.Trim());
                string targetRole = EscapeLikePattern(plan.TargetRole.Trim());

                bool exists = jobPortalContext.SubscriptionPlans.Any(
                    x => EF.Functions.ILike(x.PlanName, planName, "!") &&
                         EF.Functions.ILike(x.TargetRole, targetRole, "!") &&
                         x.SubscriptionPlanId != plan.SubscriptionPlanId
                );

                if (exists)
                    return new Result(false, "Subscription plan already exists!");

                planInfo.PlanName = plan.PlanName.Trim();

                planInfo.TargetRole = plan.TargetRole.Trim();

                planInfo.Description = plan.Description?.Trim();

                planInfo.Price = plan.Price;

                planInfo.BillingCycle = plan.BillingCycle.Trim();

                planInfo.DurationDays = plan.DurationDays;

                planInfo.JobPostLimit = plan.JobPostLimit;

                planInfo.AiMatchLimit = plan.AiMatchLimit;

                planInfo.AiEvaluationLimit = plan.AiEvaluationLimit;

                planInfo.Features = plan.Features;

                planInfo.IsActive = plan.IsActive;

                var data = new
                {
                    planInfo.SubscriptionPlanId,
                    planInfo.PlanName,
                    planInfo.TargetRole,
                    planInfo.Price,
                    planInfo.BillingCycle,
                    planInfo.DurationDays,
                    planInfo.IsActive
                };

                return Result.DBCommit(
                    jobPortalContext,
                    "Subscription Plan Updated Successfully!",
                    null,
                    data
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Active Subscription Plan List
        public Result List()
        {
            try
            {
                var plans = jobPortalContext.SubscriptionPlans
                    .AsNoTracking()
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.Price)
                    .Select(x => new
                    {
                        x.SubscriptionPlanId,
                        x.PlanName,
                        x.TargetRole,
                        x.Description,
                        x.Price,
                        x.BillingCycle,
                        x.DurationDays,
                        x.JobPostLimit,
                        x.AiMatchLimit,
                        x.AiEvaluationLimit,
                        x.Features,
                        x.IsActive
                    })
                    .ToList();

                return new Result(true, "Success", plans);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // All Subscription Plans (Admin)
        public Result AllList()
        {
            try
            {
                var plans = jobPortalContext.SubscriptionPlans
                    .AsNoTracking()
                    .OrderBy(x => x.Price)
                    .Select(x => new
                    {
                        x.SubscriptionPlanId,
                        x.PlanName,
                        x.TargetRole,
                        x.Description,
                        x.Price,
                        x.BillingCycle,
                        x.DurationDays,
                        x.JobPostLimit,
                        x.AiMatchLimit,
                        x.AiEvaluationLimit,
                        x.Features,
                        x.IsActive
                    })
                    .ToList();

                return new Result(true, "Success", plans);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single Active Subscription Plan
        public Result Single(string Id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Id))
                    return new Result(false, "Subscription Plan ID is required!");

                var plan = jobPortalContext.SubscriptionPlans
                    .AsNoTracking()
                    .Where(x =>
                        x.SubscriptionPlanId == Id &&
                        x.IsActive
                    )
                    .Select(x => new
                    {
                        x.SubscriptionPlanId,
                        x.PlanName,
                        x.TargetRole,
                        x.Description,
                        x.Price,
                        x.BillingCycle,
                        x.DurationDays,
                        x.JobPostLimit,
                        x.AiMatchLimit,
                        x.AiEvaluationLimit,
                        x.Features,
                        x.IsActive
                    })
                    .FirstOrDefault();

                if (plan == null)
                    return new Result(false, "Subscription plan not found!");

                return new Result(true, "Success", plan);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single Subscription Plan (Admin)
        public Result AdminSingle(string Id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Id))
                    return new Result(false, "Subscription Plan ID is required!");

                var plan = jobPortalContext.SubscriptionPlans
                    .AsNoTracking()
                    .FirstOrDefault(x => x.SubscriptionPlanId == Id);

                if (plan == null)
                    return new Result(false, "Subscription plan not found!");

                return new Result(true, "Success", plan);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Activate Subscription Plan
        public Result Activate(string Id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Id))
                    return new Result(false, "Subscription Plan ID is required!");

                SubscriptionPlan? plan =
                    jobPortalContext.SubscriptionPlans.FirstOrDefault(
                        x => x.SubscriptionPlanId == Id
                    );

                if (plan == null)
                    return new Result(false, "Subscription plan not found!");

                if (plan.IsActive)
                    return new Result(false, "Plan is already active!");

                plan.IsActive = true;

                return Result.DBCommit(
                    jobPortalContext,
                    "Subscription Plan Activated Successfully!",
                    null,
                    plan.SubscriptionPlanId
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Deactivate Subscription Plan
        public Result Deactivate(string Id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Id))
                    return new Result(false, "Subscription Plan ID is required!");

                SubscriptionPlan? plan =
                    jobPortalContext.SubscriptionPlans.FirstOrDefault(
                        x => x.SubscriptionPlanId == Id
                    );

                if (plan == null)
                    return new Result(false, "Subscription plan not found!");

                if (!plan.IsActive)
                    return new Result(false, "Plan is already inactive!");

                plan.IsActive = false;

                return Result.DBCommit(
                    jobPortalContext,
                    "Subscription Plan Deactivated Successfully!",
                    null,
                    plan.SubscriptionPlanId
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }
    }
}
