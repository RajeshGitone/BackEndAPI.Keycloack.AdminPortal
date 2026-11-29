using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class OnBoardingScreenImagesConfiguration : IEntityTypeConfiguration<OnBoardingScreenImages>
    {
        public void Configure(EntityTypeBuilder<OnBoardingScreenImages> builder)
        {
            // Table name (OnBoardingScreenImages)
            builder.ToTable("OnBoardingScreenImages");

            // Primary key
            builder.HasKey(o => o.Id);

            // Properties configuration

            builder.Property(o => o.Id)
                .IsRequired(); // Id is required

            builder.Property(o => o.OrderNo)
                .IsRequired(false); // OrderNo is optional (nullable)

            builder.Property(o => o.IsActive)
                .IsRequired(); // IsActive is required

            builder.Property(o => o.Title)
                .HasMaxLength(200) // Maximum length for Title
                .HasDefaultValue("") // Default value for Title
                .IsRequired(false); // Title is nullable

            builder.Property(o => o.Ar_Title)
                .HasMaxLength(200) // Maximum length for Ar_Title
                .HasDefaultValue("") // Default value for Ar_Title
                .IsRequired(false); // Ar_Title is nullable

            builder.Property(o => o.Description)
                .HasMaxLength(500) // Maximum length for Description
                .HasDefaultValue("") // Default value for Description
                .IsRequired(false); // Description is nullable

            builder.Property(o => o.Ar_Description)
                .HasMaxLength(500) // Maximum length for Ar_Description
                .HasDefaultValue("") // Default value for Ar_Description
                .IsRequired(false); // Ar_Description is nullable

            builder.Property(o => o.Img_Path)
                .HasMaxLength(500) // Maximum length for Img_Path
                .HasDefaultValue("") // Default value for Img_Path
                .IsRequired(false); // Img_Path is nullable

            builder.Property(o => o.Img_File)
                .HasMaxLength(500) // Maximum length for Img_File
                .HasDefaultValue("") // Default value for Img_File
                .IsRequired(false); // Img_File is nullable

            builder.Property(o => o.DocFileName)
                .HasMaxLength(250) // Maximum length for DocFileName
                .HasDefaultValue("") // Default value for DocFileName
                .IsRequired(false); // DocFileName is nullable

            builder.Property(o => o.DocContentType)
                .HasMaxLength(150) // Maximum length for DocContentType
                .HasDefaultValue("") // Default value for DocContentType
                .IsRequired(false); // DocContentType is nullable

            builder.Property(o => o.DocLength)
                .IsRequired(false); // DocLength is nullable

            builder.Property(o => o.Doc)
                .IsRequired(false); // Doc is nullable

            builder.Property(o => o.CreatedDateTime)
                .HasColumnType("datetime") // Specify column type as datetime
                .IsRequired(false); // CreatedDateTime is nullable

            builder.Property(o => o.CreatedBy)
                .HasMaxLength(150) // Maximum length for CreatedBy
                .IsRequired(false); // CreatedBy is nullable

            builder.Property(o => o.UpdatedDateTime)
                .HasColumnType("datetime") // Specify column type as datetime
                .IsRequired(false); // UpdatedDateTime is nullable

            builder.Property(o => o.UpdatedBy)
                .HasMaxLength(150) // Maximum length for UpdatedBy
                .IsRequired(false); // UpdatedBy is nullable
        }
    }
}
