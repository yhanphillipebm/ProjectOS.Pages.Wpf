# Ordem dos commits

A sequência abaixo organiza o projeto em etapas claras para publicação no GitHub.

## Commit 1
**Mensagem**
`chore: criar estrutura inicial do projeto WPF`

**Arquivos**
- `ProjectOS.Pages.Wpf.sln`
- `ProjectOS.Pages.Wpf.csproj`
- `App.xaml`
- `App.xaml.cs`
- `MainWindow.xaml`
- `MainWindow.xaml.cs`
- `.gitignore`
- `README.md`

## Commit 2
**Mensagem**
`feat: adicionar base MVVM e comandos da interface`

**Arquivos**
- `Commands/RelayCommand.cs`
- `ViewModels/BaseViewModel.cs`
- `ViewModels/MainViewModel.cs`
- `Services/NavigationService.cs`

## Commit 3
**Mensagem**
`feat: criar modelos da análise de projetos`

**Arquivos**
- `Models/ProjectRequest.cs`
- `Models/ExecutionLogItem.cs`
- `Models/AnalysisResult.cs`
- `Models/SavedAnalysisItem.cs`

## Commit 4
**Mensagem**
`feat: implementar contrato e classe base da cadeia de responsabilidade`

**Arquivos**
- `Handlers/IAnalysisHandler.cs`
- `Handlers/AnalysisHandlerBase.cs`

## Commit 5
**Mensagem**
`feat: adicionar handlers de validação, estimativa e metodologia`

**Arquivos**
- `Handlers/ValidationHandler.cs`
- `Handlers/EstimateHandler.cs`
- `Handlers/MethodologyHandler.cs`
- `Handlers/BudgetHandler.cs`
- `Handlers/FinalDecisionHandler.cs`

## Commit 6
**Mensagem**
`feat: montar a cadeia e encapsular a análise com factory e facade`

**Arquivos**
- `Factories/HandlerFactory.cs`
- `Services/ProjectAnalysisFacade.cs`

## Commit 7
**Mensagem**
`feat: criar página de análise com resultado e logs da cadeia`

**Arquivos**
- `ViewModels/AnalysisViewModel.cs`
- `Views/Pages/AnalysisPage.xaml`
- `Views/Pages/AnalysisPage.xaml.cs`

## Commit 8
**Mensagem**
`feat: adicionar persistência SQLite e página de histórico`

**Arquivos**
- `Data/ProjectRepositoryService.cs`
- `database/Script_SQLite.sql`
- `ViewModels/HistoryViewModel.cs`
- `Views/Pages/HistoryPage.xaml`
- `Views/Pages/HistoryPage.xaml.cs`

## Commit 9
**Mensagem**
`feat: adicionar página explicativa do padrão`

**Arquivos**
- `ViewModels/AboutPatternViewModel.cs`
- `Views/Pages/AboutPatternPage.xaml`
- `Views/Pages/AboutPatternPage.xaml.cs`

## Commit 10
**Mensagem**
`docs: adicionar material de apoio para GitHub e apresentação`

**Arquivos**
- `docs/README.md`
- `docs/EXPLICACAO_DA_CADEIA.md`
- `docs/PASSOS_GITHUB_E_PRINTS.md`
- `docs/roteiro-apresentacao.md`
- `docs/01_ORDEM_DOS_COMMITS.md`
- `docs/02_GIT_NO_VISUAL_STUDIO.md`
- `docs/03_ROTEIRO_APRESENTACAO.md`
