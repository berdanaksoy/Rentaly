using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentaly.EntityLayer.Entities;

namespace Rentaly.DataAccessLayer.Configurations
{
    public class OurFeatureConfiguration : IEntityTypeConfiguration<OurFeature>
    {
        public void Configure(EntityTypeBuilder<OurFeature> builder)
        {
            builder.Property(x => x.Title).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Description).IsRequired().HasMaxLength(500);
            builder.Property(x => x.IconClass).IsRequired().HasMaxLength(50);
        }
    }
}
