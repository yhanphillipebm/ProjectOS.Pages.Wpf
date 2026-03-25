using ProjectOS.Pages.Wpf.Models;

namespace ProjectOS.Pages.Wpf.Handlers;

/// <summary>
/// Classe base da cadeia.
/// Ela guarda a referência do próximo handler e encaminha a execução.
/// </summary>
public abstract class AnalysisHandlerBase : IAnalysisHandler
{
    private IAnalysisHandler? _next;

    public IAnalysisHandler SetNext(IAnalysisHandler next)
    {
        _next = next;
        return next;
    }

    public virtual void Handle(ProjectRequest request, AnalysisResult result)
    {
        _next?.Handle(request, result);
    }

    /// <summary>
    /// Método auxiliar para registrar logs da execução.
    /// </summary>
    protected static void AddLog(AnalysisResult result, string step, string message)
    {
        result.ExecutionLogs.Add(new ExecutionLogItem
        {
            Step = step,
            Message = message
        });
    }
}
