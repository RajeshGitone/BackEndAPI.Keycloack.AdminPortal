using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class BrandListConfiguration : IEntityTypeConfiguration<BrandList>
    {
        public void Configure(EntityTypeBuilder<BrandList> builder)
        {
            builder.ToView("View_CategoryWiseBrandList");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name)
                .HasMaxLength(255)
                .IsRequired(false);

            builder.Property(e => e.Category_Count)
                .IsRequired(false);
        }
    }
}
