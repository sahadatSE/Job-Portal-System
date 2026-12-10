
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Database.Model
{
    public class Subscription : BaseModel
    {
        [Key]
        public string SubscriptionId { get; set; } = Guid.NewGuid().ToString();

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public bool AutoRenew { get; set; }

        public int JobPostUsed { get; set; }

        public int AiMatchUsed { get; set; }

        public int AiEvaluationUsed { get; set; }

        public DateTime? LastUsageReset { get; set; }


        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        [Required]
        public string SubscriptionPlanId { get; set; } = string.Empty;

        [ForeignKey(nameof(SubscriptionPlanId))]
        public SubscriptionPlan? SubscriptionPlan { get; set; }
    }
}
