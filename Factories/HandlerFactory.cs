using ProjectOS.Pages.Wpf.Handlers;

namespace ProjectOS.Pages.Wpf.Factories;

/// <summary>
/// Fábrica responsável por criar a cadeia completa.
/// Aqui fica muito claro para o professor a ordem exata da corrente.
/// </summary>
public static class HandlerFactory
{
    public static IAnalysisHandler CreateChain()
    {
        var validation = new ValidationHandler();
        var estimate = new EstimateHandler();
        var methodology = new MethodologyHandler();
        var budget = new BudgetHandler();
        var finalDecision = new FinalDecisionHandler();

        validation
            .SetNext(estimate)
            .SetNext(methodology)
            .SetNext(budget)
            .SetNext(finalDecision);

        return validation;
    }
}
