# Explicação da cadeia de responsabilidade

## Objetivo
Este documento ajuda a explicar ao instrutor, de forma clara, onde a cadeia está no projeto, qual é a ordem dos handlers e o que cada arquivo faz.

## Ordem da cadeia
1. `ValidationHandler`
2. `EstimateHandler`
3. `MethodologyHandler`
4. `BudgetHandler`
5. `FinalDecisionHandler`

## Papel de cada arquivo

### `Handlers/IAnalysisHandler.cs`
Contrato da cadeia. Todo handler precisa saber:
- quem é o próximo elo;
- como processar a solicitação.

### `Handlers/AnalysisHandlerBase.cs`
Classe base que guarda a referência do próximo handler e evita repetição de código.

### `Handlers/ValidationHandler.cs`
Primeiro elo. Valida os dados mínimos da solicitação.

### `Handlers/EstimateHandler.cs`
Segundo elo. Calcula as horas estimadas do projeto com base em regras simples.

### `Handlers/MethodologyHandler.cs`
Terceiro elo. Sugere uma metodologia conforme o contexto da demanda.

### `Handlers/BudgetHandler.cs`
Quarto elo. Converte horas estimadas em valor financeiro.

### `Handlers/FinalDecisionHandler.cs`
Último elo. Consolida o resumo final e encerra a corrente.

### `Factories/HandlerFactory.cs`
Arquivo mais importante para mostrar a ordem da cadeia. É nele que os handlers são criados e ligados uns aos outros.

### `Services/ProjectAnalysisFacade.cs`
Ponto único de entrada da análise. A interface chama a Facade, e a Facade chama a cadeia.

### `ViewModels/AnalysisViewModel.cs`
Recebe os dados da interface, monta o request e envia para a Facade.

### `Data/ProjectRepositoryService.cs`
Salva no SQLite o resultado da análise e os logs da cadeia.

## Como explicar na apresentação
A solicitação entra pela `AnalysisPage`, passa pelo `AnalysisViewModel`, chega na `ProjectAnalysisFacade`, a `HandlerFactory` monta a corrente e cada handler executa a sua parte. O resultado e os logs aparecem na tela e podem ser salvos no SQLite.
