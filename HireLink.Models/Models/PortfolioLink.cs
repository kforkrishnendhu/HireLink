public class PortfolioLink
{
    [Key]
    public int PortfolioId { get; set; }

    [ForeignKey("JobSeeker")]
    public int JobSeekerId { get; set; }
    public JobSeeker JobSeeker { get; set; }

    [Url]
    public string LinkUrl { get; set; }
}
