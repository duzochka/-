using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Судоку
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            MainWindow.FillBackgroundGrid(BackgroundGrid);
            ADHDCheck.IsChecked = GameSettings.IsADHDModeEnabled;

            TimerCheck.IsChecked = GameSettings.IsTimerEnabled;
            TimeTextBox.Text = GameSettings.CustomTimeInMinutes.ToString();

            ErrorsCheck.IsChecked = GameSettings.IsErrorsEnabled;
            ErrorsTextBox.Text = GameSettings.MaxAllowedErrors.ToString();
            HighlightCheck.IsChecked = GameSettings.IsHighlightEnabled;

            UpdateTimerState();
            UpdateErrorsState();

            this.Loaded += (s, e) =>
            {
                ContentPanel.Opacity = 0;
                ContentPanel.RenderTransform = new TranslateTransform(-50, 0);

                var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(400));
                var slideRight = new DoubleAnimation(-20, 0, TimeSpan.FromMilliseconds(1000))
                {
                    EasingFunction = new BackEase{ EasingMode = EasingMode.EaseOut }
                };

                ContentPanel.BeginAnimation(OpacityProperty, fadeIn);
                ContentPanel.RenderTransform.BeginAnimation(TranslateTransform.XProperty, slideRight);
            };
        }
        private void TimerCheck_Changed(object sender, RoutedEventArgs e) => UpdateTimerState();

        private void UpdateTimerState()
        {
            if (TimeTextBox != null)
                TimeTextBox.IsEnabled = TimerCheck.IsChecked == true;
        }
        private void ErrorsCheck_Changed(object sender, RoutedEventArgs e) => UpdateErrorsState();

        private void UpdateErrorsState()
        {
            if (ErrorsTextBox != null)
                ErrorsTextBox.IsEnabled = ErrorsCheck.IsChecked == true;
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            GameSettings.IsTimerEnabled = TimerCheck.IsChecked == true;
            if (int.TryParse(TimeTextBox.Text, out int minutes) && minutes > 0) GameSettings.CustomTimeInMinutes = minutes;

            GameSettings.IsErrorsEnabled = ErrorsCheck.IsChecked == true;
            if (int.TryParse(ErrorsTextBox.Text, out int maxErrors) && maxErrors > 0) GameSettings.MaxAllowedErrors = maxErrors;

            GameSettings.IsHighlightEnabled = HighlightCheck.IsChecked == true;

            GameSettings.IsADHDModeEnabled = ADHDCheck.IsChecked == true;

            this.Close();
        }
    }
}
