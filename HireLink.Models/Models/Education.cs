public class Education
{
    [Key]
    public int EducationId { get; set; }

    [ForeignKey("JobSeeker")]
    public int JobSeekerId { get; set; }
    public JobSeeker JobSeeker { get; set; }

    [Required, StringLength(255)]
    public string Degree { get; set; }
    public string Institution { get; set; }

    [Required]
    public int YearCompleted { get; set; }
}
