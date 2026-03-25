namespace ProjectOS.Pages.Wpf.Models;

/// <summary>
/// Representa a entrada da análise.
/// É o objeto que entra na cadeia de responsabilidade.
/// </summary>
public class ProjectRequest
{
    public string ClientName { get; set; } = string.Empty;
    public string Objective { get; set; } = string.Empty;
    public string SystemType { get; set; } = string.Empty;
    public int UserCount { get; set; }
    public int DeadlineDays { get; set; }
    public bool RequiresDatabase { get; set; }
    public bool RequiresIntegration { get; set; }
    public bool ScopeMutable { get; set; }
    public string Notes { get; set; } = string.Empty;
}
