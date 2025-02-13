using Application;
using Application.Services;
using Application.Services.UserServices;
using Domain;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using UserManagementAPI.Infrastructure.Common;
using UserManagementAPI.Infrastructure.MiddleWares;
using UserManagementAPI.Infrastructure.SwaggerExtensions;


namespace UserManagementAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Logging.ClearProviders();
            builder.Host.UseSerilog((context, configuration) =>
            {
                configuration.ReadFrom.Configuration(context.Configuration).Enrich.FromLogContext();
            });

            builder.Services.AddControllers(options =>
            {
                options.Filters.Add(typeof(ValidateModelStateAttribute));
            });      
            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<Program>();

            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            builder.Services.AddSwaggerGen(c =>
            {
                c.OperationFilter<AcceptLanguageHeaderParameter>();
            });
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.Configure<ConnectionString>(builder.Configuration.GetSection(nameof(ConnectionString)));
            
            builder.Services.AddSingleton<FileStorageHelper>();
            builder.Services.AddSingleton<IUserService, UserService>();



            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlerMiddleware>();
            app.UseMiddleware<CultureMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
