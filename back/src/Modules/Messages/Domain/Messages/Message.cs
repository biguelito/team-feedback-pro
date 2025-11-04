using Feedback.BuildingBlocks.Domain.Column;
using Feedback.BuildingBlocks.Domain.Table;

namespace Feedback.Modules.Messages.Domain.Messages
{
    [Table("public", "mensagens")]
    public class Message
    {
        [Column("id", "uuid")]
        public Guid Id;

        [Column("usuario_id", "uuid")]
        public Guid UserId;

        [Column("conteudo", "varchar(1024)")]
        public string? Content;

        [Column("aceita", "bool")]
        public bool Accepted;

        [Column("motivo_rejeicao", "varchar(512)")]
        public string? DeclineReason;

        public Message(){}

        public Message(Guid id, string content, Guid userId)
        {
            Id = id;
            Content = content;
            UserId = userId;
        }
    }
}