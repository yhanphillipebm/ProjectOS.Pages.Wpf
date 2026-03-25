using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;
using ProjectOS.Pages.Wpf.Models;

namespace ProjectOS.Pages.Wpf.Data;

/// <summary>
/// Serviço responsável por persistir os resultados da análise no SQLite.
/// </summary>
public class ProjectRepositoryService
{
    private readonly string _connectionString;

    public ProjectRepositoryService()
    {
        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "projectos_pages.db");
        _connectionString = $"Data Source={dbPath}";
        InitializeDatabase();
    }

    public string ConnectionString => _connectionString;

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
CREATE TABLE IF NOT EXISTS Budgets (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientName TEXT NOT NULL,
    Objective TEXT NOT NULL,
    SystemType TEXT NOT NULL,
    EstimatedHours REAL NOT NULL,
    Methodology TEXT NOT NULL,
    FinalPrice REAL NOT NULL,
    Summary TEXT NOT NULL,
    CreatedAt TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS BudgetLogs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    BudgetId INTEGER NOT NULL,
    Step TEXT NOT NULL,
    Message TEXT NOT NULL,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (BudgetId) REFERENCES Budgets(Id)
);";
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Salva o resultado da análise e todos os logs da corrente.
    /// </summary>
    public void Save(ProjectRequest request, AnalysisResult result)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();

        var insertBudget = connection.CreateCommand();
        insertBudget.Transaction = transaction;
        insertBudget.CommandText = @"
INSERT INTO Budgets
(
    ClientName,
    Objective,
    SystemType,
    EstimatedHours,
    Methodology,
    FinalPrice,
    Summary,
    CreatedAt
)
VALUES
(
    $clientName,
    $objective,
    $systemType,
    $estimatedHours,
    $methodology,
    $finalPrice,
    $summary,
    $createdAt
);
SELECT last_insert_rowid();";

        insertBudget.Parameters.AddWithValue("$clientName", request.ClientName);
        insertBudget.Parameters.AddWithValue("$objective", request.Objective);
        insertBudget.Parameters.AddWithValue("$systemType", request.SystemType);
        insertBudget.Parameters.AddWithValue("$estimatedHours", result.EstimatedHours);
        insertBudget.Parameters.AddWithValue("$methodology", result.Methodology);
        insertBudget.Parameters.AddWithValue("$finalPrice", result.FinalPrice);
        insertBudget.Parameters.AddWithValue("$summary", result.Summary);
        insertBudget.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("s", CultureInfo.InvariantCulture));

        var budgetId = (long)(insertBudget.ExecuteScalar() ?? 0L);

        foreach (var log in result.ExecutionLogs)
        {
            var insertLog = connection.CreateCommand();
            insertLog.Transaction = transaction;
            insertLog.CommandText = @"
INSERT INTO BudgetLogs (BudgetId, Step, Message, CreatedAt)
VALUES ($budgetId, $step, $message, $createdAt);";
            insertLog.Parameters.AddWithValue("$budgetId", budgetId);
            insertLog.Parameters.AddWithValue("$step", log.Step);
            insertLog.Parameters.AddWithValue("$message", log.Message);
            insertLog.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("s", CultureInfo.InvariantCulture));
            insertLog.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    /// <summary>
    /// Lista os registros salvos para a página de histórico.
    /// </summary>
    public List<SavedAnalysisItem> GetAll()
    {
        var items = new List<SavedAnalysisItem>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
SELECT
    Id,
    ClientName,
    Objective,
    Methodology,
    EstimatedHours,
    FinalPrice,
    CreatedAt
FROM Budgets
ORDER BY Id DESC;";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new SavedAnalysisItem
            {
                Id = reader.GetInt64(0),
                ClientName = reader.GetString(1),
                Objective = reader.GetString(2),
                Methodology = reader.GetString(3),
                EstimatedHours = reader.GetDouble(4),
                FinalPrice = Convert.ToDecimal(reader.GetDouble(5)),
                CreatedAt = DateTime.TryParse(reader.GetString(6), out var createdAt)
                    ? createdAt
                    : DateTime.MinValue
            });
        }

        return items;
    }
}
