using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace OMBTAApi.Configuration;

public static class ConfigSettings
{
    public static IConfigSettings Load(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var settings = new IConfigSettings();
        configuration.GetSection("Values").Bind(settings);
        configuration.Bind(settings);

        foreach (var property in typeof(IConfigSettings).GetProperties())
        {
            var environmentKey = JsonNamingPolicy.SnakeCaseUpper.ConvertName(property.Name);
            var value = configuration[environmentKey];
            if (value is not null)
            {
                property.SetValue(settings, value);
            }
        }

        return settings;
    }
}
