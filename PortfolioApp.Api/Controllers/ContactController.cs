using Microsoft.AspNetCore.Mvc;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("contact")]
    public class ContactController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var contact = new
            {
                email = "seuemail@email.com",
                linkedin = "https://linkedin.com/in/seuusuario",
                github = "https://github.com/seuusuario"
            };

            return Ok(contact);
        }
    }
}
