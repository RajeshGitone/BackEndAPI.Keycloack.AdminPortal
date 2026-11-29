using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class RatingConfiguration : IEntityTypeConfiguration<Rating>
    {
        public void Configure(EntityTypeBuilder<Rating> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToView("View_Rating");
            // Primary key
            builder.HasKey(r => r.RatingId);
            // Properties
            builder.Property(r => r.ReqId)
                   .IsRequired(false);
            builder.Property(r => r.CollectorId)
                   .IsRequired(false);
            builder.Property(r => r.RatingValue)
                   .IsRequired(false);
            builder.Property(r => r.CreatedDate)
                   .IsRequired(false);
            builder.Property(r => r.CreatedBy)
                   .IsRequired(false);
            builder.Property(r => r.UpdateDate)
                   .IsRequired(false);
            builder.Property(r => r.UpdatedBy)
                   .IsRequired(false);
            builder.Property(r => r.RequestorName_Readonly)
                   .HasMaxLength(50)
                    .IsRequired(false);

            builder.Property(r => r.Reqseq_Readonly)
                   .HasMaxLength(50)
                     .IsRequired(false);
            builder.Property(r => r.CollectorName_Readonly)
                   .HasMaxLength(50)
                   .IsRequired(false);
            builder.Property(r => r.UserID_Readonly)
                   .IsRequired(false);
            builder.Property(r => r.CityID_Readonly)
                   .IsRequired(false);
        }
    }
}
