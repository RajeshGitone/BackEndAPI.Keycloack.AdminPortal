using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class DocumentsConfiguration : IEntityTypeConfiguration<Documents>
    {
        public void Configure(EntityTypeBuilder<Documents> builder)
        {
            builder.ToTable("Documents");

            // Primary key configuration
            builder.HasKey(d => d.DocumentId)
                .HasName("PK_Documents");

            // Property configurations for each column
            builder.Property(d => d.DocumentId)
                .HasColumnName("DocumentId")
                .IsRequired();

            builder.Property(d => d.DocID)
                .HasColumnName("DocID")
                .HasColumnType("numeric(18, 0)")
                .IsRequired(false); // Nullable

            builder.Property(d => d.UserID)
                .HasColumnName("UserID")
                .HasColumnType("bigint")
                .IsRequired(false); // Nullable

            builder.Property(d => d.FileType)
                .HasColumnName("FileType")
                .HasMaxLength(50)
                .IsRequired(false); // Nullable

            builder.Property(d => d.Photo)
                .HasColumnName("Photo")
                .HasColumnType("nvarchar(max)")
                .IsRequired(false); // Nullable

            builder.Property(d => d.PhotoFileName)
                .HasColumnName("PhotoFileName")
                .HasMaxLength(150)
                .IsRequired(false); // Nullable

            builder.Property(d => d.PhotoContentType)
                .HasColumnName("PhotoContentType")
                .HasMaxLength(150)
                .IsRequired(false); // Nullable

            builder.Property(d => d.PhotoLength)
                .HasColumnName("PhotoLength")
                .HasColumnType("int")
                .IsRequired(false); // Nullable

            builder.Property(d => d.FileName)
                .HasColumnName("FileName")
                .HasMaxLength(150)
                .IsRequired(false); // Nullable

            builder.Property(d => d.Verify)
                .HasColumnName("Verify")
                .HasMaxLength(50)
                .IsRequired(false); // Nullable

            // Relationship with Users
            builder.HasOne(d => d.User)
                  .WithMany()  // Assuming a User can have many documents
                  .HasForeignKey(d => d.UserID)
                  .HasPrincipalKey(u => u.UserId)
                  .OnDelete(DeleteBehavior.SetNull);  // Optional: set null on delete

            builder.Property(d => d.UserID)
                .HasConversion<int?>(
                    v => (int?)v,
                    v => (int?)v);

            // Indexes (optional, but could be useful for query performance)
            builder.HasIndex(d => d.DocID)
                .HasName("IX_DocID");

            //// Configure the primary key with specific options (clustered primary key)
            //builder.HasKey(d => d.DocumentId)
            //    .IsClustered();
        }
    }

}
