# ProjectOS Pages WPF

Aplicação desktop em C# com WPF desenvolvida para demonstrar o padrão de projeto **Chain of Responsibility** em um cenário de análise de demandas de software.

## Objetivo
Receber uma solicitação de projeto, percorrer uma cadeia de análise composta por handlers especializados e apresentar:
- validação da solicitação;
- estimativa inicial;
- metodologia sugerida;
- orçamento base;
- decisão final;
- histórico salvo em SQLite.

## Stack técnica
- C#
- WPF
- MVVM
- SQLite
- Chain of Responsibility

## Estrutura principal
- `Handlers/` → cadeia de responsabilidade
- `Factories/` → montagem da cadeia
- `Services/` → fachada de execução
- `ViewModels/` → lógica da interface
- `Views/Pages/` → páginas da aplicação
- `Data/` → persistência SQLite
- `docs/` → apoio para GitHub e apresentação

## Como abrir
1. Abrir `ProjectOS.Pages.Wpf.sln` no Visual Studio.
2. Restaurar os pacotes NuGet.
3. Executar o projeto.

## Apoio para entrega
- `docs/01_ORDEM_DOS_COMMITS.md`
- `docs/02_GIT_NO_VISUAL_STUDIO.md`
- `docs/03_ROTEIRO_APRESENTACAO.md`
