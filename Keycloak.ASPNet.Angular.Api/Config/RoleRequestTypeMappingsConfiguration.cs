using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class RoleRequestTypeMappingsConfiguration : IEntityTypeConfiguration<Role_RequestTypeMappings>
    {
        public void Configure(EntityTypeBuilder<Role_RequestTypeMappings> builder)
        {
            // Set the primary key and map to the column 'Id'
            builder.HasKey(mapping => mapping.Id);
            builder.Property(mapping => mapping.Id)
                   .HasColumnName("Id")
                   .IsRequired();

            // Foreign key configuration for SmartSort_Roles
            builder.HasOne(mapping => mapping.SmartSort_Roles)
                   .WithMany() // Specify if there is a collection in SmartSort_Roles
                   .HasForeignKey(mapping => mapping.SmartSortRoleId)
                   .OnDelete(DeleteBehavior.Cascade); // Adjust delete behavior as needed

            // Foreign key configuration for RequestTypeCity
            builder.HasOne(mapping => mapping.RequestTypeCity)
                   .WithMany() // Specify if there is a collection in RequestTypeCity
                   .HasForeignKey(mapping => mapping.RequestTypeCityId)
                   .OnDelete(DeleteBehavior.Cascade); // Adjust delete behavior as needed

            // Configuring other properties
            builder.Property(mapping => mapping.CreatedDateTime)
                   .IsRequired(false); // Nullable

            builder.Property(mapping => mapping.ModifiedDateTime)
                   .IsRequired(false); // Nullable

            // Optional: Add indexes to improve query performance on frequently used columns

            builder.HasIndex(mapping => mapping.SmartSortRoleId);
            builder.HasIndex(mapping => mapping.RequestTypeCityId);

        }
    }
}
