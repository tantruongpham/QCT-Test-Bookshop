
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;
using WebOptimizer;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection string from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    // Configure JSON serialization options if needed
                });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options =>
                {
                    // This is equivalent to RegisterGlobalFilters from FilterConfig
                    // Add any global filters here if needed
                });

            // Add bundling services (equivalent to BundleConfig.RegisterBundles)
            builder.Services.AddWebOptimizer(pipeline =>
            {
                // Configure your bundles here
                // Example: pipeline.AddJavaScriptBundle("/js/bundle.js", "js/**/*.js");
            });

            // Add exception handling services
            builder.Services.AddExceptionHandler(options => { });

            // EntityFramework 6 doesn't need explicit registration in .NET 8
            // The EF6 DbContext instances can be created directly when needed

            // Add configuration settings from Web.config appSettings
            builder.Services.Configure<AppSettings>(builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            // Global error logging (equivalent to Application_Error)
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogError(exception, "Unhandled exception");

                    // You can add custom error handling logic here
                    await Task.CompletedTask;
                });
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Use WebOptimizer middleware for bundling (equivalent to BundleConfig)
            app.UseWebOptimizer();

            app.UseRouting();

            app.UseAuthorization();

            // Configure routes (equivalent to RouteConfig.RegisterRoutes)
            app.UseEndpoints(endpoints =>
            {
                // Register areas
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Default route
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    public class AppSettings
    {
        public string Environment { get; set; }
        public ServicesSettings Services { get; set; }
        public AuthenticationSettings Authentication { get; set; }
        public FilesSettings Files { get; set; }
        public bool ClientValidationEnabled { get; set; }
    }

    public class ServicesSettings
    {
        public string Authentication { get; set; }
        public string Database { get; set; }
        public string FileService { get; set; }
        public string ImageValidationService { get; set; }
        public string LoggingService { get; set; }
    }

    public class AuthenticationSettings
    {
        public CognitoSettings Cognito { get; set; }
    }

    public class CognitoSettings
    {
        public string LocalClientId { get; set; }
        public string AppRunnerClientId { get; set; }
        public string MetadataAddress { get; set; }
        public string CognitoDomain { get; set; }
    }

    public class FilesSettings
    {
        public string BucketName { get; set; }
        public string CloudFrontDomain { get; set; }
    }
}
