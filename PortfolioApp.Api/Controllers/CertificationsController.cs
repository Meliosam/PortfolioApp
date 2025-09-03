using Microsoft.AspNetCore.Mvc;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("certifications")]
    public class CertificationsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var certifications = new[]
            {
                new { name = "Microsoft Certified: Azure Fundamentals", issuer = "Microsoft", year = 2024 },
                new { name = "C# Advanced Programming", issuer = "Udemy", year = 2023 },
                new { name = "Vue.js Frontend Developer", issuer = "Coursera", year = 2022 }
            };

            return Ok(certifications);
        }
    }
}
