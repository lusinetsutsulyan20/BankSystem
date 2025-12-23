using BankingSystem.Application.Interfaces;
using BankingSystem.Application.Services;
using BankingSystem.Domain;
using BankingSystem.Domain.Interfaces;
using BankingSystem.Infrastructure.Repositories;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Npgsql;
using System.Data;
using System.Reflection;
using System.Text;


namespace BankingSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Add services to the container.

            builder.Services.AddScoped<IDbConnection>(sp =>
            {
                var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
                return new NpgsqlConnection(connectionString);
            });


            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<IHistoryService, HistoryService>();

            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
            builder.Services.AddScoped<IHistoryRepository, HistoryRepository>();


            //builder.Services.AddControllers();
            //builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();

            //builder.Services.AddControllers();

            var app = builder.Build();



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