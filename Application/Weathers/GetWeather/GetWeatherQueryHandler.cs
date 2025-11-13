using Application.Abstractions.Messaging;
using Domain.Abstractions;

namespace Application.Weathers.GetWeather;

internal sealed class GetWeatherQueryHandler : IQueryHandler<GetWeatherQuery, List<WeatherForecast>>
{
    public async Task<Result<List<WeatherForecast>>> Handle(GetWeatherQuery request, CancellationToken cancellationToken)
    {
        var summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        var forecasts = Enumerable.Range(1, 5)
            .Select(index =>
                new WeatherForecast(
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToList();

        // Bọc kết quả vào Result
        var result = Result.Success(forecasts);

        // Giả lập hành vi bất đồng bộ
        return await Task.FromResult(result);
    }
}
