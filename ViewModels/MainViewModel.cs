using MineSweeper.Helpers;
using MineSweeper.Services;
using MineSweeper.ViewModels;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace MineSweeper;

public class MainViewModel : BaseViewModel
{
    private readonly GameService _gameService = new();

    public ObservableCollection<CellViewModel> Cells { get; set; }

    private bool _isFirstClick = true;
    private bool _isGameOver = false;

    #region Grid + Window

    private int _rows;
    public int Rows
    {
        get => _rows;
        set
        {
            _rows = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(WindowHeight));
        }
    }

    private int _columns;
    public int Columns
    {
        get => _columns;
        set
        {
            _columns = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(WindowWidth));
        }
    }

    public int CellSize =>
        Rows <= 10 ? 40 :
        Rows <= 16 ? 30 : 22;

    public int WindowWidth => Columns * CellSize + 40;
    public int WindowHeight => Rows * CellSize + 160;

    #endregion

    #region Difficulty

    private Difficulty _selectedDifficulty = Difficulty.Easy;
    public Difficulty SelectedDifficulty
    {
        get => _selectedDifficulty;
        set
        {
            _selectedDifficulty = value;
            OnPropertyChanged();
            InitGame();
        }
    }

    public int Mines { get; set; }

    #endregion

    #region Score + Timer + HighScore

    private int _score;
    public int Score
    {
        get => _score;
        set
        {
            _score = value;
            OnPropertyChanged();
        }
    }

    private int _highScore;
    public int HighScore
    {
        get => _highScore;
        set
        {
            _highScore = value;
            OnPropertyChanged();
        }
    }

    private int _time;
    public int Time
    {
        get => _time;
        set
        {
            _time = value;
            OnPropertyChanged();
        }
    }

    private int _cellsOpened;
    private int _flagsCorrect;

    private DispatcherTimer _timer;

    private const string ScoreFile = "highscore.txt";

    private void StartTimer()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };

        _timer.Tick += (s, e) =>
        {
            Time++;
            UpdateScore();
        };

        _timer.Start();
    }

    private void StopTimer()
    {
        _timer?.Stop();
    }

    private void UpdateScore()
    {
        Score = (_cellsOpened * 10) + (_flagsCorrect * 20) - Time;
    }

    private void LoadHighScore()
    {
        if (File.Exists(ScoreFile))
        {
            var text = File.ReadAllText(ScoreFile);
            if (int.TryParse(text, out int score))
                HighScore = score;
        }
    }

    private void SaveHighScore()
    {
        File.WriteAllText(ScoreFile, HighScore.ToString());
    }

    #endregion

    #region Flag

    private int _flagsUsed;
    public int FlagsRemaining => Mines - _flagsUsed;

    #endregion

    public ICommand RestartCommand { get; }

    public MainViewModel()
    {
        LoadHighScore();
        RestartCommand = new RelayCommand(_ => InitGame());
        InitGame();
    }

    private void InitGame()
    {
        _isGameOver = false;
        _isFirstClick = true;

        var (rows, cols, mines) = GetConfig();

        Rows = rows;
        Columns = cols;
        Mines = mines;

        Score = 0;
        Time = 0;
        _cellsOpened = 0;
        _flagsCorrect = 0;
        _flagsUsed = 0;

        OnPropertyChanged(nameof(FlagsRemaining));

        StartTimer();

        _gameService.InitializeEmpty(rows, cols);

        Cells = new ObservableCollection<CellViewModel>();

        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                var cellVm = new CellViewModel(_gameService.Board.Cells[r, c], r, c);

                cellVm.ClickCommand = new RelayCommand(_ => OnCellClick(cellVm));
                cellVm.RightClickCommand = new RelayCommand(_ => OnRightClick(cellVm));
                cellVm.IsGameActive = true;

                Cells.Add(cellVm);
            }

        OnPropertyChanged(nameof(Cells));
        OnPropertyChanged(nameof(CellSize));
        OnPropertyChanged(nameof(WindowWidth));
        OnPropertyChanged(nameof(WindowHeight));
    }

    private void OnCellClick(CellViewModel cellVm)
    {
        if (_isGameOver) return;

        var cell = _gameService.Board.Cells[cellVm.Row, cellVm.Column];

        if (cell.IsFlagged) return;

        if (_isFirstClick)
        {
            _gameService.GenerateSafeBoard(cellVm.Row, cellVm.Column, Mines);
            _isFirstClick = false;
        }

        if (!cell.IsRevealed)
            _cellsOpened++;

        _gameService.Reveal(cellVm.Row, cellVm.Column);

        if (cell.IsMine)
        {
            _isGameOver = true;

            foreach (var c in _gameService.Board.Cells)
                c.IsRevealed = true;

            EndGame("💣 Game Over!");
            return;
        }

        RefreshAll();
        UpdateScore();
        CheckWin();
    }

    private void OnRightClick(CellViewModel cellVm)
    {
        if (_isGameOver) return;

        var cell = _gameService.Board.Cells[cellVm.Row, cellVm.Column];

        if (cell.IsRevealed) return;

        if (!cell.IsFlagged && _flagsUsed >= Mines)
            return;

        cell.IsFlagged = !cell.IsFlagged;

        if (cell.IsFlagged)
            _flagsUsed++;
        else
            _flagsUsed--;

        if (cell.IsFlagged && cell.IsMine)
            _flagsCorrect++;
        else if (!cell.IsFlagged && cell.IsMine)
            _flagsCorrect--;

        OnPropertyChanged(nameof(FlagsRemaining));

        UpdateScore();
        cellVm.Refresh();
    }

    private void RefreshAll()
    {
        foreach (var c in Cells)
            c.Refresh();
    }

    private void CheckWin()
    {
        foreach (var cell in _gameService.Board.Cells)
        {
            if (!cell.IsMine && !cell.IsRevealed)
                return;
        }

        _isGameOver = true;
        EndGame("🎉 You Win!");
    }

    private void EndGame(string message)
    {
        StopTimer();

        foreach (var c in Cells)
        {
            c.IsGameActive = false;
            c.Refresh();
        }

        if (Score > HighScore)
        {
            HighScore = Score;
            SaveHighScore();
        }

        MessageBox.Show($"{message}\nScore: {Score}\nBest: {HighScore}\nTime: {Time}s");
    }

    private (int rows, int cols, int mines) GetConfig()
    {
        return SelectedDifficulty switch
        {
            Difficulty.Easy => (8, 8, 8),
            Difficulty.Medium => (10, 10, 15),
            Difficulty.Hard => (16, 16, 30),
            _ => (10, 10, 15)
        };
    }
}