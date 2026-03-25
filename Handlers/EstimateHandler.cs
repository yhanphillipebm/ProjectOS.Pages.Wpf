using ProjectOS.Pages.Wpf.Models;

namespace ProjectOS.Pages.Wpf.Handlers;

/// <summary>
/// Segundo elo da corrente.
/// Estima a quantidade de horas com base em regras simples e fáceis de explicar.
/// </summary>
public class EstimateHandler : AnalysisHandlerBase
{
    public override void Handle(ProjectRequest request, AnalysisResult result)
    {
        double hours = 8; // base mínima para um projeto pequeno

        if (request.RequiresDatabase)
            hours += 10;

        if (request.RequiresIntegration)
            hours += 12;

        if (request.ScopeMutable)
            hours += 8;

        if (request.UserCount > 10)
            hours += 4;

        if (request.UserCount > 50)
            hours += 6;

        result.EstimatedHours = hours;

        AddLog(result, "Estimativa", $"Horas estimadas definidas em {hours}h.");
        base.Handle(request, result);
    }
}
