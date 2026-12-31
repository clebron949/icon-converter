using System.Text.Json;
using System.Text.Json.Serialization;

namespace IconConverter.Settings;

internal sealed class SettingsService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        IgnoreReadOnlyProperties = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
    };

    private readonly string _directory;
    private readonly string _path;

    public SettingsService(string directory)
    {
        _directory = directory;
        _path = Path.Combine(directory, "settings.json");
    }

    public ApplicationSettings Load()
    {
        try
        {
            using var stream = File.OpenRead(_path);
            var settings = JsonSerializer.Deserialize<ApplicationSettings>(
                stream,
                SerializerOptions
            ) ?? throw new InvalidDataException("Empty settings document.");
            settings.Validate();
            return settings;
        }
        catch (FileNotFoundException)
        {
            return new ApplicationSettings();
        }
        catch (DirectoryNotFoundException)
        {
            return new ApplicationSettings();
        }
    }

    public void Save(ApplicationSettings settings)
    {
        settings.Validate();
        Directory.CreateDirectory(_directory);
        string temporary = Path.Combine(_directory, Path.GetRandomFileName());
        var json = JsonSerializer.Serialize(settings, SerializerOptions);

        try
        {
            File.WriteAllText(temporary, json);
            File.Move(sourceFileName: temporary, destFileName: _path, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
