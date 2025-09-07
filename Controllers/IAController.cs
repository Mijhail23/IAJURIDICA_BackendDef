using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace IAJURIDICA_BackendDef.Controllers
{
    [ApiController]
    [Route("api/ia")]
    public class IAController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly string _geminiApiKey;

        public IAController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient();
            _geminiApiKey = configuration["Gemini:ApiKey"] ?? "";
        }

        [HttpPost("consultar")]
        public async Task<IActionResult> Consultar([FromBody] ConsultaRequest request)
        {
            var payload = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = request.Pregunta } } }
                }
            };

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-pro:generateContent?key={_geminiApiKey}";
            var response = await _httpClient.PostAsJsonAsync(url, payload);

            var json = await response.Content.ReadAsStringAsync();
            var resultado = JsonDocument.Parse(json);

            // Extrae la respuesta de Gemini
            var respuesta = resultado.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return Ok(new { respuesta });
        }
    }

    public class ConsultaRequest
    {
        public string Pregunta { get; set; }
    }
}
