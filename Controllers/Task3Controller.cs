using Microsoft.AspNetCore.Mvc;
using System.Numerics;

namespace ITransition_task3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class Task3Controller : ControllerBase
    {


        [HttpGet("niko_liparteliani_dev_gmail_com")]
        public ActionResult<int> GetLowestCommonMultiple([FromQuery] String? x, [FromQuery] String? y)
        {
            if (!BigInteger.TryParse(x, out BigInteger a) ||
                !BigInteger.TryParse(y, out BigInteger b) ||
                a <= 0 || b <= 0)
            {
                return Content("NaN", "text/plain");
            }

            return Content(
                calculateLowestCommonMultiple(a, b).ToString(),
                "text/plain");
        }

        public BigInteger calculateLowestCommonMultiple(BigInteger x, BigInteger y)
        {
            if (x == 0 || y == 0) return 0;

            BigInteger gcd = findGCD(x, y);
            return (x / gcd) * y;
        }

        public BigInteger findGCD(BigInteger x, BigInteger y)
        {
            if (x == 0) return y;
            return findGCD(y % x, x);
        }
    }


}
