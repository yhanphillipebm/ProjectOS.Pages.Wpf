using System.Collections.Generic;

namespace ProjectOS.Pages.Wpf.Models;

/// <summary>
/// Representa a saída consolidada da análise.
/// Esse objeto vai sendo preenchido pelos handlers da cadeia.
/// </summary>
public class AnalysisResult
{
    public bool IsValid { get; set; }
    public string ValidationMessage { get; set; } = string.Empty;
    public double EstimatedHours { get; set; }
    public string Methodology { get; set; } = string.Empty;
    public decimal FinalPrice { get; set; }
    public string Summary { get; set; } = string.Empty;

    public List<ExecutionLogItem> ExecutionLogs { get; set; } = new();
}
