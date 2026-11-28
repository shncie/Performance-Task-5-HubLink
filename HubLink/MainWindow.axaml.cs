using Avalonia.Controls;
using HubLink.ViewModels;

namespace HubLink;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}