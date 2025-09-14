using ClimaAgora.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ClimaAgora.Api.Controllers
{
    [Route("api/weather")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly string _apiKey;

        private readonly HttpClient _client = new HttpClient();
        public WeatherController()
        {
            _apiKey = Environment.GetEnvironmentVariable("OPENWEATHER_API_KEY") ?? throw new ArgumentNullException("OPENWEATHER_API_KEY environment variable is not set.");
        }

        [HttpGet("coordinates")]
        public async Task<GetLatLonResult> GetLatLon(GetLatLonRequest request)
        {
            var result = new GetLatLonResult();

            string url = $"http://api.openweathermap.org/geo/1.0/direct?q={request.City},BR&limit=5&appid={_apiKey}";

            var location = await _client.GetFromJsonAsync<List<CityFound>>(url);

            result.Cities = location;

            return result;
        }

        [HttpGet("currentWeather")]

        public async Task<CurrentWeatherResult> GetCurrentWeather(CurrentWeatherRequest request)
        {
            var result = new CurrentWeatherResult();

            string url = $"https://api.openweathermap.org/data/2.5/weather?lat={request.Lat}&lon={request.Lon}&exclude=hourly&units={request.Unit}&lang=pt_br&appid={_apiKey}";

            var weather = await _client.GetFromJsonAsync<CurrentWeatherResult>(url);

            result = weather ?? new CurrentWeatherResult();

            return result;
        }
    }
}
