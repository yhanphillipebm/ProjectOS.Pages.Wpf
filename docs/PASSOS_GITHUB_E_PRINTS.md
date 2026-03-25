# Passos para GitHub e prints

## 1. Criar repositório
No GitHub, criar um repositório vazio com o nome:
`ProjectOS.Pages.Wpf`

## 2. Inicializar Git no projeto
No terminal, dentro da pasta do projeto:

```bash
git init
git add .
git commit -m "feat: criar estrutura inicial WPF com páginas"
```

## 3. Commits sugeridos
```bash
git add .
git commit -m "feat: implementar models e viewmodels principais"

git add .
git commit -m "feat: adicionar cadeia de responsabilidade"

git add .
git commit -m "feat: adicionar SQLite e página de histórico"

git add .
git commit -m "docs: adicionar explicação do padrão e guia de apresentação"
```

## 4. Conectar ao GitHub
```bash
git branch -M main
git remote add origin URL_DO_SEU_REPOSITORIO
git push -u origin main
```

## 5. Prints que você deve tirar
1. **Tela principal** com a AnalysisPage aberta.
2. **Cadastro preenchido** antes de clicar em analisar.
3. **Resultado e logs da cadeia** após a análise.
4. **HistoryPage** com registros salvos.
5. **AboutPatternPage** explicando os arquivos.
6. **Solution Explorer** mostrando as pastas.
7. **GitHub** mostrando os commits.

## 6. Onde usar os prints
- no relatório;
- no roteiro da apresentação;
- no ZIP final da entrega.
