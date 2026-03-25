using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using ProjectOS.Pages.Wpf.Commands;
using ProjectOS.Pages.Wpf.Data;
using ProjectOS.Pages.Wpf.Models;
using ProjectOS.Pages.Wpf.Services;

namespace ProjectOS.Pages.Wpf.ViewModels;

/// <summary>
/// ViewModel principal da página de análise.
/// Aqui ficam:
/// - os campos da entrada;
/// - a execução da cadeia;
/// - a exibição dos resultados;
/// - o salvamento no banco.
/// </summary>
public class AnalysisViewModel : BaseViewModel
{
    private readonly ProjectAnalysisFacade _facade;
    private readonly ProjectRepositoryService _repository;
    private AnalysisResult? _currentResult;

    public AnalysisViewModel()
    {
        _facade = new ProjectAnalysisFacade();
        _repository = new ProjectRepositoryService();

        AnalyzeCommand = new RelayCommand(Analyze);
        SaveCommand = new RelayCommand(Save, () => _currentResult is not null && _currentResult.IsValid);

        ExecutionLogs = new ObservableCollection<ExecutionLogItem>();
    }

    // ========= Campos de entrada =========
    private string _clientName = string.Empty;
    public string ClientName
    {
        get => _clientName;
        set { _clientName = value; OnPropertyChanged(); }
    }

    private string _objective = string.Empty;
    public string Objective
    {
        get => _objective;
        set { _objective = value; OnPropertyChanged(); }
    }

    private string _systemType = "Sistema Desktop";
    public string SystemType
    {
        get => _systemType;
        set { _systemType = value; OnPropertyChanged(); }
    }

    private int _userCount;
    public int UserCount
    {
        get => _userCount;
        set { _userCount = value; OnPropertyChanged(); }
    }

    private int _deadlineDays;
    public int DeadlineDays
    {
        get => _deadlineDays;
        set { _deadlineDays = value; OnPropertyChanged(); }
    }

    private bool _requiresDatabase;
    public bool RequiresDatabase
    {
        get => _requiresDatabase;
        set { _requiresDatabase = value; OnPropertyChanged(); }
    }

    private bool _requiresIntegration;
    public bool RequiresIntegration
    {
        get => _requiresIntegration;
        set { _requiresIntegration = value; OnPropertyChanged(); }
    }

    private bool _scopeMutable;
    public bool ScopeMutable
    {
        get => _scopeMutable;
        set { _scopeMutable = value; OnPropertyChanged(); }
    }

    private string _notes = string.Empty;
    public string Notes
    {
        get => _notes;
        set { _notes = value; OnPropertyChanged(); }
    }

    // ========= Saída da análise =========
    private string _validationMessage = string.Empty;
    public string ValidationMessage
    {
        get => _validationMessage;
        set { _validationMessage = value; OnPropertyChanged(); }
    }

    private double _estimatedHours;
    public double EstimatedHours
    {
        get => _estimatedHours;
        set { _estimatedHours = value; OnPropertyChanged(); }
    }

    private string _methodology = string.Empty;
    public string Methodology
    {
        get => _methodology;
        set { _methodology = value; OnPropertyChanged(); }
    }

    private decimal _finalPrice;
    public decimal FinalPrice
    {
        get => _finalPrice;
        set { _finalPrice = value; OnPropertyChanged(); }
    }

    private string _summary = string.Empty;
    public string Summary
    {
        get => _summary;
        set { _summary = value; OnPropertyChanged(); }
    }

    public ObservableCollection<ExecutionLogItem> ExecutionLogs { get; }

    // ========= Comandos =========
    public ICommand AnalyzeCommand { get; }
    public ICommand SaveCommand { get; }

    private ProjectRequest BuildRequest()
    {
        return new ProjectRequest
        {
            ClientName = ClientName,
            Objective = Objective,
            SystemType = SystemType,
            UserCount = UserCount,
            DeadlineDays = DeadlineDays,
            RequiresDatabase = RequiresDatabase,
            RequiresIntegration = RequiresIntegration,
            ScopeMutable = ScopeMutable,
            Notes = Notes
        };
    }

    private void Analyze()
    {
        var request = BuildRequest();
        _currentResult = _facade.Execute(request);

        ValidationMessage = _currentResult.ValidationMessage;
        EstimatedHours = _currentResult.EstimatedHours;
        Methodology = _currentResult.Methodology;
        FinalPrice = _currentResult.FinalPrice;
        Summary = _currentResult.Summary;

        ExecutionLogs.Clear();
        foreach (var log in _currentResult.ExecutionLogs)
        {
            ExecutionLogs.Add(log);
        }

        CommandManager.InvalidateRequerySuggested();
    }

    private void Save()
    {
        if (_currentResult is null)
        {
            MessageBox.Show("Primeiro execute a análise.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var request = BuildRequest();
        _repository.Save(request, _currentResult);

        MessageBox.Show("Análise salva com sucesso no SQLite.", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
