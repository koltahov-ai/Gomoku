using System.Text.Json;

namespace Gomoku;

// Static class for managing game and score saving/loading
public static class SaveManager
{
    private const string _saveGameFilePath = "game_save.json"; // File path for saving game state
    private const string _saveScoreFilePath = "score_save.json"; // File path for saving player scores

    // Saves the current game state to a file
    public static void SaveGame(Game game)
    {
        // Serialize the game object to JSON with custom options
        string json = JsonSerializer.Serialize(
            game,
            new JsonSerializerOptions { WriteIndented = true, Converters = { new TwoDimensionalIntArrayConverter() } }
        );

        // Write the serialized JSON to the save file
        File.WriteAllText(_saveGameFilePath, json);

        // Notify the user that the game has been saved
        ConsoleHelper.WriteLineColored($"Game saved to {_saveGameFilePath}", ConsoleColor.Green);
    }

    // Loads the game state from a file
    public static Game? LoadGame()
    {
        // Check if the save file exists
        if (!File.Exists(_saveGameFilePath))
        {
            ConsoleHelper.WriteLineColored("No save file found.", ConsoleColor.Red);
            return null; // Return null if no save file is found
        }

        // Read the JSON content from the save file
        string json = File.ReadAllText(_saveGameFilePath);

        // Deserialize the JSON content into a Game object
        var game = JsonSerializer.Deserialize<Game>(
            json,
            new JsonSerializerOptions { WriteIndented = true, Converters = { new TwoDimensionalIntArrayConverter() } }
        );

        // Check if deserialization was successful
        if (game == null)
        {
            ConsoleHelper.WriteLineColored("Failed to load game state.", ConsoleColor.Red);
            return null; // Return null if deserialization failed
        }

        // Notify the user that the game has been loaded successfully
        ConsoleHelper.WriteLineColored("Game loaded successfully.", ConsoleColor.Green);
        return game; // Return the loaded game object
    }

    // Saves the scores of all players to a file
    public static void SaveScores(List<Player> players)
    {
        // Serialize the list of players to JSON
        string json = JsonSerializer.Serialize(
            players,
            new JsonSerializerOptions { WriteIndented = true }
        );

        // Write the serialized JSON to the score save file
        File.WriteAllText(_saveScoreFilePath, json);

        // Notify the user that the scores have been saved
        ConsoleHelper.WriteLineColored($"Scores saved to {_saveScoreFilePath}", ConsoleColor.Green);
    }

    // Loads the scores of all players from a file
    public static List<Player> LoadScores()
    {
        // Check if the score save file exists
        if (!File.Exists(_saveScoreFilePath))
        {
            ConsoleHelper.WriteLineColored("No save file found.", ConsoleColor.Red);
            return new List<Player>(); // Return an empty list if no save file is found
        }

        // Read the JSON content from the score save file
        string json = File.ReadAllText(_saveScoreFilePath);

        // Deserialize the JSON content into a list of Player objects
        var scores = JsonSerializer.Deserialize<List<Player>>(
            json,
            new JsonSerializerOptions { WriteIndented = true }
        );

        // Check if deserialization was successful
        if (scores == null)
        {
            ConsoleHelper.WriteLineColored("Failed to load top scores.", ConsoleColor.Red);
            return new List<Player>(); // Return an empty list if deserialization failed
        }

        // Notify the user that the scores have been loaded successfully
        ConsoleHelper.WriteLineColored("Scores loaded successfully.", ConsoleColor.Green);
        return scores; // Return the loaded list of player scores
    }
}