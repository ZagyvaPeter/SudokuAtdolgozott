namespace Sudoku;

public partial class MainPage : ContentPage
{
    private SudokuGame _game = new SudokuGame();
    
    private int _mistakes = 0;
    private int _score = 0;
    private int _selectedRow = -1;
    private int _selectedCol = -1;
    private int _highlightedNumber = -1;
    private bool _highlightMode = false;
    private bool _notesMode = false;
    private bool _isPaused = false;
    private Difficulty _currentDifficulty;

    private Button[] _numberButtons = new Button[9];
    private Label[,] _cellLabels = new Label[9, 9];
    private Grid[,] _cellNotes = new Grid[9, 9];
    private HashSet<int>[,] _cellNotesValues = new HashSet<int>[9, 9];

    private IDispatcherTimer _timer;
    private DateTime _startTime;
    private DateTime _pauseTimeStamp;

    #region constants

    private const int MAXMISTAKES = 3;
    private const string NUMBERBUTTONTEXT = "B0B0B0";
    private const string NOTELABELTEXT = "b4b4fa";
    private const string FIXEDCELLTEXT = "C8C8C8";
    private const string USERENTEREDCELLTEXT = "4a90e2";
    private const string CONFLICTEDCELLTEXT = "ff6464";
    private const string DARKGRIDBG = "323945";
    private const string LIGHTGRIDBG = "3c434f";
    private const string HIGHLIGHTSELECTEDCELLBG = "bbdefb";
    private const string HIGHLIGHTEDNOTEBG = "50c8bedc";
    private const string HIGHLIGHTROWCOLBG = "121428";

    #endregion
    
    public MainPage()
    {
        InitializeComponent();
        CreateNumberButtons();
        InitializeGrid();
        InitializeTimer();
        _startTime = DateTime.Now;
        _currentDifficulty = Difficulty.Easy;
        (int[,] solution, int[,] puzzle) generated = PuzzleGenerator.GeneratePuzzle(_currentDifficulty);
        _game.LoadPuzzle(generated.puzzle, generated.solution);
        UpdateGrid();
    }
    
    public MainPage(Difficulty diff)
    {
        InitializeComponent();
        CreateNumberButtons();
        InitializeGrid();
        InitializeTimer();
        _startTime = DateTime.Now;
        _currentDifficulty = diff;
        (int[,] solution, int[,] puzzle) generated = PuzzleGenerator.GeneratePuzzle(diff);
        _game.LoadPuzzle(generated.puzzle, generated.solution);
        UpdateGrid();
    }
    
    private void CreateNumberButtons()
    {
        for (int i = 0; i < 9; i++)
        {
            Button button = new Button
            {
                Text = (i + 1).ToString(),
                FontSize = 28,
                Padding = new Thickness(3),
                TextColor = Color.FromArgb(NUMBERBUTTONTEXT),
                BackgroundColor = Colors.Transparent,
                MinimumWidthRequest = 30,
                WidthRequest = 30,
                HorizontalOptions = LayoutOptions.Start
            };
            button.Pressed += PlaceNumber;
            //button.Clicked += OnNumberPressed;
            //button.Released += OnNumberReleased;

            NumberPadGrid.Add(button, i);
            _numberButtons[i] = button;
        }
    }
    
    private void InitializeTimer()
    {
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (o, e) =>
        {
            if (!_isPaused)
            {
                var elapsed = DateTime.Now - _startTime;
                TimeLabel.Text = $"{(int)elapsed.TotalMinutes}:{elapsed.Seconds:D2}";
            }
        };
        _timer.Start();
    }
    
    private void InitializeGrid()
    {
        for (int i = 0; i < 9; i++)
            for (int j = 0; j < 9; j++)
                _cellNotesValues[i, j] = new HashSet<int>();

        
        for (int i = 0; i < 9; i++)
        {
            SudokuGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
            SudokuGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        }
        
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                Border border = new Border
                {
                    Padding = 3
                };
                
                double topMargin = row % 3 == 0 && row != 0 ? 2 : 0.5;
                double leftMargin = col % 3 == 0 && col != 0 ? 2 : 0.5;
                border.Margin = new Thickness(leftMargin, topMargin, 0, 0);
                
                Grid cellContent = new Grid();
                
                Grid noteGrid = new Grid { IsVisible = false };
                for (int i = 0; i < 3; i++)
                {
                    noteGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
                    noteGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
                }

                for (int i = 0; i < 9; i++)
                {
                    Label noteLabel = new Label
                    {
                        Text = "",
                        FontSize = 11,
                        Padding = new Thickness(1),
                        TextColor = Color.FromArgb(NOTELABELTEXT),
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalTextAlignment = TextAlignment.Center,
                        VerticalTextAlignment = TextAlignment.Center
                    };
                    noteGrid.Add(noteLabel, i % 3, i / 3);
                }
                
                Label mainLabel = new Label
                {
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Fill,
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalTextAlignment = TextAlignment.Center,
                    FontSize = 22,
                    TextColor = Colors.Black,
                    FontAttributes = FontAttributes.Bold
                };
                
                cellContent.Children.Add(noteGrid);
                cellContent.Children.Add(mainLabel);
                
                border.Content = cellContent;
                
                TapGestureRecognizer tapGesture = new TapGestureRecognizer();
                int r = row;
                int c = col;
                tapGesture.Tapped += (o, e) => OnCellTapped(r, c, o!, e);
                border.GestureRecognizers.Add(tapGesture);
                
                _cellLabels[row, col] = mainLabel;
                _cellNotes[row, col] = noteGrid;
                
                SudokuGrid.Add(border, col, row);
            }
        }
    }

    private void UpdateGrid()
    {
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                int value = _game.GetCell(row, col);
                Label mainLabel = _cellLabels[row, col];
                Grid noteGrid = _cellNotes[row, col];
                
                Color bgColor = ((row / 3) + (col / 3)) % 2 == 0 
                    ? Color.FromArgb(DARKGRIDBG) 
                    : Color.FromArgb(LIGHTGRIDBG);
                if (!_highlightMode)
                {
                    if (row == _selectedRow && col == _selectedCol)
                    {
                        bgColor = Color.FromArgb(HIGHLIGHTSELECTEDCELLBG);
                    }
                    else if (row == _selectedRow || col == _selectedCol)
                    {
                        bgColor = Color.FromArgb(HIGHLIGHTROWCOLBG);
                    }
                    else if ((row / 3) == (_selectedRow / 3) &&
                             (col / 3) == (_selectedCol / 3))
                    {
                        bgColor = Color.FromArgb(HIGHLIGHTROWCOLBG);
                    }
                }
                
                if (value != 0)
                {
                    mainLabel.Text = value.ToString();
                    mainLabel.FontSize = 22;
                    mainLabel.IsVisible = true;
                    noteGrid.IsVisible = false;
                    
                    if (_game.IsFixed[row, col])
                    {
                        mainLabel.TextColor = Color.FromArgb(FIXEDCELLTEXT);
                        mainLabel.FontAttributes = FontAttributes.Bold;
                    }
                    else
                    {
                        mainLabel.TextColor = Color.FromArgb(USERENTEREDCELLTEXT);
                        mainLabel.FontAttributes = FontAttributes.None;
                    }
                    
                    
                    if (!_game.IsValidPlacement(row, col, value))
                    {
                        mainLabel.TextColor = Color.FromArgb(CONFLICTEDCELLTEXT);
                    }
                    
                    if (value == _highlightedNumber)
                    {
                        bgColor = Color.FromArgb(HIGHLIGHTROWCOLBG);
                    }
                    mainLabel.BackgroundColor = bgColor;
                }
                else if (_cellNotesValues[row, col].Count > 0)
                {
                    mainLabel.IsVisible = false;
                    noteGrid.IsVisible = true;
                    
                    for (int i = 1; i <= 9; i++)
                    {
                        var noteLabel = noteGrid.Children[i - 1] as Label;
                        if (noteLabel != null)
                        {
                            if (_cellNotesValues[row, col].Contains(i))
                            {
                                noteLabel.Text = i.ToString();
                                
                                if (i == _highlightedNumber)
                                {
                                    noteLabel.TextColor = Colors.White;
                                    noteLabel.FontAttributes = FontAttributes.Bold;
                                    noteLabel.BackgroundColor = Color.FromArgb(HIGHLIGHTEDNOTEBG);
                                }
                                else
                                {
                                    noteLabel.TextColor = Color.FromArgb(NOTELABELTEXT);
                                    noteLabel.FontAttributes = FontAttributes.None;
                                    noteLabel.BackgroundColor = Colors.Transparent;
                                }
                            }
                            else
                            {
                                noteLabel.Text = "";
                            }
                        }
                    }
                    noteGrid.BackgroundColor = bgColor;
                }
                else
                {
                    mainLabel.Text = "";
                    mainLabel.IsVisible = true;
                    mainLabel.BackgroundColor = bgColor;
                    noteGrid.IsVisible = false;
                }
            }
        }

        if (_game.IsSolved())
        {
            //TODO: ShowWinDialog();
        }
    }
    
    private void UpdateStatsDisplay()
    {
        DifficultyLabel.Text = _currentDifficulty.ToString();
        MistakesLabel.Text = $"{_mistakes}/{MAXMISTAKES}";
        ScoreLabel.Text = _score.ToString();
    }
    
    private void OnCellTapped(int row, int col, Object sender, EventArgs e)
    {
        if (_game.IsFixed[row, col])
            return;
        
        _selectedRow = row;
        _selectedCol = col;
        
        if (_highlightMode)
        {
            PlaceNumber(sender, e);
            return;
        }
        
        UpdateGrid();
    }
    
    private void PlaceNumber(object? sender, EventArgs e)
    {
        Button button = (Button)sender!;
        int number = int.Parse(button.Text);
        
        if (_selectedRow == -1 || _selectedCol == -1 ||
            _game.IsFixed[_selectedRow, _selectedCol])
        {
            return;
        }
        
        if (_notesMode)
        {
            if (_cellNotesValues[_selectedRow, _selectedCol].Contains(number))
                _cellNotesValues[_selectedRow, _selectedCol].Remove(number);
            else
                _cellNotesValues[_selectedRow, _selectedCol].Add(number);
            UpdateGrid();
        }
        else
        {
            _cellNotesValues[_selectedRow, _selectedCol].Clear();

            _game.SetCell(_selectedRow, _selectedCol, number);

            //TODO: SaveNotesForUndo(_selectedRow, _selectedCol, number);

            //TODO: ClearNotesInRelatedCells(_selectedRow, _selectedCol, number);

            //int oldValue = _game.GetCell(_selectedRow, _selectedCol);
            //TODO: moveHistory.Push((_selectedRow, _selectedCol, oldValue, number));

            if (!_game.IsValidPlacement(_selectedRow, _selectedCol, number))
            {
                _mistakes++;
                _score = Math.Max(0, _score - 50);
                
                if (_mistakes >= MAXMISTAKES)
                {
                    //TODO: ShowGameOverDialog();
                }
            }
            else
            {
                _score += 5;
            }
            UpdateStatsDisplay();
            UpdateGrid();
        }
    }

    private void BackButton_OnClicked(object? sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    private void PauseButton_OnClicked(object? sender, EventArgs e)
    {
        _isPaused = !_isPaused;
            
        if (_isPaused)
        {
            _pauseTimeStamp = DateTime.Now;
            SudokuGrid.Opacity = 0.3;
        }
        else
        {
            _startTime += DateTime.Now - _pauseTimeStamp;
            SudokuGrid.Opacity = 1.0;
        }
    }

    private void UndoButton_OnClicked(object? sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    private void EraseButton_OnClicked(object? sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    private void NotesButton_OnClicked(object? sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    private void NotesButton_OnPressed(object? sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    private void NotesButton_OnReleased(object? sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    private void HintButton_OnClicked(object? sender, EventArgs e)
    {
        throw new NotImplementedException();
    }
}