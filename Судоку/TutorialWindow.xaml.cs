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
    public partial class TutorialWindow : Window
    {
        private readonly (string Title, string Text)[] slides = new[]
        {
            ("Азы судоку", "Судоку — весьма известная и популярная головоломка с числами. Цель игрока — заполнить сетку 9×9 цифрами так, чтобы в каждой строке, каждом столбце и каждом квадрате 3×3 были все цифры от 1 до 9 без повторов. Лаконично и просто."),
            ("Управление", "Щелкните по пустой клетке или используйте стрелки на клавиатуре, чтобы выбрать её. Затем нажмите цифру от 1 до 9 на клавиатуре, чтобы вписать её. Клавиша Backspace или Delete стирает цифру."),
            ("Изначальные числа", "Числа, которые уже есть в сетке, менять нельзя. Подобные своеобразные подсказки помогут вам найти недостающие цифры и решить головоломку."),
            ("Ошибки", "Если вы введете цифру, которая нарушает правила (например, две одинаковые цифры в одной строке), программа засчитает ошибку. В зависимости от настроек вы можете либо отключить их, либо ввести определённое количество."),
            ("Таймер", "При желании для дополнительного усложнения вы также можете включить таймер. Когда время на таймере истечёт, текущая игра будет окончена. В зависимости от настроек можно выбрать определённое в минутах время или же просто отключить."),
            ("Судоку X", "Помимо обычных правил судоку, в этом режиме добавляется еще одно: цифры также не должны повторяться на двух главных диагоналях поля. С одной стороны, это является ограничением, с другой - знание цифр на диагональных полях может упростить задачу.")
        };

        private int currentSlide = 0;

        public TutorialWindow()
        {
            InitializeComponent();
            MainWindow.FillBackgroundGrid(BackgroundGrid);
            UpdateSlide();
            this.Loaded += (s, e) =>
            {
                ContentPanel.Opacity = 0;
                ContentPanel.RenderTransform = new TranslateTransform(0, 30);

                var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(500));
                var slideUp = new DoubleAnimation(30, 0, TimeSpan.FromMilliseconds(500))
                {
                    EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut }
                };

                ContentPanel.BeginAnimation(OpacityProperty, fadeIn);
                ContentPanel.RenderTransform.BeginAnimation(TranslateTransform.YProperty, slideUp);
            };
        }

        private void UpdateSlide()
        {
            SlideTitle.Text = slides[currentSlide].Title;
            SlideText.Text = slides[currentSlide].Text;

            PrevButton.Visibility = currentSlide == 0 ? Visibility.Hidden : Visibility.Visible;

            if (currentSlide == slides.Length - 1)
            {
                NextButton.Content = "Понятно!";
                NextButton.Style = (Style)FindResource("RoundedPrimaryButton");
            }
            else
            {
                NextButton.Content = "Далее →";
            }
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (currentSlide < slides.Length - 1)
            {
                currentSlide++;
                UpdateSlide();
            }
            else
            {
                this.Close();
            }
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            if (currentSlide > 0)
            {
                currentSlide--;
                UpdateSlide();
            }
        }
    }
}
