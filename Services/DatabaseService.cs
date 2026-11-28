using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using FinanceTracker.Models;

namespace FinanceTracker.Services;

public class DatabaseService
{
    readonly string _connectionString;

    public DatabaseService()
    {
        string? dbPath = Path.Combine(AppContext.BaseDirectory, "finance.db");
        _connectionString = $"Data Source={dbPath}";

        InitializeDatabase();
    }

    void InitializeDatabase()
    {
        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        SqliteCommand? command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Categories (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Accounts (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CategoryId INTEGER NOT NULL REFERENCES Categories(Id),
                Name TEXT NOT NULL,
                Balance REAL NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Transactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                AccountId INTEGER NOT NULL REFERENCES Accounts(Id),
                Date TEXT NOT NULL,
                Amount REAL NOT NULL,
                Description TEXT
            );";

        command.ExecuteNonQuery();
    }

    public List<Transaction> GetAllTransactions()
    {
        List<Transaction>? transactions = [];

        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        SqliteCommand? command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Transactions ORDER BY Id DESC";

        using SqliteDataReader? reader = command.ExecuteReader();
        while (reader.Read())
        {
            transactions.Add(new Transaction
            {
                Id = reader.GetInt32(0),
                AccountId = reader.GetInt32(1),
                Date = reader.GetString(2),
                Amount = reader.GetDecimal(3),
                Description = reader.IsDBNull(4) ? null : reader.GetString(4)
            });
        }

        return transactions;
    }

    public void AddTransaction(Transaction transaction)
    {
        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        SqliteCommand? command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Transactions (AccountId, Date, Amount, Description) VALUES ($accountId, $date, $amount, $description)";
        command.Parameters.AddWithValue("$accountId", transaction.AccountId);
        command.Parameters.AddWithValue("$date", transaction.Date);
        command.Parameters.AddWithValue("$amount", transaction.Amount);
        command.Parameters.AddWithValue("$description", transaction.Description);

        command.ExecuteNonQuery();
    }

    public void DeleteTransaction(int id)
    {
        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        SqliteCommand? command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Transactions WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        
        command.ExecuteNonQuery();
    }
}