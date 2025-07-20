using Microsoft.EntityFrameworkCore;
using PayWise.Server.Extensions; // Usando o novo namespace para os métodos de extensão
using PayWise.Server.Models;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Configuração dos Serviços ---
// Registra todos os repositórios e serviços de uma só vez
// Se houver serviço novo, colcoar dentro dessa funcao
builder.Services.AddAppServices();
builder.Services.AddHttpContextAccessor();
// Configura o DbContext para usar a connection string do appsettings.json.
builder.Services.AddDatabase(builder.Configuration);
// Configura a autenticação JWT.
builder.Services.AddJwtAuthentication(builder.Configuration);
// Configura o Swagger para suportar a autenticação.
builder.Services.AddSwaggerConfiguration();
// Adiciona os serviços essenciais do ASP.NET Core.
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("https://localhost:61311")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// --- 2. Construção da Aplicação ---
var app = builder.Build();
// --- 3. Configuração do Pipeline de Middleware e Tarefas de Inicialização ---
// Configura o pipeline de middleware (Swagger, CORS, Auth, etc.) de forma organizada.
app.ConfigureMiddlewarePipeline();
// (Opcional) Chama o método de teste de conexão que foi movido para um arquivo separado.
await app.TestDatabaseConnectionAsync();
app.Run();
