namespace Gomoku;

public class Game
{
    public Player Player1 { get; set; }
    public Player Player2 { get; set; }
    public int MoveCount { get; set; }
    public bool IsStarted { get; set; }
    public Board Board { get; set; }
    public int CurrentPlayer { get; set; }

    public Game()
    {
        Player1 = new Player() { Name = "Player1", Color = ConsoleColor.Red, Score = 0 };
        Player2 = new Player() { Name = "Player2", Color = ConsoleColor.Blue, Score = 0 };

        InitializeNewGame();
    }

    public void InitializeNewGame()
    {
        Board = new Board();
        CurrentPlayer = 1;
        MoveCount = 0;
        IsStarted = false;
    }

    public void ChangePlayer(int playerNumber, string name, ConsoleColor color)
    {
        Player playerToEdit = playerNumber == 1 ? Player1 : Player2;

        playerToEdit.Name = name;
        playerToEdit.Color = color;
    }

    public void LoadSave()
    {
        Console.WriteLine("Load game functionality is not implemented yet.");
    }

    public void Play()
    {
        IsStarted = true;

        while (true)
        {
            DisplayBoard();
            ConsoleHelper.WriteLineColored($"{GetCurrentPlayer().Name}'s turn (Symbol: {(GetCurrentPlayer().Color == ConsoleColor.Red ? "X" : "O")})", GetCurrentPlayer().Color);
            ConsoleHelper.WriteColored("Enter row and column (e.g., 3 4) or \"menu\": ", ConsoleColor.Gray);
            string input = Console.ReadLine() ?? string.Empty;

            if (input == "menu")
            {
                break;
            }

            if (TryParseMove(input, out int x, out int y))
            {
                if (Board.MakeMove(x, y, CurrentPlayer))
                {
                    if (Board.CheckWin(CurrentPlayer))
                    {
                        DisplayBoard();
                        ConsoleHelper.WriteLineColoredWithReadKey($"{GetCurrentPlayer().Name} wins!", GetCurrentPlayer().Color);
                        GetCurrentPlayer().Score++;
                        IsStarted = false;
                        break;
                    }
                    SwitchPlayer();
                    MoveCount++;
                }
                else
                {
                    ConsoleHelper.WriteLineColoredWithReadKey("Invalid move. Cell is already occupied or out of bounds.", ConsoleColor.Red);
                }
            }
            else
            {
                ConsoleHelper.WriteLineColoredWithReadKey("Invalid input. Please enter row and column as two numbers separated by a space.", ConsoleColor.Red);
            }
        }
    }

    private void DisplayBoard()
    {
        ConsoleHelper.ClearWithHeader("Gomoku Game");
        Board.DisplayBoard(Player1.Color, Player2.Color);
    }

    private Player GetCurrentPlayer()
    {
        return CurrentPlayer == 1 ? Player1 : Player2;
    }

    private void SwitchPlayer()
    {
        CurrentPlayer = CurrentPlayer == 1 ? 2 : 1;
    }

    private bool TryParseMove(string input, out int x, out int y)
    {
        x = y = -1;
        var parts = input.Split(' ');
        return parts.Length == 2 &&
               int.TryParse(parts[0], out x) &&
               int.TryParse(parts[1], out y);
    }
}
