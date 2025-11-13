using WebApi.Services;

namespace WebApi.Endpoints;

public static class WeatherforecastEndpoint
{
    public static void MapWeatherforecastEndpoint(this IEndpointRouteBuilder builder)
    {
        const string tag = "Weather";
        var group = builder.MapGroup("/weather");

        group.MapGet("/weatherforecast", (WeatherService services) =>
        {
            return services.WeatherforecastHandle();
        })
        .WithTags(tag);
    }
}