
using System.Text;
using JwtAuthDotNet9.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PayWise.Server.Models;
using PayWise.Server.Services;
using Scalar.AspNetCore;

namespace PayWise.Server
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Configurar o DbContext
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<PayWiseContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["AppSettings:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["AppSettings:Audience"],
                        ValidateLifetime = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:Token"]!)),
                        ValidateIssuerSigningKey = true
                    };
                });

            builder.Services.AddScoped<IAuthService, AuthService>();

            var app = builder.Build();
            // =================== INÍCIO DO CÓDIGO DE TESTE ===================
            await TestarConexaoAsync(app);

            // ==================== FIM DO CÓDIGO DE TESTE =====================

            app.UseDefaultFiles();
            app.MapStaticAssets();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.MapFallbackToFile("/index.html");
            app.Run();
        }


        static async Task TestarConexaoAsync(IHost host)
        {
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    // Substitua 'SeuDbContext' pelo nome do seu DbContext
                    var context = services.GetRequiredService<PayWiseContext>();

                    // Substitua 'SuaTabela' por uma das suas classes de modelo (DbSet)
                    var primeiroRegisto = await context.Banks.FirstOrDefaultAsync();

                    if (primeiroRegisto != null)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("========================================================");
                        Console.WriteLine("SUCESSO! Conexão com a base de dados bem-sucedida.");
                        Console.WriteLine("O primeiro registo da tabela 'SuaTabela' foi lido.");
                        Console.WriteLine("========================================================");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("========================================================");
                        Console.WriteLine("AVISO: Conexão bem-sucedida, mas a tabela 'SuaTabela' está vazia.");
                        Console.WriteLine("========================================================");
                        Console.ResetColor();
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("========================================================");
                    Console.WriteLine("ERRO AO CONECTAR À BASE DE DADOS:");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("========================================================");
                    Console.ResetColor();
                }
            }
        }
    }
}