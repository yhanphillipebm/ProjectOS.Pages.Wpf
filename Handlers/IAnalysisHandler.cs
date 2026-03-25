using ProjectOS.Pages.Wpf.Models;

namespace ProjectOS.Pages.Wpf.Handlers;

/// <summary>
/// Contrato da cadeia de responsabilidade.
/// Todo handler precisa saber:
/// 1) qual é o próximo handler;
/// 2) como processar a requisição.
/// </summary>
public interface IAnalysisHandler
{
    IAnalysisHandler SetNext(IAnalysisHandler next);
    void Handle(ProjectRequest request, AnalysisResult result);
}
