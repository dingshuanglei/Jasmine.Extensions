using Jasmine.Extensions.Doubles;
using Microsoft.AspNetCore.Mvc;

namespace Jasmine.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DoubleController : ControllerBase
    {
        [HttpGet]
        public ActionResult Get(double d)
        {
            d = d > 0 ? d : 12345.6789D;
            var temp = d.ToFixed(2);
            return Ok(temp);

        }

    }
}
