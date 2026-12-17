using Microsoft.AspNetCore.Mvc;

namespace ITransition_task3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class Task3Controller : ControllerBase
    {


        [HttpGet("niko_liparteliani_dev_gmail_com")]
        public ActionResult<int> GetLowestCommonMultiple([FromQuery] int x, [FromQuery] int y)
        {

            if (x <= 0 || y <= 0) return Content("NaN", "text/plain");
            return Content(calculateLowestCommonMultiple(x, y).ToString(), "text/plain");


        }

        public int calculateLowestCommonMultiple(int x, int y)
        {
            if (x == 0 || y == 0) return 0;

            x = Math.Abs(x);
            y = Math.Abs(y);
            int gcd = findGCD(x, y);
            return (x / gcd) * y;
        }

        public int findGCD(int x, int y)
        {
            x = Math.Abs(x);
            y = Math.Abs(y);

            if (x == 0) return y;
            return findGCD(y % x, x);
        }
    }


}
