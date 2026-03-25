using ProjectOS.Pages.Wpf.Models;

namespace ProjectOS.Pages.Wpf.Handlers;

/// <summary>
/// Último elo da corrente.
/// Consolida o resumo final para exibição na tela e no histórico.
/// </summary>
public class FinalDecisionHandler : AnalysisHandlerBase
{
    public override void Handle(ProjectRequest request, AnalysisResult result)
    {
        result.Summary =
            $"Projeto para {request.ClientName}. " +
            $"Tipo: {request.SystemType}. " +
            $"Metodologia sugerida: {result.Methodology}. " +
            $"Horas estimadas: {result.EstimatedHours}h. " +
            $"Preço base: R$ {result.FinalPrice:N2}.";

        AddLog(result, "Decisão final", "A análise foi concluída e o resumo foi consolidado.");
        base.Handle(request, result);
    }
}
