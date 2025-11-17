using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Threading.Tasks;
using Windows.UI;
using Windows.UI.Composition;

namespace HiWinUI
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
        }

        private async void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameInput.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                await ShowErrorDialog("Please enter your name");
                return;
            }

            await ShowGreetingDialog(name);
        }

        private async Task ShowGreetingDialog(string name)
        {
            var dialog = new ContentDialog()
            {
                Title = "Hello!",
                Content = CreateConfettiContent(name),
                CloseButtonText = "Close",
                XamlRoot = this.Content.XamlRoot
            };

            await dialog.ShowAsync();
            return;
        }

        private StackPanel CreateConfettiContent(string name)
        {
            var content = new StackPanel()
            {
                Spacing = 20,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var greeting = new TextBlock()
            {
                Text = $"Hello, {name}! 🎉",
                FontSize = 20,
                FontWeight = new Windows.UI.Text.FontWeight() { Weight = 600 }, // 600 is SemiBold
                Margin = new Thickness(0, 10, 0, 0)
            };

            var confettiCanvas = CreateConfettiAnimation();

            content.Children.Add(greeting);
            content.Children.Add(confettiCanvas);

            return content;
        }

        private Canvas CreateConfettiAnimation()
        {
            var canvas = new Canvas()
            {
                Width = 300,
                Height = 200,
                Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Color.FromArgb(0, 0, 0, 0))
            };

            Random random = new Random();
            Color[] colors = new Color[]
            {
                Color.FromArgb(255, 255, 107, 107),    // Red
                Color.FromArgb(255, 66, 165, 245),     // Blue
                Color.FromArgb(255, 76, 175, 80),      // Green
                Color.FromArgb(255, 255, 193, 7),      // Yellow
                Color.FromArgb(255, 156, 39, 176)      // Purple
            };

            for (int i = 0; i < 30; i++)
            {
                var confetti = new Rectangle()
                {
                    Width = random.Next(5, 15),
                    Height = random.Next(5, 15),
                    Fill = new Microsoft.UI.Xaml.Media.SolidColorBrush(colors[random.Next(colors.Length)])
                };

                double startX = random.NextDouble() * 300;
                double startY = -20;

                Canvas.SetLeft(confetti, startX);
                Canvas.SetTop(confetti, startY);

                canvas.Children.Add(confetti);

                AnimateConfetti(confetti, startX, random);
            }

            return canvas;
        }

        private void AnimateConfetti(Rectangle confetti, double startX, Random random)
        {
            var storyboard = new Storyboard();

            // Vertical animation (falling)
            var verticalAnimation = new DoubleAnimation()
            {
                From = -20,
                To = 200,
                Duration = new Duration(TimeSpan.FromSeconds(random.Next(2, 4))),
                EasingFunction = null
            };
            Storyboard.SetTarget(verticalAnimation, confetti);
            Storyboard.SetTargetProperty(verticalAnimation, "(Canvas.Top)");
            storyboard.Children.Add(verticalAnimation);

            // Horizontal animation (slight drift)
            var horizontalAnimation = new DoubleAnimation()
            {
                From = startX,
                To = startX + random.Next(-50, 50),
                Duration = new Duration(TimeSpan.FromSeconds(random.Next(2, 4))),
                EasingFunction = null
            };
            Storyboard.SetTarget(horizontalAnimation, confetti);
            Storyboard.SetTargetProperty(horizontalAnimation, "(Canvas.Left)");
            storyboard.Children.Add(horizontalAnimation);

            storyboard.Begin();
        }

        private async Task ShowErrorDialog(string message)
        {
            var dialog = new ContentDialog()
            {
                Title = "Input Required",
                Content = new TextBlock() { Text = message },
                CloseButtonText = "OK",
                XamlRoot = this.Content.XamlRoot
            };

            await dialog.ShowAsync();
        }
    }
}
