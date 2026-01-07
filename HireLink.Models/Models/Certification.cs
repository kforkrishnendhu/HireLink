public class Certification
{
    [Key]
    public int CertificationId { get; set; }

    [ForeignKey("JobSeeker")]
    public int JobSeekerId { get; set; }
    public JobSeeker JobSeeker { get; set; }

    [Required, StringLength(255)]
    public string CertificationName { get; set; }

    [Required]
    public string IssuedBy { get; set; }

    [Required]
    public int YearReceived { get; set; }
}
