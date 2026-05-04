using System.Windows;
using LibraryManagementSystem.WPF.ViewModels;

namespace LibraryManagementSystem.WPF;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }
}
