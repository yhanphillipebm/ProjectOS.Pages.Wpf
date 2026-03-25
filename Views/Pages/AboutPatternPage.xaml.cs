using System.Windows.Controls;
using ProjectOS.Pages.Wpf.ViewModels;

namespace ProjectOS.Pages.Wpf.Views.Pages;

/// <summary>
/// Página de apoio para a apresentação.
/// Mostra, em português, o que é o Chain e o papel de cada arquivo principal.
/// </summary>
public partial class AboutPatternPage : Page
{
    public AboutPatternPage()
    {
        InitializeComponent();
        DataContext = new AboutPatternViewModel();
    }
}
