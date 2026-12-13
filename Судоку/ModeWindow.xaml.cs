using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Судоку
{
    /// <summary>
    /// Логика взаимодействия для ModeWindow.xaml
    /// </summary>
    public partial class ModeWindow : Window
    {
        private bool isDiagonalMode = false;

        public ModeWindow()
        {
            InitializeComponent();
            MainWindow.FillBackgroundGrid(BackgroundGrid);
        }

        private void SelectClassic_Click(object sender, RoutedEventArgs e)
        {
            isDiagonalMode = false;
            ModeTitle.Text = "Уровень сложности";
            ModePanel.Visibility = Visibility.Collapsed;
            DifficultyPanel.Visibility = Visibility.Visible;
        }

        private void SelectDiagonal_Click(object sender, RoutedEventArgs e)
        {
            isDiagonalMode = true;
            ModeTitle.Text = "Уровень сложности";
            ModePanel.Visibility = Visibility.Collapsed;
            DifficultyPanel.Visibility = Visibility.Visible;
        }

        private void StartGame(int holes)
        {
            var gameWindow = new GameWindow(holes, isDiagonalMode);
            this.Close(); // Закрываем окно выбора, чтобы вернуться в главное меню после игры
            gameWindow.ShowDialog();
        }

        private void StartEasy_Click(object sender, RoutedEventArgs e) => StartGame(35);
        private void StartMedium_Click(object sender, RoutedEventArgs e) => StartGame(45);
        private void StartHard_Click(object sender, RoutedEventArgs e) => StartGame(52);
    }
}
