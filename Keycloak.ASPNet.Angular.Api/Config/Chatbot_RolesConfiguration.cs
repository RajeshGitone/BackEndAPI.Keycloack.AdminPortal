using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class Chatbot_RolesConfiguration : IEntityTypeConfiguration<Chatbot_Roles>
    {
        public void Configure(EntityTypeBuilder<Chatbot_Roles> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToView("View_Chatbot_Roles");

            // Primary key
            builder.HasKey(cr => cr.RoleID);

            // Properties configuration
            builder.Property(cr => cr.RoleName)
                   .HasMaxLength(100); // Maximum length for RoleName (you can adjust the size if needed)

            builder.Property(cr => cr.Ar_RoleName)
                   .HasMaxLength(100) // Maximum length for Arabic RoleName
                   .HasColumnName("AR_RoleName");

            builder.Property(cr => cr.Hi_RoleName)
                   .HasMaxLength(100) // Maximum length for Hindi RoleName
                   .HasColumnName("HI_RoleName");

            builder.Property(cr => cr.En_AgentMobile)
                   .IsRequired(); // Nullable property for English AgentMobile

            builder.Property(cr => cr.Ar_AgentMobile)
                   .IsRequired(); // Nullable property for Arabic AgentMobile

            builder.Property(cr => cr.Hi_AgentMobile)
                   .IsRequired(false); // Nullable property for Hindi AgentMobile

            builder.Property(cr => cr.AgentInfoAid)
                  .IsRequired(false); // Nullable 
            builder.Property(cr => cr.Aid)
                  .IsRequired(false); // Nullable 
            

        builder.Property(r => r.CC_NumberEn_Readonly)
              .HasMaxLength(20)  // Set max length for En_CC_Number
              .IsRequired(false); // Optional En_CC_Number

            builder.Property(r => r.CC_NumberAr_Readonly)
                   .HasMaxLength(20)  // Set max length for Ar_CC_Number
                   .IsRequired(false); // Optional Ar_CC_Number

            // Indexes (optional)
            builder.HasIndex(cr => cr.RoleName).IsUnique(false); // Non-unique index for RoleName (optional)      
        }
    }
}
