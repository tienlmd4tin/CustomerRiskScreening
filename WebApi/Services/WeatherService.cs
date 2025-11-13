using Application.Abstractions;
using Application.Weathers.GetWeather;
using MediatR;
using System.Dynamic;

namespace WebApi.Services;

public sealed class WeatherService(ISender sender)
{
    public async Task<ApiResponse<dynamic>> WeatherforecastHandle()
    {
        var weatherRq = new GetWeatherQuery();
        var weatherRs = await sender.Send(weatherRq);

        if (weatherRs != null && weatherRs.IsSuccess)
        {
            return new ApiResponse<dynamic>(0, "Success", weatherRs.Value, "Get weatherforecast successfully");
        }
        else
            return new ApiResponse<dynamic>(1, "Failure", new ExpandoObject(), weatherRs?.Error != null
            ? $"{weatherRs.Error.Code} - {weatherRs.Error.Name}"
                : "Error when getting weatherforecast");
    }
}

