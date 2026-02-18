using Avalonia;
using Avalonia.Controls;

namespace WifiTab.Views {
    public partial class MainWindow : Window {
        public MainWindow() {
            InitializeComponent();

            PixelPoint bottomRight = Screens.Primary.Bounds.BottomRight;

            Position = bottomRight;
        }

        private void Window_Deactivated(object? sender, System.EventArgs e) {
            Hide();
        }
    }
}