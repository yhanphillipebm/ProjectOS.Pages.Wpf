using System.Windows.Controls;
using ProjectOS.Pages.Wpf.ViewModels;

namespace ProjectOS.Pages.Wpf.Views.Pages;

/// <summary>
/// Página de histórico.
/// </summary>
public partial class HistoryPage : Page
{
    public HistoryPage()
    {
        InitializeComponent();
        DataContext = new HistoryViewModel();
    }
}
