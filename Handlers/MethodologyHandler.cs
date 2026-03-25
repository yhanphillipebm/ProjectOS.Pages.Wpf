using ProjectOS.Pages.Wpf.Models;

namespace ProjectOS.Pages.Wpf.Handlers;

/// <summary>
/// Terceiro elo da corrente.
/// Sugere uma metodologia de desenvolvimento de acordo com o contexto da demanda.
/// </summary>
public class MethodologyHandler : AnalysisHandlerBase
{
    public override void Handle(ProjectRequest request, AnalysisResult result)
    {
        if (request.ScopeMutable)
        {
            result.Methodology = "Scrum";
            AddLog(result, "Metodologia", "Escopo mutável detectado. Metodologia sugerida: Scrum.");
        }
        else if (request.RequiresIntegration && request.RequiresDatabase)
        {
            result.Methodology = "RUP";
            AddLog(result, "Metodologia", "Projeto com integração e banco. Metodologia sugerida: RUP.");
        }
        else
        {
            result.Methodology = "Lean";
            AddLog(result, "Metodologia", "Projeto mais enxuto. Metodologia sugerida: Lean.");
        }

        base.Handle(request, result);
    }
}
