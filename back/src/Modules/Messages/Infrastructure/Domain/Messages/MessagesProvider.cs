using Dapper;
using Feedback.BuildingBlocks.Application.Data;
using Feedback.BuildingBlocks.Domain;
using Feedback.Modules.Messages.Domain.Messages;

namespace Feedback.Modules.Messages.Infrastructure.Domain.Messages
{
    public class MessagesProvider : IProvider, IMessagesProvider
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;
        
        public MessagesProvider(ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<IEnumerable<Message>> GetAsync()
        {
            using var connection = _sqlConnectionFactory.GetOpenConnection();
            
            string sql = $"""
                                SELECT 
                                    {GetColumn<Message>(nameof(Message.Id))} AS {nameof(Message.Id)},
                                    {GetColumn<Message>(nameof(Message.Content))} AS {nameof(Message.Content)}
                                FROM 
                                    {GetFullTable<Message>()};
                                """;

            IEnumerable<Message> consumer = await connection.QueryAsync<Message>(
                sql
            );

            return consumer;
        }
    }
}