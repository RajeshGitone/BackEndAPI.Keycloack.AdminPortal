using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class ChatbotRolesConfiguration : IEntityTypeConfiguration<ChatbotRoles>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ChatbotRoles> builder)
        {
            builder.ToTable("Chatbot_Roles");

            // Primary key
            builder.HasKey(r => r.RoleID);

            // Defining properties and setting constraints
            builder.Property(r => r.RoleName)
                .HasMaxLength(50)
                .IsRequired(false); // Nullable

            builder.Property(r => r.Ar_RoleName)
                .HasMaxLength(50)
                .IsRequired(false); // Nullable

            builder.Property(r => r.Hi_RoleName)
                .HasMaxLength(50)
                .IsRequired(false); // Nullable

            builder.Property(r => r.En_AgentMobile)
                .HasDefaultValueSql("1") // Default value set to 0
                .IsRequired(false); // Nullable

            builder.Property(r => r.Ar_AgentMobile)
                .HasDefaultValue(4)
                .IsRequired(false); // Nullable

            builder.Property(r => r.Hi_AgentMobile)
                .IsRequired(false); // Nullable

            builder.Property(r => r.AgentInfoAid)
                .IsRequired(false); // Nullable

            builder.Property(r => r.Aid)
                //.HasDefaultValue(0) // Default value set to 0
                .IsRequired();

            // Defining the foreign key relationship
            builder.HasOne(r => r.AgentInfo)
                .WithMany() // Assuming there is no collection in AgentInfo for roles
                .HasForeignKey(r => r.AgentInfoAid)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
