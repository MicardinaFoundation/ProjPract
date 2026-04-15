
using Microsoft.EntityFrameworkCore;
using ProjPractASP.Data;

namespace ProjPractASP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            //var connectionString = builder.Configuration.GetConnectionString("AppConnectionSettings");
            //builder.Services.AddDbContext<CalculationDbContext>(o => o.UseSqlite(connectionString));
            builder.Services.AddDbContext<CalculationDbContext>(o => o.UseSqlite("Data Source = app.db;"));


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
