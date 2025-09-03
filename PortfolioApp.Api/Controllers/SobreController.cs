using Microsoft.AspNetCore.Mvc;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // ← Mudança recomendada
    public class SobreController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var sobre = new
            {
                description = "Sou um desenvolvedor apaixonado por tecnologia, com foco em C#, .NET, e Vue.js. Meu objetivo é criar soluções escaláveis e de alto impacto."
            };

            return Ok(sobre);
        }
    }
}