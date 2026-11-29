using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class Chatbot_OptionsConfiguration : IEntityTypeConfiguration<Chatbot_Options>
    {
        public void Configure(EntityTypeBuilder<Chatbot_Options> builder)
        {
            builder.ToTable("Chatbot_Options");

            // Primary Key
            builder.HasKey(o => o.OptionId);

            // Configure properties
            builder.Property(o => o.OptionId)
                .HasColumnName("OptionId");

            // RoleId with optional relationship
            builder.HasOne(o => o.chatbot_Roles)
                .WithMany()  // Assuming Chatbot_Roles is another entity, you may want to change this based on actual relationship
                .HasForeignKey(e => e.RoleID)
                .IsRequired(false);

            builder.Property(o => o.RoleID)
                .HasColumnName("RoleId");

            // Configure string length for OptionName fields
            builder.Property(o => o.OptionName)
                .HasColumnName("OptionName")
                .HasMaxLength(100);

            builder.Property(o => o.Ar_OptionName)
                .HasColumnName("Ar_OptionName")
                .HasMaxLength(100);

            builder.Property(o => o.Hi_OptionName)
                .HasColumnName("Hi_OptionName")
                .HasMaxLength(100);
        }
    }
}
