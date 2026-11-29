using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class TextTranslationsConfiguration : IEntityTypeConfiguration<TextTranslations>
    {
        public void Configure(EntityTypeBuilder<TextTranslations> builder)
        {
            //Table name (TextTranslations)
            builder.ToTable("TxtTranslations");

            //Primary Key
            builder.HasKey(t => t.TextId);

            builder.Property(t => t.TextId)
                .IsRequired(); // TextId is the primary key and should be required

            builder.Property(t => t.Title)
                .HasMaxLength(50) // Maximum length for Title
                .IsRequired(false); // Title is nullable

            builder.Property(t => t.EnglishText)
                .HasMaxLength(1000) // Maximum length for EnglishText
                .IsRequired(); // EnglishText is Required

            builder.Property(t => t.ArabicText)
                    .HasMaxLength(1000) // Maximum length for ArabicText
                    .IsRequired(); //ArabicText is Required

            builder.Property(t => t.KeyWord)
                .HasMaxLength(50) // Maximum length for KeyWord
                .IsRequired(); // KeyWord is Required

            builder.Property(t => t.CreatedDateTime)
                     .IsRequired(false); // CreatedDateTime is nullable

            builder.Property(t => t.CreatedBy)
                .HasMaxLength(50) // Maximum length for CreatedBy
                .IsRequired(false); // CreatedBy is nullable

            builder.Property(t => t.LastUpdatedDateTime)
                .IsRequired(false); // LastUpdatedDateTime is nullable

            builder.Property(t => t.LastUpdatedBy)
                    .HasMaxLength(100) // Maximum length for LastUpdatedBy
                    .IsRequired(false); // LastUpdatedBy is nullable

            builder.Property(t => t.TextType)
                    .HasMaxLength(50) // Maximum length for TextType
                    .IsRequired(); // TextType is Required


            builder.Property(t => t.Remarks)
                    .HasMaxLength(100)  // Maximum length for Remarks
                    .IsRequired();  // Remarks is Required
        }
    }
}
