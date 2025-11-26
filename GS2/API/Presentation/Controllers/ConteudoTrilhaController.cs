using API.Domain.Entities;
using API.Domain.Interface;
using API.Presentation.Dto.Input;
using Microsoft.AspNetCore.Mvc;

namespace API.Presentation.Controllers
{
    [Route("api/v1/trilhas")]
    [ApiController]
    public class ConteudoTrilhaController : ControllerBase
    {
        private readonly ILogger<ConteudoTrilhaController> _logger;
        private readonly IConteudoTrilhaRepository _conteudoTrilhaRepository;
        public ConteudoTrilhaController(
            ILogger<ConteudoTrilhaController> logger,
            IConteudoTrilhaRepository conteudoTrilhaRepository)
        {
            _logger = logger;
            _conteudoTrilhaRepository = conteudoTrilhaRepository;
        }

        [HttpGet("{IdTrilha}/conteudo")]
        public async Task<IActionResult> PegarTodasOsConteudosDaTrilha(string IdTrilha)
        {
            try
            {
                _logger.LogInformation("Iniciando busca dos conteúdos da trilha");
                var conteudosTrilha = await _conteudoTrilhaRepository.PegarTodasOsConteudosTrilha(IdTrilha);
                return Ok(conteudosTrilha);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar os conteúdos da trilha");
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro interno do servidor");
            }
        }

        [HttpGet("{IdTrilha}/conteudo/{IdConteudo}")]
        public async Task<IActionResult> PegarConteudoDaTrilha(string IdConteudo)
        {
            try
            {
                _logger.LogInformation("Iniciando busca do conteúdo da trilha");
                var conteudoTrilha = await _conteudoTrilhaRepository.PegarConteudoTrilha(IdConteudo);
                if (conteudoTrilha == null)
                {
                    _logger.LogWarning("Conteúdo da trilha {IdConteudo} não encontrado", IdConteudo);
                    return NotFound();
                }
                return Ok(conteudoTrilha);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar o conteúdo da trilha");
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro interno do servidor");
            }
        }

        [HttpPost("{IdTrilha}/conteudo")]
        public async Task<IActionResult> SalvarConteudoDaTrilha([FromBody] ConteudoTrilhaInput conteudoTrilha, string IdTrilha)
        {
            try
            {
                _logger.LogInformation("Iniciando salvamento do conteúdo da trilha");
                var conteudoTrilhaCriado = new ConteudoTrilha
                {
                    IdConteudoTrilha = Guid.NewGuid().ToString(),
                    NomeConteudoTrilha = conteudoTrilha.NomeConteudoTrilha,
                    TipoConteudoTrilha = conteudoTrilha.TipoConteudoTrilha,
                    TextoConteudoTrilha = conteudoTrilha.TextoConteudoTrilha,
                    IdTrilha = IdTrilha
                };
                await _conteudoTrilhaRepository.SalvarConteudoTrilha(conteudoTrilhaCriado);
                return CreatedAtAction(nameof(SalvarConteudoDaTrilha), new { IdConteudo = conteudoTrilhaCriado.IdConteudoTrilha }, conteudoTrilha);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar o conteúdo da trilha");
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro interno do servidor");
            }
        }

        [HttpPut("{IdTrilha}/conteudo/{IdConteudo}")]
        public async Task<IActionResult> AtualizarConteudoDaTrilha(string IdConteudo, [FromBody] ConteudoTrilhaInput conteudoTrilha)
        {
            try
            {
                _logger.LogInformation("Iniciando atualização do conteúdo da trilha");
                var conteudoTrilhaExistente = await _conteudoTrilhaRepository.PegarConteudoTrilha(IdConteudo);
                if (conteudoTrilhaExistente == null)
                {
                    _logger.LogWarning("Conteúdo da trilha {IdConteudo} não encontrado para atualização", IdConteudo);
                    return NotFound();
                }
                conteudoTrilhaExistente.NomeConteudoTrilha = conteudoTrilha.NomeConteudoTrilha;
                conteudoTrilhaExistente.TipoConteudoTrilha = conteudoTrilha.TipoConteudoTrilha;
                conteudoTrilhaExistente.TextoConteudoTrilha = conteudoTrilha.TextoConteudoTrilha;
                await _conteudoTrilhaRepository.updateConteudoTrilha(conteudoTrilhaExistente);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar o conteúdo da trilha");
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro interno do servidor");
            }
        }

        [HttpDelete("{IdTrilha}/conteudo/{IdConteudo}")]
        public async Task<IActionResult> DeletarConteudoDaTrilha(string IdTrilha)
        {
            try
            {
                _logger.LogInformation("Iniciando deleção dos conteúdos da trilha");
                await _conteudoTrilhaRepository.DeleteConteudoTrilha(IdTrilha);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao deletar os conteúdos da trilha");
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro interno do servidor");
            }
        }
    }
}