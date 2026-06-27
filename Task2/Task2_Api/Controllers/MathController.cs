using Microsoft.AspNetCore.Mvc;

namespace Task2_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MathController : ControllerBase
{
    // POST api/math/sumsquares
    // Accepts x-www-form-urlencoded data: a=<number>&b=<number>
    // Returns the sum of the squares of the two numbers.
    [HttpPost("SumSquares")]
    [Consumes("application/x-www-form-urlencoded")]
    public IActionResult SumSquares([FromForm] double a, [FromForm] double b)
    {
        var result = (a * a) + (b * b);
        return Ok(new { a, b, sumOfSquares = result });
    }
}
