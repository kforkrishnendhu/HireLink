namespace HireLink.Models.Models
{
    public class SubscriptionPlan
    {
        [Key]
        public int PlanId { get; set; }

        [Required, StringLength(255)]
        public string PlanName { get; set; }

        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public int Duration { get; set; }  // In months

        public string Features { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
