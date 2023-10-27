using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TEO.EFModels.Configurations
{
    public class ApproverExtendedConfiguration : IEntityTypeConfiguration<ApproverExtended>
    {
        public void Configure(EntityTypeBuilder<ApproverExtended> builder)
        {
            builder.ToView(nameof(ApproverExtended))
                .HasKey(x => x.Id);
        }
    }
}
