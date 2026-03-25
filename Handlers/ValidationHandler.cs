using ProjectOS.Pages.Wpf.Models;

namespace ProjectOS.Pages.Wpf.Handlers;

/// <summary>
/// Primeiro elo da corrente.
/// Valida se a requisição possui os dados mínimos para seguir análise.
/// </summary>
public class ValidationHandler : AnalysisHandlerBase
{
    public override void Handle(ProjectRequest request, AnalysisResult result)
    {
        if (string.IsNullOrWhiteSpace(request.ClientName) ||
            string.IsNullOrWhiteSpace(request.Objective) ||
            string.IsNullOrWhiteSpace(request.SystemType))
        {
            result.IsValid = false;
            result.ValidationMessage = "Preencha Cliente, Objetivo e Tipo do sistema.";
            AddLog(result, "Validação", "A requisição foi interrompida por falta de dados obrigatórios.");
            return;
        }

        result.IsValid = true;
        result.ValidationMessage = "Cadastro validado com sucesso.";
        AddLog(result, "Validação", "Os dados mínimos foram informados. A análise continuará.");
        base.Handle(request, result);
    }
}
