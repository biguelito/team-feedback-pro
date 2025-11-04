using Autofac;
using Autofac.Extensions.DependencyInjection;
using Feedback.API.Configuration.Extensions;
using Feedback.Modules.Messages.Infrastructure;
using Feedback.Modules.Messages.Infrastructure.Configuration.Messages;

namespace Feedback.API
{
    public class Startup
    {
        private const string FeedbackConnectionString = "FeedbackConnectionString";
        private readonly IConfiguration _configuration;
        
        public Startup(IWebHostEnvironment env)
        {
            _configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json")
                .AddUserSecrets<Startup>()
                .Build();
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddSwaggerDocumentation();
        }

        public void ConfigureContainer(ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterModule(new MessagesAutofacModule());
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IServiceProvider serviceProvider)
        {
            var container = app.ApplicationServices.GetAutofacRoot();
            
            app.UseCors(builder =>
                builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
        
            InitializeModules(container);
         
            app.UseSwaggerDocumentation();

            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

        }

        private void InitializeModules(ILifetimeScope container)
        {
            MessagesStartup.Initialize(
                _configuration.GetConnectionString(FeedbackConnectionString)
            );
        }
    }
}