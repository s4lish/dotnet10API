using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace dotnet10API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {

            return Ok(new
            {
                name = "Arsham Corp",
                tel = "32257788",
                manaer = "hamed",
                address = "South Khayam, Urmia"
            });
        }
    }
}
