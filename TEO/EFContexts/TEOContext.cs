using TEO.EFModels;

namespace TEO.EFContexts;

public partial class TEOContext : DbContext
{
    public TEOContext()
    {
    }

    public TEOContext(DbContextOptions<TEOContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TEOForm> TEOs { get; set; } = null!;

    public virtual DbSet<TEOFormExtended> TEOExtendeds { get; set; } = null!;
    public virtual DbSet<Approval> Approvals { get; set; } = null!;

	public virtual DbSet<Approver> Approvers { get; set; } = null!;
    public virtual DbSet<ApproverExtended> ApproverExtendeds { get; set; } = null!;

	public virtual DbSet<Attachment> Attachments { get; set; } = null!;

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {

        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()); // Entity configurations are at /EFContexts/Configurations


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
