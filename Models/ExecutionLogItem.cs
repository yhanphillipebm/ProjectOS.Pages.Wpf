namespace ProjectOS.Pages.Wpf.Models;

/// <summary>
/// Item de log para mostrar, em português, o que cada etapa da cadeia fez.
/// </summary>
public class ExecutionLogItem
{
    public string Step { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
