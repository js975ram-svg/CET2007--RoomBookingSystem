using System.Text.Json;
using RoomBookingSystem.Exceptions;

namespace RoomBookingSystem.Services;

/// <summary>
/// All JSON reading and writing happens here. Every framework failure is
/// translated into a <see cref="DataFileException"/> that names the file and
/// says what went wrong, so the console layer has one error type to present and
/// the caller is not left handling four unrelated exception types.
/// </summary>
public sealed class JsonDataStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Reads a list of records from a JSON file.
    /// </summary>
    /// <exception cref="DataFileException">
    /// The file is missing, cannot be read, or does not contain valid JSON.
    /// </exception>
    public List<T> Load<T>(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new DataFileException("No data file path was supplied.");
        }

        if (!File.Exists(path))
        {
            throw new DataFileException(
                $"The data file '{path}' could not be found. " +
                "Check that the Data folder was copied to the output directory.");
        }

        try
        {
            var json = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(json))
            {
                // An empty file is treated as "no records" rather than an error.
                return new List<T>();
            }

            var records = JsonSerializer.Deserialize<List<T>>(json, SerializerOptions);

            // Deserialize returns null for the literal JSON value "null".
            return records ?? new List<T>();
        }
        catch (JsonException ex)
        {
            throw new DataFileException(
                $"The data file '{path}' is not valid JSON ({ex.Message}). " +
                "Correct the file and try again.", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataFileException(
                $"The data file '{path}' could not be read: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Writes a list of records to a JSON file, creating the folder if needed.
    /// </summary>
    /// <exception cref="DataFileException">The file could not be written.</exception>
    public void Save<T>(string path, IReadOnlyList<T> records)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new DataFileException("No data file path was supplied.");
        }

        ArgumentNullException.ThrowIfNull(records);

        try
        {
            var directory = Path.GetDirectoryName(path);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(records, SerializerOptions);
            File.WriteAllText(path, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataFileException(
                $"The data file '{path}' could not be saved: {ex.Message}", ex);
        }
    }
}
