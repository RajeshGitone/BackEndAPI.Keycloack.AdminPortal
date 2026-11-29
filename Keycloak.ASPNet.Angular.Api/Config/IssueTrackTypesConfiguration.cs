using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class IssueTrackTypesConfiguration : IEntityTypeConfiguration<IssueTrackTypes>
    {
        public void Configure(EntityTypeBuilder<IssueTrackTypes> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("IssueTrackTypes");

            // Primary key
            builder.HasKey(i => i.Id);

            // Properties
            builder.Property(i => i.IssueId)
                   .IsRequired(); // IssueId is required

            builder.Property(i => i.Name)
                   .IsRequired()
                   .HasMaxLength(200); // Maximum length for Name

            builder.Property(i => i.Ar_Name)
                   .IsRequired()
                   .HasMaxLength(200); // Maximum length for Arabic Name

            builder.Property(i => i.CreatedDateTime)
                   .HasColumnType("datetime"); // Set the column type for CreatedDateTime


         
            // Optional: Indexes for uniqueness
            builder.HasIndex(i => i.Name).IsUnique(); // Make Name unique (if needed)

            builder.HasIndex(i => i.Ar_Name).IsUnique(); // Optional: Index for Arabic Name
        }
    }
}
