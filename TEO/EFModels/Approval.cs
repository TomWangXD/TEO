namespace TEO.EFModels;

[Table("TEO_Approvals")]
public partial class Approval
{
    [Key]
    public int Id { get; set; }

    public int TEOId { get; set; }

    [Required]
    [NotDefault]
    public int Approver { get; set; }

    [Required]
    [StringLength(100)]
    public string Step { get; set; } = null!;

    [StringLength(100)]
    public string? Reaction { get; set; }

    public DateTime? ReactionDate { get; set; }

    public int? ActionItemId { get; set; }

    public Approval()
    {

    }

    public Approval(int teoId, string step, int? approver)
    {
        TEOId = teoId;
        Approver = approver ?? 0;
        Step = step;
    }
}
