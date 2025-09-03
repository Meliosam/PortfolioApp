using Microsoft.AspNetCore.Mvc;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("skills")]
    public class SkillsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var skills = new[]
            {
                new { name = "C#", level = "Avançado" },
                new { name = ".NET", level = "Avançado" },
                new { name = "Vue.js", level = "Intermediário" },
                new { name = "SQL", level = "Avançado" },
                new { name = "MongoDB", level = "Intermediário" }
            };

            return Ok(skills);
        }
    }
}
