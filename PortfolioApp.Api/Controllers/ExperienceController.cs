using Microsoft.AspNetCore.Mvc;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("experience")]
    public class ExperienceController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var experience = new[]
            {
                new { role = "Desenvolvedor Backend", company = "Tech Solutions", period = "2023 - Atual", description = "Atuando em APIs REST com .NET e integração com serviços em nuvem." },
                new { role = "Estagiário Fullstack", company = "Dev Company", period = "2022 - 2023", description = "Desenvolvimento de aplicações web em C# e Vue.js." }
            };

            return Ok(experience);
        }
    }
}
