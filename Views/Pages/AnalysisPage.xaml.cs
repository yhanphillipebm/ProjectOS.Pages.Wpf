using System.Windows.Controls;
using ProjectOS.Pages.Wpf.ViewModels;

namespace ProjectOS.Pages.Wpf.Views.Pages;

/// <summary>
/// Página principal do projeto.
/// Ela demonstra, de forma visual, a execução da cadeia de responsabilidade.
/// </summary>
public partial class AnalysisPage : Page
{
    public AnalysisPage()
    {
        InitializeComponent();
        DataContext = new AnalysisViewModel();
    }
}
