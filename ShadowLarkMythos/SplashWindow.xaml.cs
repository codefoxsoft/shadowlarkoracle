using System.Windows;
using System.Windows.Media.Animation;

namespace ShadowLarkMythos
{
    public partial class SplashWindow : Window
    {
        public SplashWindow()
        {
            InitializeComponent();
        }

        public void UpdateStatus(string text)
        {
            SplashStatusText.Text = text;
        }

        public void FadeOutAndClose()
        {
            var fadeOut = new DoubleAnimation(1, 0, System.TimeSpan.FromMilliseconds(500));
            fadeOut.Completed += (s, e) => this.Close();
            this.BeginAnimation(UIElement.OpacityProperty, fadeOut);
        }
    }
}
