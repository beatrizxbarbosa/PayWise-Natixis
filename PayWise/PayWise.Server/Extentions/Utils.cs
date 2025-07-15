// Em /Extensions/DiagnosticExtensions.cs
using Microsoft.EntityFrameworkCore;
using PayWise.Server.Models;

namespace PayWise.Server.Extensions;

public static class Utils
{
    public static async Task TestDatabaseConnectionAsync(this WebApplication app)
    {
        Console.WriteLine("A tentar testar a conexão com a base de dados...");

        // Cria um "escopo" para obter os serviços. É a forma correta de fazer
        // isso após a aplicação ser construída.
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            try
            {
                var context = services.GetRequiredService<PayWiseContext>();

                // Tenta ler o primeiro registo da tabela de Bancos
                var primeiroRegisto = await context.Banks.FirstOrDefaultAsync();

                if (primeiroRegisto != null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("========================================================");
                    Console.WriteLine("SUCESSO! Conexão com a base de dados bem-sucedida.");
                    Console.WriteLine("O primeiro registo da tabela 'Banks' foi lido.");
                    Console.WriteLine("========================================================");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("========================================================");
                    Console.WriteLine("AVISO: Conexão bem-sucedida, mas a tabela 'Banks' está vazia.");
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