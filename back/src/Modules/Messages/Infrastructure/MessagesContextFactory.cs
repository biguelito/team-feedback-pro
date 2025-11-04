using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Feedback.Modules.Messages.Infrastructure
{
    public class MessagesContextFactory : IDesignTimeDbContextFactory<MessagesContext>
    {
        public MessagesContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MessagesContext>();
            optionsBuilder.UseNpgsql("User ID=postgres;Password=Postgres@123;Host=localhost;Port=5432;Database=Feedback_dev;Pooling=true;");

            return new MessagesContext(optionsBuilder.Options);
        }
    }
}