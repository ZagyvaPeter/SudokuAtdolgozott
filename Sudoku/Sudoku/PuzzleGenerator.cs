namespace Sudoku;

public static class PuzzleGenerator
{
    private static readonly List<int> AllNumbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
    
    public static (int[,] solution, int[,] puzzle) GeneratePuzzle(Difficulty difficulty)
    {
        int[,] solution = GenerateCompleteSudoku();
        
        int cellsToRemove = difficulty switch
        {
            Difficulty.Easy => 30,
            Difficulty.Normal => 40,
            Difficulty.Hard => 50,
            Difficulty.Expert => 55,
            Difficulty.Master => 60,
            Difficulty.Extreme => 64,
            _ => 40
        };
        
        int[,] puzzle = RemoveCells(solution, cellsToRemove);
        
        return (solution, puzzle);
    }
    
    private static int[,] GenerateCompleteSudoku()
    {
        int[,] grid = new int[9, 9];
        
        for (int box = 0; box < 9; box += 3)
        {
            
            List<int> numbers = AllNumbers.Shuffle().ToList();
        
            int index = 0;
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    grid[box + r, box + c] = numbers[index++];
                }
            }
        }
        
        SolveSudoku(grid, 0, 0);
        
        return grid;
    }
    
    private static bool SolveSudoku(int[,] grid, int row, int col)
    {
        if (col == 9)
        {
            row++;
            col = 0;
        }

        if (row == 9)
            return true;
        
        if (grid[row, col] != 0)
            return SolveSudoku(grid, row, col + 1);
        
        List<int> numbers = AllNumbers.Shuffle().ToList();
        
        foreach (int num in numbers)
        {
            if (IsValidPlacement(grid, row, col, num))
            {
                grid[row, col] = num;
                
                if (SolveSudoku(grid, row, col + 1))
                    return true;
                
                grid[row, col] = 0;
            }
        }
        
        return false;
    }
    
    private static bool IsValidPlacement(int[,] grid, int row, int col, int num)
    {
        for (int c = 0; c < 9; c++)
        {
            if (grid[row, c] == num)
                return false;
        }
        
        for (int r = 0; r < 9; r++)
        {
            if (grid[r, col] == num)
                return false;
        }

        int boxRow = (row / 3) * 3;
        int boxCol = (col / 3) * 3;
        
        for (int r = boxRow; r < boxRow + 3; r++)
        {
            for (int c = boxCol; c < boxCol + 3; c++)
            {
                if (grid[r, c] == num)
                    return false;
            }
        }
        
        return true;
    }
    
    private static int[,] RemoveCells(int[,] solution, int cellsToRemove)
    {
        int[,] puzzle = (int[,])solution.Clone();
        
        List<(int row, int col)> positions = new();
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                positions.Add((r, c));
            }
        }
        
        positions = positions.Shuffle().ToList();
        
        int removed = 0;
        int attempts = 0;
        int maxAttempts = cellsToRemove * 2;
        
        foreach ((int row, int col) in positions)
        {
            if (removed >= cellsToRemove || attempts >= maxAttempts)
                break;
            
            attempts++;
            
            int backup = puzzle[row, col];
            puzzle[row, col] = 0;
            
            int solutionCount = CountSolutions((int[,])puzzle.Clone());
            
            if (solutionCount == 1)
            {
                removed++;
            }
            else
            {
                puzzle[row, col] = backup;
            }
        }
        
        return puzzle;
    }
    
    private static int CountSolutions(int[,] grid, int row = 0, int col = 0, int count = 0)
    {
        if (count > 1)
            return count;
        
        if (col == 9)
        {
            row++;
            col = 0;
        }
        
        if (row == 9)
            return count + 1;
        
        if (grid[row, col] != 0)
            return CountSolutions(grid, row, col + 1, count);
        
        for (int num = 1; num <= 9; num++)
        {
            if (IsValidPlacement(grid, row, col, num))
            {
                grid[row, col] = num;
                count = CountSolutions(grid, row, col + 1, count);
                grid[row, col] = 0; 
                
                if (count > 1)
                    return count;
            }
        }
        
        return count;
    }
}

