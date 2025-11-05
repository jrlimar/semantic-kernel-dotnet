using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel.ChatCompletion;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api")]
    public class ChatController : ControllerBase
    {
        private readonly IChatCompletionService _chatService;
        private readonly ILogger<ChatController> _logger;

        public ChatController(ILogger<ChatController> logger, IChatCompletionService chatService)
        {
            _logger = logger;
            _chatService = chatService;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> GetResponse([FromBody] ChatRequest model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Requisição inválida recebida");
                    return BadRequest(new { error = "Prompt é obrigatório" });
                }

                if (string.IsNullOrWhiteSpace(model.Prompt))
                {
                    _logger.LogWarning("Prompt vazio recebido");
                    return BadRequest(new { error = "Prompt não pode ser vazio" });
                }

                _logger.LogInformation("Processando chat com prompt: {Prompt}", model.Prompt);

                var response = await _chatService.GetChatMessageContentAsync(model.Prompt);

                _logger.LogInformation("Resposta gerada com sucesso");

                return Ok(new
                {
                    success = true,
                    response = response.Content,
                    metadata = new
                    {
                        model = response.ModelId,
                        timestamp = DateTime.UtcNow
                    }
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Erro ao conectar com Docker Model Runner");
                return StatusCode(503, new
                {
                    success = false,
                    error = "Não foi possível conectar ao Docker Model Runner. Verifique se está rodando na porta 12434.",
                    details = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar chat");
                return StatusCode(500, new
                {
                    success = false,
                    error = "Erro interno ao processar a requisição",
                    details = ex.Message
                });
            }
        }
    }

    public class ChatRequest
    {
        [Required(ErrorMessage = "Prompt é obrigatório")]
        public string Prompt { get; set; } = string.Empty;
    }
}
