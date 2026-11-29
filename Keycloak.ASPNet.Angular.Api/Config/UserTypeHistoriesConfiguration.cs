using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Config
{
    public class UserTypeHistoriesConfiguration : IEntityTypeConfiguration<UserTypeHistories>
    {
        public void Configure(EntityTypeBuilder<UserTypeHistories> builder)
        {
            builder.ToView("View_UserTypeHistories"); // Adjust the table name as per your database

            builder.HasKey(x => x.HistoryId);

            // Other fields
            builder.Property(x => x.UserId)
                .IsRequired(false); // Optional

            builder.Property(x => x.UserTypeId)
                .IsRequired(false); // Optional

            builder.Property(x => x.UpdatedDateTime)
                .IsRequired(false); // Optional

            builder.Property(x => x.CollectorId)
                .IsRequired(false); // Optional

            builder.Property(x => x.Name_Readonly)
                .HasMaxLength(200)
                .IsRequired(false); // Optional

            builder.Property(x => x.CollectorName_Readonly)
                .HasMaxLength(200)
                .IsRequired(false); // Optional

            builder.Property(x => x.ReqSubType_Readonly)
                .HasMaxLength(1000) // Adjust length if needed
                .IsRequired(false); // Optional
        }
    }
    
}
