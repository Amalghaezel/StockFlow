using Microsoft.AspNetCore.Mvc;

namespace StockFlow.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class InfoController(IConfiguration config,
IWebHostEnvironment env) : ControllerBase
{
[HttpGet] public IActionResult Get() => Ok(new {
Environment = env.EnvironmentName,
Currency = config["StockSettings:Currency"] });
}
