using Feedback.Modules.Messages.Domain.Messages;
using Feedback.Modules.Messages.Infrastructure.Domain.Messages;
using Microsoft.EntityFrameworkCore;

namespace Feedback.Modules.Messages.Infrastructure
{
    public class MessagesContext : DbContext
    {
        public DbSet<Message> Messages { get; set; }

        public MessagesContext(DbContextOptions<MessagesContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new MessagesEntityTypeConfiguration());
            
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
    }
}