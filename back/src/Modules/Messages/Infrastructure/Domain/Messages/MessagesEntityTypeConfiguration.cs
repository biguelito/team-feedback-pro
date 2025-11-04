
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Feedback.Modules.Messages.Domain;
using Feedback.Modules.Messages.Domain.Messages;
using Feedback.BuildingBlocks.Domain.Table;
using Feedback.BuildingBlocks.Domain.Column;

namespace Feedback.Modules.Messages.Infrastructure.Domain.Messages
{
    public class MessagesEntityTypeConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            Type type = typeof(Message);

            builder.ToTable(GetTableAttribute.GetTable(type), GetTableAttribute.GetSchema(type));

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnType(GetColumnAttribute.GetColumnType(type, nameof(Message.Id)))
                .HasColumnName(GetColumnAttribute.GetName(type, nameof(Message.Id)));

            builder.Property(e => e.UserId)
                .HasColumnType(GetColumnAttribute.GetColumnType(type, nameof(Message.UserId)))
                .HasColumnName(GetColumnAttribute.GetName(type, nameof(Message.UserId)));
            
            builder.Property(e => e.Content)
                .HasColumnType(GetColumnAttribute.GetColumnType(type, nameof(Message.Content)))
                .HasColumnName(GetColumnAttribute.GetName(type, nameof(Message.Content)));
            
            builder.Property(e => e.Accepted)
                .HasColumnType(GetColumnAttribute.GetColumnType(type, nameof(Message.Accepted)))
                .HasColumnName(GetColumnAttribute.GetName(type, nameof(Message.Accepted)));
            
            builder.Property(e => e.DeclineReason)
                .HasColumnType(GetColumnAttribute.GetColumnType(type, nameof(Message.DeclineReason)))
                .HasColumnName(GetColumnAttribute.GetName(type, nameof(Message.DeclineReason)));
        }
    }
}