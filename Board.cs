namespace Gomoku;

public class Board
{
    public int[,] BoardArray { get; init; } // 2D array to represent the board

    private const int _size = 15; // Size of the board (15x15)

    public Board()
    {
        BoardArray = new int[_size, _size];
        InitializeBoard();
    }

    // Initializes the board with empty cells
    public void InitializeBoard()
    {
        for (int i = 0; i < _size; i++)
        {
            for (int j = 0; j < _size; j++)
            {
                BoardArray[i, j] = 0; // 0 represents an empty cell
            }
        }
    }

    // Displays the board in the console
    public void DisplayBoard(ConsoleColor player1Color = ConsoleColor.Red, ConsoleColor player2Color = ConsoleColor.Blue)
    {
        ConsoleHelper.WriteLineColored("   " + string.Join(" ", Enumerable.Range(0, _size).Select(x => x.ToString("D2"))), ConsoleColor.Yellow);
        for (int i = 0; i < _size; i++)
        {
            ConsoleHelper.WriteColored($"{i:D2} ", ConsoleColor.Yellow);
            for (int j = 0; j < _size; j++)
            {
                char symbol = BoardArray[i, j] switch
                {
                    1 => 'X', // Player 1
                    2 => 'O', // Player 2
                    _ => '.'  // Empty cell
                };
                ConsoleColor color = BoardArray[i, j] switch
                {
                    1 => player1Color,
                    2 => player2Color,
                    _ => ConsoleColor.Gray
                };
                ConsoleHelper.WriteColored($"{symbol}  ", color);
            }
            Console.WriteLine();
        }
    }

    // Makes a move on the board
    public bool MakeMove(int x, int y, int player)
    {
        if (x < 0 || x >= _size || y < 0 || y >= _size || BoardArray[x, y] != 0)
        {
            return false; // Invalid move
        }

        BoardArray[x, y] = player;
        return true;
    }

    // Checks if a player has won
    public bool CheckWin(int player)
    {
        // Check rows, columns, and diagonals for a sequence of 5
        for (int i = 0; i < _size; i++)
        {
            for (int j = 0; j < _size; j++)
            {
                if (BoardArray[i, j] == player)
                {
                    if (CheckDirection(i, j, 1, 0, player) || // Horizontal
                        CheckDirection(i, j, 0, 1, player) || // Vertical
                        CheckDirection(i, j, 1, 1, player) || // Diagonal \
                        CheckDirection(i, j, 1, -1, player))  // Diagonal /
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    // Helper method to check a direction for a sequence of 5
    private bool CheckDirection(int x, int y, int dx, int dy, int player)
    {
        int count = 0;
        for (int i = 0; i < 5; i++)
        {
            int nx = x + i * dx;
            int ny = y + i * dy;

            if (nx >= 0 && nx < _size && ny >= 0 && ny < _size && BoardArray[nx, ny] == player)
            {
                count++;
            }
            else
            {
                break;
            }
        }
        return count >= 5;
    }
}
