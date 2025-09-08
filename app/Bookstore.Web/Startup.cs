using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using NLog;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            // Add configuration setup code here
        }
    }

    public class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            // Add authentication configuration code here
        }
    }

    public class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            // Add dependency injection setup code here
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }

        private void ConfigureLogging()
        {
            // Configure logging
            var config = new NLog.Config.LoggingConfiguration();

            // Add targets and rules as needed
            var logconsole = new NLog.Targets.ConsoleTarget("logconsole");
            config.AddRule(LogLevel.Info, LogLevel.Fatal, logconsole);

            LogManager.Configuration = config;
        }
    }
}
