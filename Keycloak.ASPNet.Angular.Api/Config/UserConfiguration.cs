using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class UserConfiguration : IEntityTypeConfiguration<Users>
    {
       
            public void Configure(EntityTypeBuilder<Users> builder)
        {
            builder.ToTable("Users", "dbo");

            builder.HasKey(u => u.UserId);

            // Configure properties with appropriate types and sizes
            builder.Property(u => u.UserName)
                .HasMaxLength(128)
                .IsRequired();

            builder.Property(u => u.Password)
                .HasMaxLength(128)
                .IsRequired();

            builder.Property(u => u.ConfirmPassword)
                .HasColumnType("nvarchar(max)");

            builder.Property(u => u.UserType)
                .HasMaxLength(50);

            builder.Property(u => u.Email)
                .HasMaxLength(128);

            builder.Property(u => u.Created_DateTime)
                .HasColumnType("datetime");

            builder.Property(u => u.Updated_DatetTime)
                .HasColumnType("datetime");

            builder.Property(u => u.TotalRewards)
                .HasColumnType("decimal(18, 2)");

            builder.Property(u => u.Commission)
                .HasColumnType("money");

            builder.Property(u => u.Total_Amount)
                .HasColumnType("money");

            builder.Property(u => u.Large_Comm)
                .HasColumnType("money");

            builder.Property(u => u.Org_Comm)
                .HasColumnType("money");

            builder.Property(u => u.CDM_Comm)
                .HasColumnType("money");

            builder.Property(u => u.Photo)
                .HasColumnType("varchar(max)");

            builder.Property(u => u.Photo1)
                .HasColumnType("nvarchar(max)");
        }
    }
}
