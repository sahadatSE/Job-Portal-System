
using Database.Context;
using Database.Model;
using Microsoft.EntityFrameworkCore;

namespace Business.Service
{
    public class SubscriptionService
    {
        private readonly JobPortalContext jobPortalContext = new();

        // Create Subscription
        public Result Create(string userId, string subscriptionPlanId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                if (string.IsNullOrWhiteSpace(subscriptionPlanId))
                    return new Result(false, "Subscription Plan ID is required!");

                // Check User
                User? user = jobPortalContext.Users.FirstOrDefault(
                    x => x.UserId == userId && x.IsActive
                );

                if (user == null)
                    return new Result(false, "User not found or inactive!");

                // Check Subscription Plan
                SubscriptionPlan? plan =
                    jobPortalContext.SubscriptionPlans.FirstOrDefault(
                        x => x.SubscriptionPlanId == subscriptionPlanId &&
                             x.IsActive
                    );

                if (plan == null)
                    return new Result(false, "Subscription plan not found or inactive!");

                if (plan.DurationDays <= 0 || plan.Price < 0)
                    return new Result(false, "Invalid subscription plan!");

                DateTime now = DateTime.UtcNow;

                // Check Existing Active Subscription
                bool activeExists = jobPortalContext.Subscriptions.Any(
                    x => x.UserId == userId &&
                         x.Status == "Active" &&
                         x.EndDate > now
                );

                if (activeExists)
                    return new Result(false, "You already have an active subscription!");

                // Check Existing Pending Subscription
                Subscription? pendingSubscription =
                    jobPortalContext.Subscriptions.FirstOrDefault(
                        x => x.UserId == userId &&
                             x.Status == "Pending"
                    );

                if (pendingSubscription != null)
                {
                    if (pendingSubscription.SubscriptionPlanId == subscriptionPlanId)
                    {
                        return new Result(
                            true,
                            "Pending subscription already exists. Continue payment.",
                            new
                            {
                                pendingSubscription.SubscriptionId,
                                pendingSubscription.SubscriptionPlanId,
                                pendingSubscription.Status,
                                PaymentRequired = plan.Price > 0
                            }
                        );
                    }

                    return new Result(
                        false,
                        "You already have a pending subscription!"
                    );
                }

                // Create Subscription
                bool isFreePlan = plan.Price == 0;

                Subscription subscriptionInfo = new()
                {
                    SubscriptionId = Guid.NewGuid().ToString(),

                    StartDate = now,

                    EndDate = isFreePlan
                        ? now.AddDays(plan.DurationDays)
                        : now,

                    Status = isFreePlan ? "Active" : "Pending",

                    AutoRenew = false,

                    JobPostUsed = 0,

                    AiMatchUsed = 0,

                    AiEvaluationUsed = 0,

                    LastUsageReset = isFreePlan ? now : null,

                    UserId = userId,

                    SubscriptionPlanId = subscriptionPlanId
                };

                jobPortalContext.Subscriptions.Add(subscriptionInfo);

                var data = new
                {
                    subscriptionInfo.SubscriptionId,
                    subscriptionInfo.UserId,
                    subscriptionInfo.SubscriptionPlanId,
                    plan.PlanName,
                    plan.Price,
                    subscriptionInfo.StartDate,
                    subscriptionInfo.EndDate,
                    subscriptionInfo.Status,
                    PaymentRequired = !isFreePlan
                };

                return Result.DBCommit(
                    jobPortalContext,
                    isFreePlan
                        ? "Free Subscription Activated Successfully!"
                        : "Subscription Created! Please Complete Payment.",
                    null,
                    data
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // My Subscriptions
        public Result MySubscriptions(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                var subscriptions = jobPortalContext.Subscriptions
                    .AsNoTracking()
                    .Where(x => x.UserId == userId)
                    .OrderByDescending(x => x.StartDate)
                    .Select(x => new
                    {
                        x.SubscriptionId,
                        x.SubscriptionPlanId,

                        x.SubscriptionPlan!.PlanName,
                        x.SubscriptionPlan!.Price,
                        x.SubscriptionPlan!.BillingCycle,

                        x.StartDate,
                        x.EndDate,
                        x.Status,
                        x.AutoRenew,

                        x.JobPostUsed,
                        x.SubscriptionPlan!.JobPostLimit,

                        x.AiMatchUsed,
                        x.SubscriptionPlan!.AiMatchLimit,

                        x.AiEvaluationUsed,
                        x.SubscriptionPlan!.AiEvaluationLimit,

                        x.LastUsageReset
                    })
                    .ToList();

                return new Result(true, "Success", subscriptions);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Current Active Subscription
        public Result Current(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                DateTime now = DateTime.UtcNow;

                var subscription = jobPortalContext.Subscriptions
                    .AsNoTracking()
                    .Where(x =>
                        x.UserId == userId &&
                        x.Status == "Active" &&
                        x.EndDate > now
                    )
                    .OrderByDescending(x => x.EndDate)
                    .Select(x => new
                    {
                        x.SubscriptionId,
                        x.SubscriptionPlanId,

                        x.SubscriptionPlan!.PlanName,
                        x.SubscriptionPlan!.Price,
                        x.SubscriptionPlan!.BillingCycle,

                        x.StartDate,
                        x.EndDate,
                        x.Status,
                        x.AutoRenew,

                        x.JobPostUsed,
                        x.SubscriptionPlan!.JobPostLimit,

                        x.AiMatchUsed,
                        x.SubscriptionPlan!.AiMatchLimit,

                        x.AiEvaluationUsed,
                        x.SubscriptionPlan!.AiEvaluationLimit
                    })
                    .FirstOrDefault();

                if (subscription == null)
                    return new Result(false, "No active subscription found!");

                // Calculate Days Remaining in C#
                int daysRemaining = Math.Max(
                    0,
                    (subscription.EndDate.Date - now.Date).Days
                );

                var data = new
                {
                    subscription.SubscriptionId,
                    subscription.SubscriptionPlanId,
                    subscription.PlanName,
                    subscription.Price,
                    subscription.BillingCycle,
                    subscription.StartDate,
                    subscription.EndDate,
                    subscription.Status,
                    subscription.AutoRenew,

                    subscription.JobPostUsed,
                    subscription.JobPostLimit,

                    subscription.AiMatchUsed,
                    subscription.AiMatchLimit,

                    subscription.AiEvaluationUsed,
                    subscription.AiEvaluationLimit,

                    DaysRemaining = daysRemaining
                };

                return new Result(true, "Success", data);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single Subscription
        public Result Single(string subscriptionId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(subscriptionId))
                    return new Result(false, "Subscription ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                var subscription = jobPortalContext.Subscriptions
                    .AsNoTracking()
                    .Where(x =>
                        x.SubscriptionId == subscriptionId &&
                        x.UserId == userId
                    )
                    .Select(x => new
                    {
                        x.SubscriptionId,
                        x.UserId,
                        x.SubscriptionPlanId,

                        x.SubscriptionPlan!.PlanName,
                        x.SubscriptionPlan!.Price,
                        x.SubscriptionPlan!.BillingCycle,

                        x.StartDate,
                        x.EndDate,
                        x.Status,
                        x.AutoRenew,

                        x.JobPostUsed,
                        x.SubscriptionPlan!.JobPostLimit,

                        x.AiMatchUsed,
                        x.SubscriptionPlan!.AiMatchLimit,

                        x.AiEvaluationUsed,
                        x.SubscriptionPlan!.AiEvaluationLimit,

                        x.LastUsageReset
                    })
                    .FirstOrDefault();

                if (subscription == null)
                    return new Result(false, "Subscription not found!");

                return new Result(true, "Success", subscription);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // All Subscriptions (Admin)
        public Result List()
        {
            try
            {
                var subscriptions = jobPortalContext.Subscriptions
                    .AsNoTracking()
                    .OrderByDescending(x => x.StartDate)
                    .Select(x => new
                    {
                        x.SubscriptionId,
                        x.UserId,

                        x.User!.UserName,
                        x.User!.UserEmail,

                        x.SubscriptionPlanId,
                        x.SubscriptionPlan!.PlanName,
                        x.SubscriptionPlan!.Price,

                        x.StartDate,
                        x.EndDate,
                        x.Status,
                        x.AutoRenew,

                        x.JobPostUsed,
                        x.AiMatchUsed,
                        x.AiEvaluationUsed
                    })
                    .ToList();

                return new Result(true, "Success", subscriptions);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Expire Subscriptions
        public Result ExpireSubscriptions()
        {
            try
            {
                DateTime now = DateTime.UtcNow;

                var expiredSubscriptions = jobPortalContext.Subscriptions
                    .Where(x =>
                        x.Status == "Active" &&
                        x.EndDate <= now
                    )
                    .ToList();

                if (expiredSubscriptions.Count == 0)
                    return new Result(true, "No expired subscriptions found!", 0);

                foreach (Subscription subscription in expiredSubscriptions)
                {
                    subscription.Status = "Expired";
                }

                return Result.DBCommit(
                    jobPortalContext,
                    "Expired Subscriptions Updated Successfully!",
                    null,
                    expiredSubscriptions.Count
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }
    }
}
