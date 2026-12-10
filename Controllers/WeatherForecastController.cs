using Microsoft.AspNetCore.Mvc;

namespace mod09API.Controllers;

[ApiController]
[Route("wf")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }


    // [HttpGet("{id}")]
    // public WeatherForecast Get(int id)
    // {
    //     return new WeatherForecast
    //     {
    //         Date = DateOnly.FromDateTime(DateTime.Now.AddDays(id)),
    //         TemperatureC = Random.Shared.Next(-20, 55),
    //         Summary = Summaries[Random.Shared.Next(Summaries.Length)]
    //     };
    // }

    [HttpGet("{id}")]
    public ActionResult<string> Get(int id)
    {
        if (id >= Summaries.Length)
            return NotFound();
        return Summaries[id];
    }

    [HttpGet("{year}/{month}/{day}")]
    public ActionResult<string> Get(int year, int month, int day)
    {
        DateOnly d;
        try
        {
            d = new(year, month, day);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return BadRequest();
        }
        return d.ToString();
    }

    [HttpPost()]
    public ActionResult<string> POST(WeatherForecast wf)
    {
        var result = $"POST> Date: {wf.Date}, C:{wf.TemperatureC}, F:{wf.TemperatureF}, Summary: {wf.Summary}";
        Console.WriteLine(result);
        return result;
    }



}
