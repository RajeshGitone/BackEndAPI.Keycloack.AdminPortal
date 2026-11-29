using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class LegalAgreementsConfiguration : IEntityTypeConfiguration<LookUp_Values>
    {
        public void Configure(EntityTypeBuilder<LookUp_Values> builder)
        {
            builder.ToTable("LookUp_Values");

            builder.HasKey(l => l.ValueId);  // Primary Key on ValueId

            // Properties Configuration
            builder.Property(l => l.Description)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(l => l.ArDescription)
                   .HasMaxLength(200)
                   .IsRequired(false);

            builder.Property(l => l.Category)
                   .HasMaxLength(50)
                   .IsRequired(false);

            builder.Property(l => l.Agreement)
                   .HasMaxLength(200)
                   .IsRequired(false);

            builder.Property(l => l.ArAgreement)
                   .HasMaxLength(200)
                   .IsRequired(false);

            builder.Property(l => l.ReqType)
                   .HasMaxLength(50)
                   .IsRequired(false);

            builder.Property(l => l.UserType)
                   .HasMaxLength(50)
                   .IsRequired(false);

            builder.Property(l => l.IsContract)
                   .HasDefaultValue(0);

            builder.Property(l => l.LegalCnt)
                   .HasDefaultValue(0);

            builder.Property(l => l.CreatedBy)
                   .HasMaxLength(150)
                   .IsRequired(false);

            builder.Property(l => l.CreatedDateTime)
                   .HasColumnType("datetime")
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(l => l.UpdatedBy)
                   .HasMaxLength(50)
                   .IsRequired(false);

            builder.Property(l => l.UpdatedDateTime)
                   .HasColumnType("datetime");

            // Relationship with LookUp_Header (assuming this is a foreign key relationship)
            builder.HasOne(l => l.LookUp_Header)
                   .WithMany()
                   .HasForeignKey(l => l.LookId)
                   .OnDelete(DeleteBehavior.SetNull);

            // Query filter for Legal Agreements (LookId = 6)
            builder.HasQueryFilter(l => l.LookId == 6);
        }
    }
}
