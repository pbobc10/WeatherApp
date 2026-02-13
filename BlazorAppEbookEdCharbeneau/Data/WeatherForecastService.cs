using Microsoft.AspNetCore.Components.Forms;

namespace BlazorAppEbookEdCharbeneau.Data
{
    public class WeatherForecast 
    {
    
        public DateTime Date { get; set; }
        public int TemperatureC { get; set; }
        public string Summary { get; set; }
        //public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    }
        public class WeatherForecastService
        {
            private static readonly string[] Summaries = new[] {
            "Cloudy","Rainy", "Sunny"
        };

            public Task<WeatherForecast[]> GetForecastAsync(DateTime startDate) 
            {
            
                var rng = new Random();

                var forecasts = Enumerable.Range(1, 5).Select( index => new WeatherForecast 
                    {
                        Date = startDate.AddDays(index),
                        TemperatureC = rng.Next(-10, 35) ,// valeurs aleatoires entre 10 et 35
                        Summary = Summaries[rng.Next(Summaries.Length)]
            
                    }).ToArray();

                return Task.FromResult(forecasts);
            }

    }

 
}
