using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DOCKERTESTAPP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DockerTestController : ControllerBase
    {
        [HttpGet]
        [Route("hi")]
        public IActionResult hi()
        {
            return Ok("hello welcome docker deployment");
        }
    }
}
