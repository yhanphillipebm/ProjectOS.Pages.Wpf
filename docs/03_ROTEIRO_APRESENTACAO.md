# Roteiro rápido de apresentação

## 1. Objetivo do sistema
Apresentar uma aplicação WPF que analisa demandas de software usando o padrão Chain of Responsibility.

## 2. Onde está o padrão
Mostrar:
- `Handlers/IAnalysisHandler.cs`
- `Handlers/AnalysisHandlerBase.cs`
- `Factories/HandlerFactory.cs`

## 3. Como a cadeia funciona
Explicar que cada handler processa uma parte da análise e repassa para o próximo elo.

## 4. Demonstração funcional
Mostrar:
- `AnalysisPage`;
- resultado da análise;
- logs da cadeia;
- `HistoryPage` com dados salvos;
- `AboutPatternPage` com explicação do padrão.

## 5. GitHub
Abrir o repositório e mostrar os commits em ordem.
