using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using NLog;
using System;


[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            // Configure logging here
            try
            {
                // Basic NLog setup
                LogManager.LoadConfiguration("NLog.config");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            // Configure application settings and configuration here
            try
            {
                // Configuration setup code
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring application settings: {ex.Message}");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Dependency injection configuration code
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring dependency injection: {ex.Message}");
            }
        }
    }
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}

public static class AuthenticationConfig
{
    public static void ConfigureAuthentication(IAppBuilder app)
    {
        try
        {
            // Authentication configuration code
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error configuring authentication: {ex.Message}");
        }
    }
}
