using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectOS.Pages.Wpf.Commands;
using ProjectOS.Pages.Wpf.Data;
using ProjectOS.Pages.Wpf.Models;

namespace ProjectOS.Pages.Wpf.ViewModels;

/// <summary>
/// ViewModel da página de histórico.
/// </summary>
public class HistoryViewModel : BaseViewModel
{
    private readonly ProjectRepositoryService _repository;

    public HistoryViewModel()
    {
        _repository = new ProjectRepositoryService();
        LoadCommand = new RelayCommand(Load);
        Items = new ObservableCollection<SavedAnalysisItem>();
        Load();
    }

    public ObservableCollection<SavedAnalysisItem> Items { get; }

    public ICommand LoadCommand { get; }

    private void Load()
    {
        Items.Clear();

        foreach (var item in _repository.GetAll())
        {
            Items.Add(item);
        }
    }
}
