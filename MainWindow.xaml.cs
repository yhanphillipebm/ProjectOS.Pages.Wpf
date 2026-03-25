using System.Windows;
using ProjectOS.Pages.Wpf.Views.Pages;

namespace ProjectOS.Pages.Wpf;

/// <summary>
/// Janela principal da aplicação.
/// Ela funciona como a “casca” do sistema e troca as páginas no Frame central.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MainFrame.Navigate(new AnalysisPage());
    }

    private void OpenAnalysisPage_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new AnalysisPage());
    }

    private void OpenHistoryPage_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new HistoryPage());
    }

    private void OpenAboutPage_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new AboutPatternPage());
    }
}
