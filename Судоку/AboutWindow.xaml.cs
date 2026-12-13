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
    /// <summary>
    /// Логика взаимодействия для AboutWindow.xaml
    /// </summary>
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
            MainWindow.FillBackgroundGrid(BackgroundGrid);
            this.Loaded += (s, e) =>
            {
                ContentPanel.Opacity = 0;
                ContentPanel.RenderTransform = new TranslateTransform(0, 30);

                var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(400));
                var slideUp = new DoubleAnimation(30, 0, TimeSpan.FromMilliseconds(400))
                {
                    EasingFunction = new BackEase{ EasingMode = EasingMode.EaseOut }
                };

                ContentPanel.BeginAnimation(OpacityProperty, fadeIn);
                ContentPanel.RenderTransform.BeginAnimation(TranslateTransform.YProperty, slideUp);
            };
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
