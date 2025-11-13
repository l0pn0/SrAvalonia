using Avalonia.Controls;

namespace SrAvalonia
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }



        private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            mainControl.Content = new MaterialsPage();
        }

        private void Button_Click_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            mainControl.Content = new SuppliersPage();
        }

        private void Button_Click_3(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            mainControl.Content = new Cal();
        }
    }
}