using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // <-- 1. Adicionar using para o Entity Framework
using PayWise.Server.Models; // <-- 2. Adicionar using para a pasta dos seus Models

namespace PayWise.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        // 3. Remover a lista estática 'Summaries'

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly PayWiseContext _context; // <-- 4. Adicionar o seu DbContext

        // 5. Modificar o construtor para receber o DbContext
        public WeatherForecastController(ILogger<WeatherForecastController> logger, PayWiseContext context)
        {
            _logger = logger;
            _context = context; // Atribuir o context recebido
        }

        [HttpGet(Name = "GetWeatherForecast")]
        // 6. Mudar o método para ser assíncrono e retornar dados da sua tabela
        public async Task<ActionResult<IEnumerable<Bank>>> Get()
        {
            try
            {
                // 7. Consultar a sua tabela na base de dados
                var data = await _context.Banks.ToListAsync();

                if (data == null || !data.Any())
                {
                    // Retorna um resultado "Não Encontrado" se a tabela estiver vazia
                    return NotFound("Nenhum dado encontrado na tabela.");
                }

                // Retorna os dados da tabela com um status 200 OK
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocorreu um erro ao aceder à base de dados.");
                // Retorna um erro de servidor genérico se algo falhar
                return StatusCode(500, "Ocorreu um erro interno no servidor.");
            }
        }
    }
}