
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PayWise.Server.Models;
using Scalar.AspNetCore;
using PayWise.Server.Repositories;
using PayWise.Server.Controllers;
using PayWise.Server.Services;
using PayWise.Server.Interfaces;

namespace PayWise.Server
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // Add CORS policy
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularApp",
                    policy =>
                    {
                        policy.WithOrigins("https://localhost:61311") // Porta do Angular
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //REGISTRO DE REPOSITORES E SERVIÇOS
            builder.Services.AddScoped<IBankRepository, BankRepository>();
            builder.Services.AddScoped<IUserBankRepository, UserBankRepository>();
            builder.Services.AddScoped<IBankService, BankService>();
            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
            builder.Services.AddScoped<ITransactionService, TransactionService>();
            builder.Services.AddScoped<IWalletRepository, WalletRepository>();
            builder.Services.AddScoped<IWalletService, WalletService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IUserBankRepository, UserBankRepository>();
            builder.Services.AddScoped<IUserBankService, UserBankService>();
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

            //SWAGGER CONFIG!!
            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();
            builder.Services.AddSwaggerGen(options =>
        {
            // 1. Definir o esquema de segurança que a API usa (Bearer Token)
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Por favor, insira 'Bearer ' seguido do seu token no campo abaixo.",
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            // 2. Adicionar o requisito de segurança que aplica o esquema definido acima a todos os endpoints
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
        });

            //END SWAGGER
            var app = builder.Build();

            //Swagger Visual
            // Configure the HTTP request pipeline.
            // 👇 ADICIONE ESTE BLOCO DE CÓDIGO
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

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
            app.UseCors("AllowAngularApp");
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