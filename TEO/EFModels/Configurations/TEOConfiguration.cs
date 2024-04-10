using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TEO.EFModels.Configurations;

public class TEOConfiguration : IEntityTypeConfiguration<TEOForm>
{
    public void Configure(EntityTypeBuilder<TEOForm> builder)
    {
        builder.Property(e => e.Gkey)
            .HasDefaultValueSql("(newid())");

        builder.Property(e => e.CreatedDate)
            .HasDefaultValueSql("getutcdate()");

        builder.HasMany(x => x.Attachments)
            .WithOne()
            .HasForeignKey(x => x.TEOId);

        builder.HasMany(x => x.Approvals)
            .WithOne()
            .HasForeignKey(x => x.TEOId);
    }
}
