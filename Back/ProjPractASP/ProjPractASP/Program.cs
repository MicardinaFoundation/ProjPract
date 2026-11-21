
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProjPractASP.Data;
using ProjPractASP.Model.Auth;
using ProjPractASP.Services.Forecast;

namespace ProjPractASP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddAuthorization();
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        // указывает, будет ли валидироваться издатель при валидации токена
                        ValidateIssuer = true,
                        // строка, представляющая издателя
                        ValidIssuer = AuthOptions.ISSUER,
                        // будет ли валидироваться потребитель токена
                        ValidateAudience = true,
                        // установка потребителя токена
                        ValidAudience = AuthOptions.AUDIENCE,
                        // будет ли валидироваться время существования
                        ValidateLifetime = true,
                        // установка ключа безопасности
                        IssuerSigningKey = AuthOptions.GetSymmetricSecurityKey(),
                        // валидация ключа безопасности
                        ValidateIssuerSigningKey = true,
                    };
                });

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // AutoMapper Configuration
            //var mapper = new MapperConfiguration(mc => mc.AddProfile<MapperProfile>())
            //    .CreateMapper();
            //builder.Services.AddSingleton(mapper);

            // Правильный вариант для современных версий AutoMapper
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MapperProfile>();
            });

            var mapper = config.CreateMapper();
            builder.Services.AddSingleton(mapper);
            //builder.Services.AddScoped<RecuperatorService>();


            builder.Services.AddSwaggerGen(c =>
            {
                //c.UseAllOfToExtendReferenceSchemas();
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "My API",
                    Version = "v1"
                });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please insert JWT with Bearer into field",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                   {
                     new OpenApiSecurityScheme
                     {
                       Reference = new OpenApiReference
                       {
                         Type = ReferenceType.SecurityScheme,
                         Id = "Bearer"
                       }
                      },
                      new string[] { }
                    }
                  });
            });

            var connectionString = builder.Configuration.GetConnectionString("AppConnectionSettings");
            builder.Services.AddDbContext<CalculationDbContext>(o => o.UseSqlite(connectionString));

            builder.Services.AddScoped<IPaymentForecastService, PaymentForecastService>();
            builder.Services.AddScoped<IExportService, ForecastExportService>();
            ////var connectionString = builder.Configuration.GetConnectionString("AppConnectionSettings");
            ////builder.Services.AddDbContext<CalculationDbContext>(o => o.UseSqlite(connectionString));
            //builder.Services.AddDbContext<CalculationDbContext>(o => o.UseSqlite("Data Source = app.db;"));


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
