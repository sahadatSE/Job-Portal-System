
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Database.Model
{
    [Table("Payments")]
    public class Payment : BaseModel
    {
        [Key]
        public string PaymentId { get; set; } = Guid.NewGuid().ToString();

        public string TransactionId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public decimal Amount { get; set; }

        public string? PaymentMethod { get; set; }

        public string? PaymentSender { get; set; }

        public string? PaymentReference { get; set; }

        [Required]
        public string PaymentStatus { get; set; } = string.Empty;

        public DateTime? PaidAt { get; set; }

        public string? VerifiedBy { get; set; }

        [ForeignKey(nameof(VerifiedBy))]
        public User? VerifiedByUser { get; set; }

        public DateTime? VerifiedAt { get; set; }


        [Required]
        public string SubscriptionId { get; set; } = string.Empty;

        [ForeignKey(nameof(SubscriptionId))]
        public Subscription? Subscription { get; set; }
    }
}
