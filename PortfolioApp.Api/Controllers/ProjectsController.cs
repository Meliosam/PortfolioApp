using Microsoft.AspNetCore.Mvc;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("projects")]
    public class ProjectsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var projects = new[]
            {
                new { title = "E-commerce API", description = "API desenvolvida em .NET com CQRS e Clean Architecture", link = "https://github.com/seuusuario/ecommerce-api" },
                new { title = "Portfolio Vue", description = "Frontend do portfólio desenvolvido em Vue.js + Tailwind", link = "https://github.com/seuusuario/portfolio-vue" },
                new { title = "Automação de Processos", description = "Sistema para orquestração de processos sequenciais", link = "https://github.com/seuusuario/automation" }
            };

            return Ok(projects);
        }
    }
}
