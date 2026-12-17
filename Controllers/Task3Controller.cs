using Microsoft.AspNetCore.Mvc;

namespace ITransition_task3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class Task3Controller : ControllerBase
    {


        [HttpGet("niko_liparteliani_dev_gmail_com")]
        public ActionResult<int> GetLowestCommonMultiple([FromQuery] String? x, [FromQuery] String? y)
        {
            if (!ulong.TryParse(x, out ulong a) ||
                !ulong.TryParse(y, out ulong b) ||
                a <= 0 || b <= 0)
            {
                return Content("NaN", "text/plain");
            }

            return Content(
                calculateLowestCommonMultiple(a, b).ToString(),
                "text/plain");
        }

        public ulong calculateLowestCommonMultiple(ulong x, ulong y)
        {
            if (x == 0 || y == 0) return 0;

            ulong gcd = findGCD(x, y);
            return (x / gcd) * y;
        }

        public ulong findGCD(ulong x, ulong y)
        {
            if (x == 0) return y;
            return findGCD(y % x, x);
        }
    }


}
