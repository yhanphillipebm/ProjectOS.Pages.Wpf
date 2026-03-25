using ProjectOS.Pages.Wpf.Models;

namespace ProjectOS.Pages.Wpf.Handlers;

/// <summary>
/// Quarto elo da corrente.
/// Converte horas estimadas em valor financeiro.
/// </summary>
public class BudgetHandler : AnalysisHandlerBase
{
    private const decimal HourValue = 80m;

    public override void Handle(ProjectRequest request, AnalysisResult result)
    {
        var basePrice = (decimal)result.EstimatedHours * HourValue;

        if (request.ScopeMutable)
            basePrice *= 1.10m; // margem extra para mudanças

        result.FinalPrice = decimal.Round(basePrice, 2);

        AddLog(result, "Orçamento", $"Preço final calculado em R$ {result.FinalPrice:N2}.");
        base.Handle(request, result);
    }
}
