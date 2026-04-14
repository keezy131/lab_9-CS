// Views/MainWindow.xaml.cs
using System.Windows;
using PhoneBookWpf.ViewModels;

namespace PhoneBookWpf.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Устанавливаем DataContext – экземпляр MainViewModel.
            DataContext = new MainViewModel();
        }
    }
}