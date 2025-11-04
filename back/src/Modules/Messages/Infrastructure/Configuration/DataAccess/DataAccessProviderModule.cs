using Autofac;
using Feedback.BuildingBlocks.Application.Data;
using Feedback.BuildingBlocks.Infrastructure;
using Feedback.Modules.Messages.Infrastructure.Configuration;

namespace Feedback.Modules.Messages.Infrastructure.Configuration.DataAccess
{
    internal class DataAccessProviderModule : Module
    {
        private readonly string _databaseConnectionString;
        
        internal DataAccessProviderModule(string databaseConnectionString)
        {
            _databaseConnectionString = databaseConnectionString;
        }

        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<SqlConnectionFactory>()
                .As<ISqlConnectionFactory>()
                .WithParameter("connectionString", _databaseConnectionString)
                .InstancePerLifetimeScope();
                
            builder.RegisterAssemblyTypes(ThisAssembly)
                .Where(type => type.Name.EndsWith("Provider"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope()
                .FindConstructorsWith(new AllConstructorFinder());
        }
    }
}