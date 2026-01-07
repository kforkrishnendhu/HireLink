public class Skill
{
    [Key]
    public int SkillId { get; set; }

    [ForeignKey("JobSeeker")]
    public int JobSeekerId { get; set; }
    public JobSeeker JobSeeker { get; set; }

    [Required, StringLength(255)]
    public string SkillName { get; set; }

    public string? ProficiencyLevel { get; set; }
}
