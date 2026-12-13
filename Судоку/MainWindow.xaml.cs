using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Linq;

namespace Судоку
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FillBackgroundGrid(BackgroundGrid);

            this.Loaded += MainWindow_Loaded;
        }
        public static void FillBackgroundGrid(UniformGrid grid)
        {
            grid.Children.Clear();
            var brush = new SolidColorBrush(Color.FromRgb(98, 0, 238));
            int[,] solvedGrid = GenerateFullSolvedGrid();

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    var border = new Border
                    {
                        BorderThickness = new Thickness(0, 0, c % 3 == 2 && c != 8 ? 1.5 : 0.5, r % 3 == 2 && r != 8 ? 1.5 : 0.5),
                        BorderBrush = brush
                    };
                    if ((r + c) % 3 != 0)
                    {
                        border.Child = new TextBlock
                        {
                            Text = solvedGrid[r, c].ToString(),
                            FontSize = 28,
                            FontWeight = FontWeights.Bold,
                            Foreground = brush,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center
                        };
                    }
                    grid.Children.Add(border);
                }
            }
        }
        private static int[,] GenerateFullSolvedGrid()
        {
            var grid = new int[9, 9];
            SolveBackgroundGrid(grid);
            return grid;
        }
        private static bool SolveBackgroundGrid(int[,] grid)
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
                            if (IsValidBackground(grid, r, c, num))
                            {
                                grid[r, c] = num;
                                if (SolveBackgroundGrid(grid)) return true;
                                grid[r, c] = 0;
                            }
                        }
                        return false;
                    }
                }
            }
            return true;
        }
        private static bool IsValidBackground(int[,] grid, int r, int c, int num)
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
            return true;
        }
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            MenuPanel.Opacity = 0;
            MenuPanel.RenderTransform = new TranslateTransform(0, 40);
            var fadeInMenu = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(600));
            var slideUpMenu = new DoubleAnimation(40, 0, TimeSpan.FromMilliseconds(600))
            {
                EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut }
            };
            MenuPanel.BeginAnimation(OpacityProperty, fadeInMenu);
            MenuPanel.RenderTransform.BeginAnimation(TranslateTransform.YProperty, slideUpMenu);

            BackgroundGrid.Opacity = 0;
            var fadeInBg = new DoubleAnimation(0, 0.1, TimeSpan.FromMilliseconds(1000));
            BackgroundGrid.BeginAnimation(OpacityProperty, fadeInBg);
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            var modeWindow = new ModeWindow();
            this.Hide();
            modeWindow.ShowDialog();
            this.Show();
        }

        private void Tutorial_Click(object sender, RoutedEventArgs e)
        {
            var tutorialWindow = new TutorialWindow { Owner = this };
            tutorialWindow.ShowDialog();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow { Owner = this };
            settingsWindow.ShowDialog();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            var aboutWindow = new AboutWindow { Owner = this };
            aboutWindow.ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}