using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TEO.EFModels.Configurations
{
    public class TEOExtendedConfiguration : IEntityTypeConfiguration<TEOFormExtended>
    {
        public void Configure(EntityTypeBuilder<TEOFormExtended> builder)
        {
            builder.ToView(nameof(TEOFormExtended))
                .HasKey(x => x.Id);
        }
    }
}
