using Application.Abstractions.Messaging;

namespace Application.Weathers.GetWeather;

public sealed record GetWeatherQuery : IQuery<List<WeatherForecast>>;
