using System.Text.Json;
using System.Text.Json.Serialization;

namespace Gomoku;

// Custom JSON converter for serializing and deserializing 2D arrays (int[,])
public class TwoDimensionalIntArrayConverter : JsonConverter<int[,]>
{
    // Reads and deserializes a 2D array (int[,]) from JSON
    public override int[,]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Parse the JSON document from the reader
        using var jsonDoc = JsonDocument.ParseValue(ref reader);

        // Get the dimensions of the 2D array (rows and columns)
        var rowLength = jsonDoc.RootElement.GetArrayLength();
        var columnLength = jsonDoc.RootElement.EnumerateArray().First().GetArrayLength();

        // Initialize the 2D array with the parsed dimensions
        int[,] grid = new int[rowLength, columnLength];

        // Populate the 2D array with values from the JSON document
        int row = 0;
        foreach (var array in jsonDoc.RootElement.EnumerateArray())
        {
            int column = 0;
            foreach (var number in array.EnumerateArray())
            {
                grid[row, column] = number.GetInt32(); // Parse and assign the integer value
                column++;
            }
            row++;
        }

        return grid; // Return the deserialized 2D array
    }

    // Writes and serializes a 2D array (int[,]) to JSON
    public override void Write(Utf8JsonWriter writer, int[,] value, JsonSerializerOptions options)
    {
        writer.WriteStartArray(); // Start the outer JSON array
        for (int i = 0; i < value.GetLength(0); i++) // Iterate through rows
        {
            writer.WriteStartArray(); // Start a new inner JSON array (row)
            for (int j = 0; j < value.GetLength(1); j++) // Iterate through columns
            {
                writer.WriteNumberValue(value[i, j]); // Write the integer value
            }
            writer.WriteEndArray(); // End the inner JSON array (row)
        }
        writer.WriteEndArray(); // End the outer JSON array
    }
}
