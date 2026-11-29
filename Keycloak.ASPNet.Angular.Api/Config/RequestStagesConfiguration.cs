using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class RequestStagesConfiguration : IEntityTypeConfiguration<RequestStages>
    {
        public void Configure(EntityTypeBuilder<RequestStages> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("RequestStages");

            // Primary key
            builder.HasKey(rs => rs.Id);

            // Properties
            builder.Property(rs => rs.StatusID)
                   .IsRequired(false); // StatusID can be null (nullable)

            builder.Property(rs => rs.RequesTypeKey)
                   .HasMaxLength(100); // Maximum length for Request Type Key (optional)

            builder.Property(rs => rs.PendingStageNo_Requestor)
                   .IsRequired(); // This property is required (cannot be null)

            // Relationships
            builder.HasOne(rs => rs.StatusInfo)
                   .WithMany()  // StatusInfo can have many RequestStages (adjust if needed)
                   .HasForeignKey(rs => rs.StatusID)
                   .HasPrincipalKey(si => si.StatusID)
                   .OnDelete(DeleteBehavior.SetNull); // Delete behavior (optional, here assuming set to null)

            // Ensure the types of StatusID match using conversion
            builder.Property(rs => rs.StatusID)
                   .HasConversion<int?>(
                        v => (int?)v,    // Convert the nullable long to nullable int
                        v => (int?)v);   // Convert back when reading from the database

            // Indexes (optional)
            builder.HasIndex(rs => rs.PendingStageNo_Requestor); // Create index for PendingStageNo_Requestor if needed
        }
    }
}
