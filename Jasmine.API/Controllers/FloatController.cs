using Jasmine.Extensions.Floats;
using Microsoft.AspNetCore.Mvc;

namespace Jasmine.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class FloatController : ControllerBase
    {
        [HttpGet]
        public ActionResult Get(float d)
        {
            d = d > 0 ? d : 12345.6789F;
            var temp = d.ToFixed(2);
            return Ok(temp);

        }

    }
}
