using ProjectOS.Pages.Wpf.Factories;
using ProjectOS.Pages.Wpf.Models;

namespace ProjectOS.Pages.Wpf.Services;

/// <summary>
/// Fachada simples para a interface chamar.
/// A tela não precisa conhecer a criação da cadeia nem o detalhe interno dos handlers.
/// </summary>
public class ProjectAnalysisFacade
{
    public AnalysisResult Execute(ProjectRequest request)
    {
        var result = new AnalysisResult();
        var chain = HandlerFactory.CreateChain();
        chain.Handle(request, result);
        return result;
    }
}
