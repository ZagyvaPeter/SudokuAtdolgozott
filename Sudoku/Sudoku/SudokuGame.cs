namespace Sudoku;

public class SudokuGame
{
    private int[,] board;
    private int[,] solution;
    private bool[,] isFixed;
        
    public int[,] Board => board;
    public int[,] Solution => solution;
    public bool[,] IsFixed => isFixed;

    private bool IsValidIndex(int r, int c) 
        => 0 <= r && r < 9 && 0 <= c && c < 9;
    private bool IsValidValue(int v) 
        => 0 <= v && v <= 9; 
    
    public bool IsNumberDone(int n)
        => board.Cast<int>().Count(x => x == n) == 9;
        
    public SudokuGame()
    {
        board = new int[9, 9];
        solution = new int[9, 9];
        isFixed = new bool[9, 9];
    }
    
    public bool SetCell(int row, int col, int value)
    {
        if (!IsValidIndex(row, col) || 
            isFixed[row, col] || 
            !IsValidValue(value) ||
            !IsValidPlacement(row, col, value))
            return false;
            
        board[row, col] = value;
        return true;
    }
    
    public int GetCell(int row, int col)
    {
        if (!IsValidIndex(row, col))
            return 0;
            
        return board[row, col];
    }
    
      
    public bool IsValidPlacement(int row, int col, int value)
    {
        return solution[row, col] == value;
        
        if (value == 0) return true;
        
        for (int c = 0; c < 9; c++)
        {
            if (c != col && board[row, c] == value)
                return false;
        }
        
        for (int r = 0; r < 9; r++)
        {
            if (r != row && board[r, col] == value)
                return false;
        }
        
        int boxRow = (row / 3) * 3;
        int boxCol = (col / 3) * 3;
            
        for (int r = boxRow; r < boxRow + 3; r++)
        {
            for (int c = boxCol; c < boxCol + 3; c++)
            {
                if ((r != row || c != col) && board[r, c] == value)
                    return false;
            }
        }
            
        return true;
    }
    
    public bool IsSolved()
    {
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                if (board[row, col] == 0 || 
                    !IsValidPlacement(row, col, board[row, col]))
                    return false;
            }
        }
        return true;
    }
    
    public void LoadPuzzle(int[,] puzzle, int[,] solvedPuzzle)
    {
        solution = solvedPuzzle;
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                board[row, col] = puzzle[row, col];
                isFixed[row, col] = puzzle[row, col] != 0;
            }
        }
    }
}