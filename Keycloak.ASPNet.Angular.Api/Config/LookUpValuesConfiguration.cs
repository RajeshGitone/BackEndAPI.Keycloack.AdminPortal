using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class LookUpValuesConfiguration : IEntityTypeConfiguration<LookUp_Values>
    {
        public void Configure(EntityTypeBuilder<LookUp_Values> builder)
        {
            // Table name (LookUp_Values)
            builder.ToTable("LookUp_Values");

            // Primary key
            builder.HasKey(l => l.ValueId);

            // Properties

            // LookId is nullable
            builder.Property(l => l.LookId)
                .IsRequired(false);

            // Description is nullable and has a max length of 100
            builder.Property(l => l.Description)
                .HasMaxLength(100)  // Maximum length for Description
                .IsRequired(false); // Description is nullable

            // AR_Description is nullable and has a max length of 200
            builder.Property(l => l.ArDescription)
                .HasMaxLength(200)  // Maximum length for AR_Description
                .IsRequired(false); // AR_Description is nullable

            // Category is nullable and has a max length of 50
            builder.Property(l => l.Category)
                .HasMaxLength(50)  // Maximum length for Category
                .IsRequired(false); // Category is nullable

            // Agreement is nullable
            builder.Property(l => l.Agreement)
                .IsRequired(false); // Agreement is nullable

            // AR_Agreement is nullable
            builder.Property(l => l.ArAgreement)
                .IsRequired(false); // AR_Agreement is nullable

            // ReqType is nullable and has a max length of 50
            builder.Property(l => l.ReqType)
                .HasMaxLength(50)  // Maximum length for ReqType
                .IsRequired(false); // ReqType is nullable

            // UserType is nullable and has a max length of 50
            builder.Property(l => l.UserType)
                .HasMaxLength(50)  // Maximum length for UserType
                .IsRequired(false); // UserType is nullable

            // IsContract is nullable
            builder.Property(l => l.IsContract)
                .IsRequired(false); // IsContract is nullable

            // LegalCnt is nullable
            builder.Property(l => l.LegalCnt)
                .IsRequired(false); // LegalCnt is nullable

            // CreatedBy has a max length of 150
            builder.Property(l => l.CreatedBy)
                .HasMaxLength(150)  // Maximum length for CreatedBy
                .IsRequired(false); // CreatedBy is nullable

            // CreatedDateTime is nullable (datetime)
            builder.Property(l => l.CreatedDateTime)
                .HasColumnType("datetime")
                .IsRequired(false); // CreatedDateTime is nullable

            // UpdatedBy has a max length of 50
            builder.Property(l => l.UpdatedBy)
                .HasMaxLength(50)  // Maximum length for UpdatedBy
                .IsRequired(false); // UpdatedBy is nullable

            // UpdatedDateTime is nullable (datetime)
            builder.Property(l => l.UpdatedDateTime)
                .HasColumnType("datetime")
                .IsRequired(false); // UpdatedDateTime is nullable

            // Default values (if needed)
            // You can define default values for certain fields here, e.g.:
            // builder.Property(l => l.IsContract)
            //         .HasDefaultValue(0); // Default value for IsContract

            // Relationships (if applicable)
            // Assuming LookUp_Header is a navigation property and you want to set up a relationship
            builder.HasOne(l => l.LookUp_Header)
                .WithMany() // Adjust this depending on the actual relationship
                .HasForeignKey(l => l.LookId)
                .IsRequired(false); // LookId is nullable
        }
    }
}
