public class Experience
{
    [Key]
    public int ExperienceId { get; set; }

    [Required]
    [ForeignKey("JobSeeker")]
    public int JobSeekerId { get; set; }
    public JobSeeker JobSeeker { get; set; }

    [Required, StringLength(255)]
    public string CompanyName { get; set; }

    [Required, StringLength(255)]
    public string Role { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime EndDate { get; set; } = DateTime.UtcNow;
    public string? Description { get; set; }
}
