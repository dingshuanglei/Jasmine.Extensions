using Jasmine.Extensions.Decimals;
using Microsoft.AspNetCore.Mvc;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Common.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DecimalController : ControllerBase
    {
        // GET: api/<DecimalController>
        [HttpGet]
        public ActionResult Get(decimal d)
        {
            d = d > 0 ? d : 12345.6789M;
            decimal temp = d.ToFixed(2);
            return Ok(temp);

        }

       
    }
}
