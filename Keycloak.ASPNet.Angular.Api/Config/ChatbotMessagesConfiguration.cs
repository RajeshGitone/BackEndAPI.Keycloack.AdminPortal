using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Data.Config
{
    public class ChatbotMessagesConfiguration : IEntityTypeConfiguration<Chatbot_Messages>
    {
        public void Configure(EntityTypeBuilder<Chatbot_Messages> builder)
        {
            // Table name (optional if you want to specify a custom name)
            builder.ToTable("Chatbot_Messages");

            // Primary key
            builder.HasKey(cm => cm.MessageId);

            // Properties
            builder.Property(cm => cm.MessageType)
                   .HasMaxLength(20); // Maximum length for MessageType

            builder.Property(cm => cm.Message)
                   .HasMaxLength(200); // Maximum length for Message

            builder.Property(cm => cm.Ar_Message)
                   .HasMaxLength(200) // Maximum length for Arabic Message
                   .HasColumnName("AR_Message");

            builder.Property(cm => cm.Hi_Message)
                   .HasMaxLength(200) // Maximum length for Hi_Message
                   .HasColumnName("HI_Message");

            // Indexes (Optional)
            builder.HasIndex(cm => cm.MessageType).IsUnique(false); // Non-unique index for MessageType (optional)
        }
    }
}
