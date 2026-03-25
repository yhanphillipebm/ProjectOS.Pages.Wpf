using System;

namespace ProjectOS.Pages.Wpf.Models;

/// <summary>
/// Modelo simples para exibir os registros salvos na página de histórico.
/// </summary>
public class SavedAnalysisItem
{
    public long Id { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string Objective { get; set; } = string.Empty;
    public string Methodology { get; set; } = string.Empty;
    public double EstimatedHours { get; set; }
    public decimal FinalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}
