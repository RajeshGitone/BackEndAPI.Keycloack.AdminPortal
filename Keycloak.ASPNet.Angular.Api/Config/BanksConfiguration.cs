using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class BanksConfiguration : IEntityTypeConfiguration<Banks>
    {
        public void Configure(EntityTypeBuilder<Banks> builder)
        {
            // Table name (Banks)
            builder.ToTable("Banks");

            // Primary key
            builder.HasKey(b => b.BankID);

            // Properties
            builder.Property(b => b.BankName)
                   .HasMaxLength(200)  // Maximum length for Bank Name
                   .IsRequired(false); // BankName is nullable

            builder.Property(b => b.AR_BankName)
                   .HasMaxLength(200)  // Maximum length for Arabic Bank Name
                   .IsRequired(false); // AR_BankName is nullable

            builder.Property(b => b.IsActive)
                   .IsRequired(false); // IsActive is nullable

            builder.Property(b => b.IBAN_Prefix)
                   .HasMaxLength(100)  // Maximum length for IBAN Prefix
                   .IsRequired(false); // IBAN_Prefix is nullable

            builder.Property(b => b.BankAPIOracleData)
                   .IsRequired(false); // BankAPIOracleData is nullable

            builder.Property(b => b.BankAccountAPIOracleData)
                   .IsRequired(false); // BankAccountAPIOracleData is nullable

            builder.Property(b => b.BankBranchAPIOracleData)
                   .IsRequired(false); // BankBranchAPIOracleData is nullable

            builder.Property(b => b.SwiftCode)
                   .HasMaxLength(20)  // Maximum length for Swift Code
                   .IsRequired(false); // SwiftCode is nullable

            // Default values
            builder.Property(b => b.IsActive)
                   .HasDefaultValue(1); // Default value for IsActive (1 = Active)

            // Optional: If you need to enforce a unique constraint or index on certain columns
            builder.HasIndex(b => b.SwiftCode).IsUnique(); // Example: Making SwiftCode unique
        }
    }
}
