using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class AgentInfoConfiguration : IEntityTypeConfiguration<AgentInfo>
    {
        public void Configure(EntityTypeBuilder<AgentInfo> builder)
        {
            // Configure the table name (optional, if you want to change the default name)
            builder.ToTable("AgentInfo");

            // Configure the Aid column (primary key)
            builder.HasKey(a => a.Aid);
            builder.Property(a => a.Aid)
                   .HasColumnName("AID");

            // Configure the AgentId column
            builder.Property(a => a.AgentId)
                   .HasColumnName("AgentID")
                   .IsRequired(false);

            // Configure the UserType column
            builder.Property(a => a.UserType)
                   .HasMaxLength(50)
                   .IsRequired(false);

            // Configure the AgentMobile column
            builder.Property(a => a.AgentMobile)
                   .HasMaxLength(50)
                   .IsRequired(false);

            // Configure the Mobile column
            builder.Property(a => a.Mobile)
                   .HasMaxLength(50)
                   .IsRequired(false);

            // Configure the UserId column
            builder.Property(a => a.UserId)
                   .HasColumnName("UserID");

            // Configure the CcNumber column
            builder.Property(a => a.CcNumber)
                   .HasColumnName("CC_Number")
                   .HasMaxLength(50)
                   .IsRequired(false);

            // Configure the CallCenter column
            builder.Property(a => a.CallCenter)
                   .HasMaxLength(50)
                   .IsRequired(false);

            // Configure the MobileTemp column
            builder.Property(a => a.MobileTemp)
                   .HasMaxLength(50)
                   .IsRequired(false);

            // Configure the IsActive column
            builder.Property(a => a.IsActive)
                   .IsRequired(false);

            // Configure the CallId column
            builder.Property(a => a.CallId)
                   .HasColumnName("CallID")
                   .HasMaxLength(50)
                   .IsRequired(false);
        }
    }
}
