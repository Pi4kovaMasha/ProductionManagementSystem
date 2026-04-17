using System.Windows;
using ProductionManagementSystem.ViewModels;

namespace ProductionManagementSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
