
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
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

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add configuration sources
                builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Configure connection strings
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection")
                    ?? "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews();

                // Configure client-side validation
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {
                        // Add global filters if needed
                    })
                    .AddNewtonsoftJson(options => {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Configure service settings from appsettings.json (migrated from Web.config appSettings)
                builder.Services.Configure<ServiceSettings>(builder.Configuration.GetSection("ServiceSettings"));

                // Add logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();

                // Configure EntityFramework if needed
                // Note: Using EntityFramework 6, not EF Core as per requirements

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

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                // Register bundles if needed

                app.UseRouting();

                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Map area routes if needed
                app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Enable client validation
                app.Use(async (context, next) => {
                    context.Items["ClientValidationEnabled"] = true;
                    await next();
                });

                // Global error handling
                app.Use(async (context, next) => {
                    try
                    {
                        await next(context);
                    }
                    catch (Exception ex)
                    {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(ex, "An unhandled exception occurred");
                        throw;
                    }
                });

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }

        public class ServiceSettings
        {
            public string Environment { get; set; } = "Development";
            public ServiceOptions Services { get; set; } = new ServiceOptions();
            public AuthenticationOptions Authentication { get; set; } = new AuthenticationOptions();
            public FileOptions Files { get; set; } = new FileOptions();
        }

        public class ServiceOptions
        {
            public string Authentication { get; set; } = "local";
            public string Database { get; set; } = "local";
            public string FileService { get; set; } = "local";
            public string ImageValidationService { get; set; } = "local";
            public string LoggingService { get; set; } = "local";
        }

        public class AuthenticationOptions
        {
            public CognitoOptions Cognito { get; set; } = new CognitoOptions();
        }

        public class CognitoOptions
        {
            public string LocalClientId { get; set; }
            public string AppRunnerClientId { get; set; }
            public string MetadataAddress { get; set; }
            public string CognitoDomain { get; set; }
        }

        public class FileOptions
        {
            public string BucketName { get; set; }
            public string CloudFrontDomain { get; set; }
        }
    }