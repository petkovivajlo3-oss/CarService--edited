
using Microsoft.AspNetCore.Mvc;
using CarService.Domain;

namespace CarService.Api;
[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new List<Car>());
    }
}
