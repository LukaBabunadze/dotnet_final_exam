using Microsoft.AspNetCore.Mvc;

namespace Task3_Power.Controllers;

public class HomeController : Controller
{
    // Loads the Index view containing the inputs and the button.
    public IActionResult Index()
    {
        return View();
    }

    // Called via an AJAX GET request.
    // Raises the double "number" to the int "power" and returns the
    // result together with the input parameters as JSON.
    [HttpGet]
    public IActionResult RaisingToPower(double number, int power)
    {
        var result = Math.Pow(number, power);

        return Json(new
        {
            number,
            power,
            result
        });
    }
}
