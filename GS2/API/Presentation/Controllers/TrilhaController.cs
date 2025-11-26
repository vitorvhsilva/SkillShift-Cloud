using API.Domain.Entities;
using API.Domain.Interface;
using API.Infraestructure.Data.Repositories;
using API.Presentation.Dto.Input;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Presentation.Controllers
{
    [Route("api/v1/trilhas")]
    [ApiController]
    public class TrilhaController : ControllerBase
    {
        private readonly ILogger<TrilhaController> _logger;
        private readonly ITrilhaRepository _trilhaRepository;
        public TrilhaController(
            ILogger<TrilhaController> logger,
            ITrilhaRepository trilhaRepository)
        {
            _logger = logger;
            _trilhaRepository = trilhaRepository;
        }

        [HttpGet]
        public async Task<IActionResult> PegarTodasAsTrilhas()
        {
            try
            {
                _logger.LogInformation("Iniciando busca de todas as trilhas");
                var trilhas = await _trilhaRepository.PegarTodasAsTrilhas();
                return Ok(trilhas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todas as trilhas");
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro interno do servidor");
            }
        }

        [HttpGet("{IdTrilha}")]
        public async Task<IActionResult> PegarTrilha(string IdTrilha)
        {
            try
            {
                _logger.LogInformation("Iniciando busca da trilha {IdTrilha}", IdTrilha);
                var trilha = await _trilhaRepository.PegarTrilha(IdTrilha);
                if (trilha == null)
                {
                    _logger.LogWarning("Trilha {IdTrilha} não encontrada", IdTrilha);
                    return NotFound();
                }
                return Ok(trilha);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar a trilha {IdTrilha}", IdTrilha);
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro interno do servidor");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SalvarTrilha([FromBody] TrilhaInput trilha)
        {
            try
            {
                _logger.LogInformation("Iniciando salvamento da trilha {NomeTrilha}", trilha.NomeTrilha);
                var novaTrilha = new Trilha
                {
                    IdTrilha = Guid.NewGuid().ToString(),
                    NomeTrilha = trilha.NomeTrilha,
                    QuantidadeConteudoTrilha = trilha.QuantidadeConteudoTrilha
                };
                await _trilhaRepository.SalvarTrilha(novaTrilha);
                return CreatedAtAction(nameof(PegarTrilha), new { IdTrilha = novaTrilha.IdTrilha }, trilha);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar a trilha {NomeTrilha}", trilha.NomeTrilha);
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro interno do servidor");
            }
        }

        [HttpPut("{IdTrilha}")]
        public async Task<IActionResult> UpdateTrilha(string IdTrilha, [FromBody] TrilhaInput trilha)
        {
            try
            {
                var trilhaDb = await _trilhaRepository.PegarTrilha(IdTrilha);
                trilhaDb.NomeTrilha = trilha.NomeTrilha;
                trilhaDb.QuantidadeConteudoTrilha = trilha.QuantidadeConteudoTrilha;
                _logger.LogInformation("Iniciando atualização da trilha {IdTrilha}", IdTrilha);
                await _trilhaRepository.updateTrilha(trilhaDb);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar a trilha {IdTrilha}", IdTrilha);
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro interno do servidor");
            }
        }

        [HttpDelete("{IdTrilha}")]
        public async Task<IActionResult> DeleteTrilha(string IdTrilha)
        {
            try
            {
                _logger.LogInformation("Iniciando exclusão da trilha {IdTrilha}", IdTrilha);
                await _trilhaRepository.DeleteTrilha(IdTrilha);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir a trilha {IdTrilha}", IdTrilha);
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro interno do servidor");
            }
        }
    }
}
