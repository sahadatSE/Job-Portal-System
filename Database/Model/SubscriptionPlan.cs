
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Database.Model
{
    public class SubscriptionPlan : BaseModel
    {
        [Key]
        public string SubscriptionPlanId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PlanName { get; set; } = string.Empty;

        [Required]
        public string TargetRole { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public string BillingCycle { get; set; } = string.Empty;

        public int DurationDays { get; set; }

        public int JobPostLimit { get; set; }

        public int AiMatchLimit { get; set; }

        public int AiEvaluationLimit { get; set; }

        public string? Features { get; set; }

        public bool IsActive { get; set; }
    }
}
