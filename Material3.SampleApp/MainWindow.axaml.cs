using Avalonia.Controls;
using Avalonia.Styling;

namespace Material3.SampleApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
        }

        private void IconToggleButton_Click(
            object? sender,
            Avalonia.Interactivity.RoutedEventArgs e
        )
        {
            App.Current.RequestedThemeVariant =
                App.Current.RequestedThemeVariant == ThemeVariant.Light
                    ? ThemeVariant.Dark
                    : ThemeVariant.Light;
        }
    }
}
