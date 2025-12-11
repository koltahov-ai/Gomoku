namespace Gomoku;

public class Menu
{
    private Game _game; // The current game instance

    public Menu()
    {
        _game = new Game(); // Initialize a new game instance
    }

    // Displays the main menu and handles user input
    public void Display()
    {
        int choice = 0;

        while (choice != 7)
        {
            ConsoleHelper.ClearWithHeader("=== Player Info ===");
            ConsoleHelper.WriteLineColored($"{"Name",-15}{"Color",-15}{"Score",-10}", ConsoleColor.Green);
            ConsoleHelper.WriteLineColored(new string('-', 35), ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColored($"{_game.Player1.Name,-15}{_game.Player1.Color,-15}{_game.Player1.Score,-10}", ConsoleColor.Yellow);
            ConsoleHelper.WriteLineColored($"{_game.Player2.Name,-15}{_game.Player2.Color,-15}{_game.Player2.Score,-10}", ConsoleColor.Yellow);
            ConsoleHelper.WriteLineColored(new string('-', 35), ConsoleColor.Cyan);

            Console.WriteLine();

            if (_game.IsStarted)
            {
                ConsoleHelper.WriteLineColored("=== Current Game ===");
                ConsoleHelper.WriteLineColored($"{"Player 1",-15}{"Player 2",-15}{"Move",-10}{"Current Player",-10}", ConsoleColor.Green);
                ConsoleHelper.WriteLineColored(new string('-', 45), ConsoleColor.Cyan);
                ConsoleHelper.WriteLineColored($"{_game.Player1.Name,-15}{_game.Player2.Name,-15}{_game.MoveCount,-10}{_game.CurrentPlayer,-10}", ConsoleColor.Yellow);
                ConsoleHelper.WriteLineColored(new string('-', 45), ConsoleColor.Cyan);

                Console.WriteLine();
            }

            ConsoleHelper.WriteLineColored("=== Gomoku Menu ===", ConsoleColor.Magenta);
            ConsoleHelper.WriteLineColored("1. Start New Game", ConsoleColor.Blue);
            ConsoleHelper.WriteLineColored("2. Continue Game", _game.IsStarted ? ConsoleColor.Blue : ConsoleColor.DarkBlue);
            ConsoleHelper.WriteLineColored("3. Load Last Save", ConsoleColor.Blue);
            ConsoleHelper.WriteLineColored("4. Save Current Game", _game.IsStarted ? ConsoleColor.Blue : ConsoleColor.DarkBlue);
            ConsoleHelper.WriteLineColored("5. Settings", ConsoleColor.Blue);
            ConsoleHelper.WriteLineColored("6. Top Scores", ConsoleColor.Blue);
            ConsoleHelper.WriteLineColored("7. Exit", ConsoleColor.Blue);
            ConsoleHelper.WriteColored("Enter your choice: ", ConsoleColor.Gray);

            string? input = Console.ReadLine();
            if (int.TryParse(input, out choice))
            {
                switch (choice)
                {
                    case 1:
                        _game.InitializeNewGame();
                        _game.Play();
                        break;
                    case 2:
                        if (!_game.IsStarted) break;

                        _game.Play();
                        break;
                    case 3:
                        _game = SaveManager.LoadGame() ?? _game;
                        break;
                    case 4:
                        if (!_game.IsStarted) break;

                        SaveManager.SaveGame(_game);
                        break;
                    case 5:
                        Settings();
                        break;
                    case 6:
                        TopScores();
                        break;
                    case 7:
                        ConsoleHelper.WriteLineColored("Exiting the game. Goodbye!", ConsoleColor.Green);
                        break;
                    default:
                        ConsoleHelper.WriteLineColoredWithReadKey("Invalid choice. Please try again.", ConsoleColor.Red);
                        break;
                }
            }
            else
            {
                ConsoleHelper.WriteLineColoredWithReadKey("Please enter a valid number!\n\n", ConsoleColor.Red);
            }
        }
    }

    // Displays the settings menu
    private void Settings()
    {
        int choice = 0;

        while (choice != 3)
        {
            ConsoleHelper.ClearWithHeader("=== Settings ===");
            ConsoleHelper.WriteLineColored("1. Edit Player1", ConsoleColor.Blue);
            ConsoleHelper.WriteLineColored("2. Edit Player2", ConsoleColor.Blue);
            ConsoleHelper.WriteLineColored("3. Return to main menu", ConsoleColor.Blue);
            ConsoleHelper.WriteColored("Enter your choice: ", ConsoleColor.Gray);

            string? input = Console.ReadLine();
            if (int.TryParse(input, out choice))
            {
                switch (choice)
                {
                    case 1:
                        ChangePlayer(1);
                        break;
                    case 2:
                        ChangePlayer(2);
                        break;
                    case 3:
                        return;
                    default:
                        ConsoleHelper.WriteLineColored("Invalid choice. Please try again.", ConsoleColor.Red);
                        break;
                }
            }
            else
            {
                ConsoleHelper.WriteLineColored("Please enter a valid number!\n\n", ConsoleColor.Red);
            }
        }
    }

    // Allows the user to change a player's name and color
    private void ChangePlayer(int playerNumber)
    {
        ConsoleHelper.WriteColored("Enter new name: ", ConsoleColor.Gray);
        string newName = Console.ReadLine() ?? $"Player{playerNumber}";

        ConsoleHelper.WriteLineColored("Choose new color:", ConsoleColor.Cyan);
        foreach (var color in Enum.GetValues(typeof(ConsoleColor)))
        {
            ConsoleHelper.WriteLineColored($"- {color}", ConsoleColor.Gray);
        }

        ConsoleHelper.WriteColored("Enter your choice: ", ConsoleColor.Gray);
        string? userInput = Console.ReadLine();

        if (!Enum.TryParse(userInput, true, out ConsoleColor newColor))
        {
            ConsoleHelper.WriteLineColoredWithReadKey("Invalid color choice. Color was restored to black.", ConsoleColor.Red);
        }

        _game.ChangePlayer(playerNumber, newName, newColor);
    }

    // Displays the top scores and allows saving scores
    private void TopScores()
    {
        int choice = 0;

        while (choice != 3)
        {
            int rank = 1;
            var scores = SaveManager.LoadScores();

            scores.Sort((a, b) => b.Score.CompareTo(a.Score));

            ConsoleHelper.ClearWithHeader("=== Top Scores ===");
            ConsoleHelper.WriteLineColored($"{"Rank",-5}{"Name",-20}{"Score",-10}", ConsoleColor.Green);
            ConsoleHelper.WriteLineColored(new string('-', 35), ConsoleColor.Cyan);

            foreach (var score in scores)
            {
                ConsoleHelper.WriteLineColored($"{rank,-5}{score.Name,-20}{score.Score,-10}", ConsoleColor.Yellow);
                rank++;
            }

            ConsoleHelper.WriteLineColored(new string('-', 35), ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColored("1. Save Player1 Score", ConsoleColor.Blue);
            ConsoleHelper.WriteLineColored("2. Save Player2 Score", ConsoleColor.Blue);
            ConsoleHelper.WriteLineColored("3. Return to main menu", ConsoleColor.Blue);
            ConsoleHelper.WriteColored("Enter your choice: ", ConsoleColor.Gray);

            string? input = Console.ReadLine();
            if (int.TryParse(input, out choice))
            {
                switch (choice)
                {
                    case 1:
                        ChnageScore(scores, _game.Player1);
                        break;
                    case 2:
                        ChnageScore(scores, _game.Player2);
                        break;
                    case 3:
                        return;
                    default:
                        ConsoleHelper.WriteLineColoredWithReadKey("Invalid choice. Please try again.", ConsoleColor.Red);
                        break;
                }
            }
            else
            {
                ConsoleHelper.WriteLineColoredWithReadKey("Please enter a valid number!\n\n", ConsoleColor.Red);
            }
        }
    }

    // Updates or adds a player's score to the top scores
    private void ChnageScore(List<Player> scores, Player score)
    {
        var existingScore = scores.FirstOrDefault(s => s.Name == score.Name);
        if (existingScore != null)
        {
            ConsoleHelper.WriteLineColored("Score for Player1 already exists in the top scores.", ConsoleColor.Red);
            ConsoleHelper.WriteColored("Do you want to override it (y/n):", ConsoleColor.Red);

            string? input = Console.ReadLine();
            if (input == "y")
            {
                existingScore.Score = score.Score;
            }
            else
            {
                return;
            }
        }
        else
        {
            scores.Add(score);
        }

        SaveManager.SaveScores(scores);
    }
}

