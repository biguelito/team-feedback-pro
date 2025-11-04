using Autofac;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Feedback.BuildingBlocks.Infrastructure;

namespace Feedback.Modules.Messages.Infrastructure.Configuration.DataAccess
{
    internal class DataAccessRepositoryModule : Module
    {
        private readonly string _databaseConnectionString;
        
        internal DataAccessRepositoryModule(string databaseConnectionString)
        {
            _databaseConnectionString = databaseConnectionString;
        }

        protected override void Load(ContainerBuilder builder)
        {
            builder
                .Register(p =>
                {
                    var dbContextOptionsBuilder = new DbContextOptionsBuilder<MessagesContext>();
                    dbContextOptionsBuilder.UseNpgsql(_databaseConnectionString);

                    return new MessagesContext(dbContextOptionsBuilder.Options);
                })
                .AsSelf()
                .As<DbContext>()
                .InstancePerLifetimeScope();

            var MessagesContextAssembly = typeof(MessagesContext).Assembly;
            builder.RegisterAssemblyTypes(MessagesContextAssembly)
                .Where(type => type.Name.EndsWith("Repository"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope()
                .FindConstructorsWith(new AllConstructorFinder());
        }
    }
}