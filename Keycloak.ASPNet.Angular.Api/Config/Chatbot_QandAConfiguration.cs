using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class Chatbot_QandAConfiguration : IEntityTypeConfiguration<Chatbot_QandA>
    {
        public void Configure(EntityTypeBuilder<Chatbot_QandA> builder)
        {
            // Table name configuration (optional)
            builder.ToTable("Chatbot_QandA");

            // Primary Key configuration
            builder.HasKey(q => q.QuestionId);

            // Configure properties
            builder.Property(q => q.QuestionId)
                .HasColumnName("QuestionId")
                .IsRequired();

            builder.Property(q => q.Question_Desc)
                .HasColumnName("Question_Desc")
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(q => q.Answer_Desc)
                .HasColumnName("Answer_Desc")
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(q => q.Ar_Question_Desc)
                .HasColumnName("Ar_Question_Desc")
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(q => q.Ar_Answer_Desc)
                .HasColumnName("Ar_Answer_Desc")
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(q => q.Hi_Question_Desc)
                .HasColumnName("Hi_Question_Desc")
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(q => q.Hi_Answer_Desc)
                .HasColumnName("Hi_Answer_Desc")
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(q => q.IncludeAgentContact)
                .HasColumnName("IncludeAgentContact")
                .IsRequired(false);

            // Optional: Configure relationship if needed
            builder.HasOne(q => q.Chatbot_Options)
                .WithMany() // assuming no navigation property exists on Chatbot_Options
                .HasForeignKey(q => q.OptionId)
                .IsRequired(false); // assuming OptionId is nullable

            // Optionally configure additional constraints, indexes, or relationships if needed.
        }

    }
}
