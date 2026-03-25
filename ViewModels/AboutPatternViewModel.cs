namespace ProjectOS.Pages.Wpf.ViewModels;

/// <summary>
/// ViewModel da página “Sobre o padrão”.
/// Aqui deixamos uma explicação simples, em português, para facilitar a apresentação.
/// </summary>
public class AboutPatternViewModel : BaseViewModel
{
    public string Title => "Chain of Responsibility";

    public string Description =>
        "O padrão Chain of Responsibility permite processar uma solicitação por várias etapas independentes. " +
        "Cada etapa (handler) trata apenas uma responsabilidade e, depois, encaminha para a próxima.";

    public string FileExplanation =>
        "Arquivos principais da cadeia:\n" +
        "- IAnalysisHandler.cs: contrato da corrente.\n" +
        "- AnalysisHandlerBase.cs: classe base que guarda o próximo elo.\n" +
        "- ValidationHandler.cs: valida os dados mínimos.\n" +
        "- EstimateHandler.cs: calcula horas.\n" +
        "- MethodologyHandler.cs: sugere a metodologia.\n" +
        "- BudgetHandler.cs: calcula o preço.\n" +
        "- FinalDecisionHandler.cs: consolida o resultado.\n" +
        "- HandlerFactory.cs: monta a ordem da corrente.\n" +
        "- ProjectAnalysisFacade.cs: simplifica a chamada pela interface.";
}
