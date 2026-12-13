using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Text;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Судоку;

public class SudokuCell : Border
{
    public int Row { get; set; }
    public int Col { get; set; }
    public TextBlock TextElement { get; set; }

    public SudokuCell()
    {
        TextElement = new TextBlock
        {
            FontSize = 22,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        this.Child = TextElement;
        this.Background = Brushes.Transparent;
    }
}

public partial class GameWindow : Window
{
    private DispatcherTimer particleTimer;
    private System.Collections.Generic.List<Particle> particles = new();
    private Random rnd = new Random();
    int[,] puzzle = new int[9, 9];
    int[,] board = new int[9, 9];
    int[,] solution = new int[9, 9];
    SudokuCell[,] cells = new SudokuCell[9, 9];
    int selRow = 0, selCol = 0;
    int errorCount = 0;
    int maxErrors = 3;
    bool isGameOver = false;
    int currentHoles = 45;
    bool isDiagonal = false;
    DispatcherTimer timer;
    int timeLeft = 300;

    public GameWindow(int holes, bool diagonalMode)
    {
        InitializeComponent();
        currentHoles = holes;
        isDiagonal = diagonalMode;
        Loaded += (s, e) =>
        {
            GameCard.Opacity = 0;
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(400));
            GameCard.BeginAnimation(OpacityProperty, fadeIn);
        };
        string levelName = holes switch
        {
            35 => "Лёгкий",
            45 => "Средний",
            52 => "Сложный",
            _ => "Судоку"
        };
        DifficultyLabel.Text = isDiagonal ? $"Диагональное ({levelName})" : $"Классическое ({levelName})";

        StartNewGame();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e) => this.Focus();
    private void Back_Click(object sender, RoutedEventArgs e) => this.Close();

    void StartNewGame()
    {
        if (timer != null) timer.Stop();
        if (particleTimer != null) particleTimer.Stop();
        if (timer != null) timer.Stop();

        errorCount = 0;
        isGameOver = false;
        GameOverOverlay.Visibility = Visibility.Collapsed;
        DebugText.Text = "Генерация поля...";

        if (GameSettings.IsErrorsEnabled)
        {
            maxErrors = GameSettings.MaxAllowedErrors;
            ErrorText.Visibility = Visibility.Visible;
            ErrorText.Text = $"Ошибки: 0 / {maxErrors}";
        }
        else
        {
            ErrorText.Visibility = Visibility.Collapsed;
        }

        solution = GenerateSolution();
        board = (int[,])solution.Clone();
        RemoveDigits(currentHoles);
        puzzle = (int[,])board.Clone();

        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (board[r, c] == 0) { selRow = r; selCol = c; goto Done; }
    Done:

        DrawBoard();
        DebugText.Text = "Игра начата!";


        if (GameSettings.IsTimerEnabled)
        {
            timeLeft = GameSettings.CustomTimeInMinutes * 60;
            TimerText.Visibility = Visibility.Visible;
            StartTimer();
        }
        else
        {
            TimerText.Visibility = Visibility.Collapsed;
        }
        if (GameSettings.IsADHDModeEnabled)
        {
            StartParticles();
        }
        else
        {
            ParticleCanvas.Children.Clear();
            particles.Clear();
        }
    }

    private void StartTimer()
    {
        if (timer != null) timer.Stop();

        UpdateTimerDisplay();
        timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += Timer_Tick;
        timer.Start();
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        if (isGameOver) return;

        timeLeft--;
        UpdateTimerDisplay();

        if (timeLeft <= 0)
        {
            timer.Stop();
            EndGame(false, "Время вышло! Вы не успели решить судоку.");
        }
    }

    private void UpdateTimerDisplay()
    {
        int minutes = timeLeft / 60;
        int seconds = timeLeft % 60;
        TimerText.Text = $"Время: {minutes:00}:{seconds:00}";

        if (timeLeft <= 60)
            TimerText.Foreground = new SolidColorBrush(Color.FromRgb(179, 38, 30));
        else
            TimerText.Foreground = new SolidColorBrush(Color.FromRgb(98, 0, 238));
    }

    int[,] GenerateSolution()
    {
        var grid = new int[9, 9];
        SolveSudoku(grid);
        return grid;
    }

    void RemoveDigits(int count)
    {
        var rnd = new Random();
        int removed = 0;
        while (removed < count)
        {
            int r = rnd.Next(9), c = rnd.Next(9);
            if (board[r, c] == 0) continue;
                int backup = board[r, c];
                board[r, c] = 0;
            if (CountSolutions((int[,])board.Clone()) != 1)
                board[r, c] = backup;
            else
                removed++;
        }
    }

    int CountSolutions(int[,] grid)
    {
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (grid[r, c] == 0)
                {
                    int count = 0;
                    for (int num = 1; num <= 9; num++)
                    {
                        if (IsValid(grid, r, c, num))
                        {
                            grid[r, c] = num;
                            count += CountSolutions(grid);
                            grid[r, c] = 0;
                            if (count >= 2) return count;
                        }
                    }
                    return count;
                }
            }
        }
        return 1;
    }

    bool SolveSudoku(int[,] grid)
    {
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (grid[r, c] == 0)
                {
                    var nums = Enumerable.Range(1, 9).OrderBy(x => Guid.NewGuid()).ToArray();
                    foreach (int num in nums)
                    {
                        if (IsValid(grid, r, c, num))
                        {
                            grid[r, c] = num;
                            if (SolveSudoku(grid)) return true;
                            grid[r, c] = 0;
                        }
                    }
                    return false;
                }
            }
        }
        return true;
    }

    bool IsValid(int[,] grid, int r, int c, int num)
    {
        for (int i = 0; i < 9; i++)
        {
            if (grid[r, i] == num || grid[i, c] == num) return false;
        }
        int startRow = r / 3 * 3;
        int startCol = c / 3 * 3;
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (grid[startRow + i, startCol + j] == num) return false;
        if (isDiagonal)
        {
            if (r == c)
            {
                for (int i = 0; i < 9; i++)
                    if (i != r && grid[i, i] == num) return false;
            }
            if (r + c == 8)
            {
                for (int i = 0; i < 9; i++)
                    if (i != r && grid[i, 8 - i] == num) return false;
            }
        }
        return true;
    }

    void DrawBoard()
    {
        Board.Children.Clear();
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                var cell = new SudokuCell
                {
                    Row = r,
                    Col = c,
                    BorderThickness = new Thickness(0, 0, c % 3 == 2 && c != 8 ? 2 : 1, r % 3 == 2 && r != 8 ? 2 : 1),
                    BorderBrush = Brushes.Gray
                };

                cell.MouseLeftButtonUp += (s, e) =>
                {
                    if (isGameOver) return;
                    var clickedCell = (SudokuCell)s;
                    selRow = clickedCell.Row;
                    selCol = clickedCell.Col;

                    Keyboard.Focus(this);
                    DebugText.Text = $"Выбрано: {selRow},{selCol}";
                    UpdateVisuals();
                };

                cells[r, c] = cell;
                Board.Children.Add(cell);
            }
        }
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        int selVal = board[selRow, selCol];

        var bgColor = (SolidColorBrush)FindResource("MaterialDesignPaper");
        var primaryColor = (SolidColorBrush)FindResource("MaterialDesign.Brush.Primary");
        var dividerColor = (SolidColorBrush)FindResource("MaterialDesignDivider");

        var selectedColor = new SolidColorBrush(primaryColor.Color) { Opacity = 0.4 };
        var peerColor = new SolidColorBrush(dividerColor.Color) { Opacity = 0.3 };
        var sameColor = new SolidColorBrush(primaryColor.Color) { Opacity = 0.2 };

        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                var cell = cells[r, c];

                cell.TextElement.Text = board[r, c] == 0 ? "" : board[r, c].ToString();
                cell.TextElement.FontWeight = puzzle[r, c] != 0 ? FontWeights.Bold : FontWeights.Normal;
                cell.TextElement.Foreground = puzzle[r, c] != 0 ? (SolidColorBrush)FindResource("MaterialDesignBody") : primaryColor;

                cell.Background = bgColor;
                cell.BorderBrush = dividerColor;

                bool isSameBlock = r / 3 == selRow / 3 && c / 3 == selCol / 3;

                if (r == selRow && c == selCol)
                    cell.Background = selectedColor;
                else if (r == selRow || c == selCol || isSameBlock)
                    cell.Background = peerColor;

                else if (GameSettings.IsHighlightEnabled && selVal != 0 && board[r, c] == selVal)
                    cell.Background = sameColor;
            }
        }
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (isGameOver) return;

        if ((e.Key >= Key.D1 && e.Key <= Key.D9) || (e.Key >= Key.NumPad1 && e.Key <= Key.NumPad9))
        {
            if (puzzle[selRow, selCol] != 0)
            {
                DebugText.Text = $"Тут изначальная {puzzle[selRow, selCol]}!";
                return;
            }

            int num = (e.Key >= Key.D1 && e.Key <= Key.D9) ? e.Key - Key.D0 : e.Key - Key.NumPad0;
            board[selRow, selCol] = num;

            if (IsConflict(selRow, selCol, num))
            {
                if (GameSettings.IsErrorsEnabled)
                {
                    errorCount++;
                    ErrorText.Text = $"Ошибки: {errorCount} / {maxErrors}";
                    cells[selRow, selCol].Background = new SolidColorBrush(Color.FromRgb(249, 222, 220));

                    if (errorCount >= maxErrors)
                    {
                        EndGame(false, $"Вы допустили {maxErrors} ошибок.");
                        return;
                    }
                }
                else
                {
                    board[selRow, selCol] = 0;
                    cells[selRow, selCol].Background = new SolidColorBrush(Color.FromRgb(249, 222, 220));
                    DebugText.Text = "Так нельзя!";
                    return;
                }
            }
            else
            {
                DebugText.Text = $"Введено {num} в {selRow},{selCol}";
                UpdateVisuals();
                if (CheckWin())
                {
                    if (timer != null) timer.Stop();
                    EndGame(true, "Вы успешно решили судоку!");
                }
            }
            e.Handled = true;
        }
        else if (e.Key == Key.Back || e.Key == Key.Delete || e.Key == Key.D0)
        {
            if (puzzle[selRow, selCol] == 0)
            {
                board[selRow, selCol] = 0;
                DebugText.Text = $"Стерто в {selRow},{selCol}";
                UpdateVisuals();
            }
            e.Handled = true;
        }
        else if (e.Key == Key.Up) { selRow = Math.Max(0, selRow - 1); UpdateVisuals(); e.Handled = true; }
        else if (e.Key == Key.Down) { selRow = Math.Min(8, selRow + 1); UpdateVisuals(); e.Handled = true; }
        else if (e.Key == Key.Left) { selCol = Math.Max(0, selCol - 1); UpdateVisuals(); e.Handled = true; }
        else if (e.Key == Key.Right) { selCol = Math.Min(8, selCol + 1); UpdateVisuals(); e.Handled = true; }
    }
    bool IsConflict(int r, int c, int val)
    {
        for (int i = 0; i < 9; i++)
        {
            if (i != c && board[r, i] == val) return true;
            if (i != r && board[i, c] == val) return true;
        }

        int startRow = r / 3 * 3, startCol = c / 3 * 3;
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if ((startRow + i != r || startCol + j != c) && board[startRow + i, startCol + j] == val)
                    return true;

        if (isDiagonal)
        {
            if (r == c)
            {
                for (int i = 0; i < 9; i++)
                    if (i != r && board[i, i] == val) return true;
            }
            if (r + c == 8)
            {
                for (int i = 0; i < 9; i++)
                    if (i != r && board[i, 8 - i] == val) return true;
            }
        }
        return false;
    }

    bool CheckWin()
    {
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (board[r, c] == 0 || IsConflict(r, c, board[r, c])) return false;
        return true;
    }

    void EndGame(bool isWin, string message)
    {
        isGameOver = true;
        GameOverOverlay.Visibility = Visibility.Visible;

        GameOverOverlay.Opacity = 0;
        var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
        GameOverOverlay.BeginAnimation(OpacityProperty, fadeIn);

        if (isWin)
        {
            ResultTitle.Text = "Победа!";
            ResultTitle.Foreground = new SolidColorBrush(Color.FromRgb(3, 218, 198));
            ResultSubtitle.Text = message;
        }
        else
        {
            ResultTitle.Text = "Поражение";
            ResultTitle.Foreground = new SolidColorBrush(Color.FromRgb(179, 38, 30));
            ResultSubtitle.Text = message;
        }
    }
    private void Restart_Click(object sender, RoutedEventArgs e) => StartNewGame();
    private void StartParticles()
    {
        ParticleCanvas.Children.Clear();
        particles.Clear();

        for (int i = 0; i < 15; i++)
        {
            Color color = Color.FromRgb(
                (byte)rnd.Next(100, 255),
                (byte)rnd.Next(100, 255),
                (byte)rnd.Next(100, 255));

            double radius = rnd.NextDouble() * 10 + 5;
            double x = rnd.Next(0, (int)(ParticleCanvas.ActualWidth > 0 ? ParticleCanvas.ActualWidth : 378));
            double y = rnd.Next(0, (int)(ParticleCanvas.ActualHeight > 0 ? ParticleCanvas.ActualHeight : 378));

            var p = new Particle(x, y, radius, color, rnd);
            particles.Add(p);
            ParticleCanvas.Children.Add(p.Shape);
        }

        particleTimer = new DispatcherTimer();
        particleTimer.Interval = TimeSpan.FromMilliseconds(16);
        particleTimer.Tick += ParticleTimer_Tick;
        particleTimer.Start();
    }

    private void ParticleTimer_Tick(object sender, EventArgs e)
    {
        double w = ParticleCanvas.ActualWidth > 0 ? ParticleCanvas.ActualWidth : 378;
        double h = ParticleCanvas.ActualHeight > 0 ? ParticleCanvas.ActualHeight : 378;

        foreach (var p in particles)
        {
            p.Update(w, h);
        }
    }
}