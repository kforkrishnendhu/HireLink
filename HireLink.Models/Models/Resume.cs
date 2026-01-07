public class Resume
{
    [Key]
    public int ResumeId { get; set; }

    [ForeignKey("JobSeeker")]
    public int JobSeekerId { get; set; }
    public JobSeeker JobSeeker { get; set; }

    [Url]
    public string ResumeFile { get; set; }
    public string? GeneratedResumeJson { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
