using System.Windows;
using CoursePoursuiteGenerator.Presentation.ViewModels;

namespace CoursePoursuiteGenerator.Presentation.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
