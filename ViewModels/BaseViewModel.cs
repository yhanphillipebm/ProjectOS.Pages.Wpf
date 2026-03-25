using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ProjectOS.Pages.Wpf.ViewModels;

/// <summary>
/// Classe base de ViewModel para suportar atualização da interface.
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
