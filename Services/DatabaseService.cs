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
        _connectionString = $"Data Source=finance.db";
        InitializeDatabase();
    }

    void InitializeDatabase()
    {
        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        SqliteCommand? command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Categories (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE,
                Name TEXT NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS Accounts (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE,
                CategoryId INTEGER NOT NULL REFERENCES Categories(Id),
                Name TEXT NOT NULL,
                Balance REAL NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Transactions (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE,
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
        command.CommandText = @"SELECT T.Id, T.AccountId, T.Date, T.Amount, T.Description, A.Name
                                FROM Transactions T
                                JOIN Accounts A ON A.Id = T.AccountId
                                ORDER BY T.Id DESC";

        using SqliteDataReader? reader = command.ExecuteReader();
        while (reader.Read())
        {
            transactions.Add(new Transaction
            {
                Id = reader.GetInt32(0),
                AccountId = reader.GetInt32(1),
                Date = reader.GetString(2),
                Amount = reader.GetDecimal(3),
                Description = reader.IsDBNull(4) ? null : reader.GetString(4),
                AccountName = reader.GetString(5)
            });
        }

        return transactions;
    }

    public List<Category> GetAllCategories()
    {
        List<Category> categories = [];

        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        SqliteCommand? command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Categories ORDER BY Id";
        
        using SqliteDataReader? reader = command.ExecuteReader();
        while (reader.Read())
        {
            categories.Add(new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return categories;
    }

    public List<Account> GetAllAccounts()
    {
        List<Account> accounts = [];

        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        SqliteCommand? command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Accounts ORDER BY Id";
        
        using SqliteDataReader? reader = command.ExecuteReader();
        while (reader.Read())
        {
            accounts.Add(new Account
            {
                Id = reader.GetInt32(0),
                CategoryId = reader.GetInt32(1),
                Name = reader.GetString(2),
                Balance = reader.GetDecimal(3)
            });
        }

        return accounts;
    }

    public void AddTransaction(Transaction transaction)
    {
        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        using SqliteTransaction dbTransaction = connection.BeginTransaction();

        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = dbTransaction;
        command.CommandText = "INSERT INTO Transactions (AccountId, Date, Amount, Description) VALUES ($accountId, $date, $amount, $description)";
        command.Parameters.AddWithValue("$accountId", transaction.AccountId);
        command.Parameters.AddWithValue("$date", transaction.Date);
        command.Parameters.AddWithValue("$amount", transaction.Amount);
        command.Parameters.AddWithValue("$description", transaction.Description);

        command.ExecuteNonQuery();

        using SqliteCommand updateBalanceCommand = connection.CreateCommand();
        updateBalanceCommand.Transaction = dbTransaction;
        updateBalanceCommand.CommandText = "UPDATE Accounts SET Balance = Balance + $amount WHERE Id = $accountId";
        updateBalanceCommand.Parameters.AddWithValue("$amount", transaction.Amount);
        updateBalanceCommand.Parameters.AddWithValue("$accountId", transaction.AccountId);

        if (updateBalanceCommand.ExecuteNonQuery() != 1)
            throw new InvalidOperationException($"Account with ID {transaction.AccountId} was not found.");

        dbTransaction.Commit();
    }

    public void AddCategory(Category category)
    {
        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        SqliteCommand? command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Categories (Name) VALUES ($name)";
        command.Parameters.AddWithValue("$name", category.Name);

        command.ExecuteNonQuery();
    }

    public void AddAccount(Account account)
    {
        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        SqliteCommand? command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Accounts (CategoryId, Name, Balance) VALUES ($categoryId, $name, $balance)";
        command.Parameters.AddWithValue("$categoryId", account.CategoryId);
        command.Parameters.AddWithValue("$name", account.Name);
        command.Parameters.AddWithValue("$balance", account.Balance);

        command.ExecuteNonQuery();
    }

    public void DeleteTransaction(int id)
    {
        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        
        using SqliteTransaction dbTransaction = connection.BeginTransaction();

        int accountId;
        decimal amount;

        using (SqliteCommand selectCommand = connection.CreateCommand())
        {
            selectCommand.Transaction = dbTransaction;
            selectCommand.CommandText = "SELECT AccountId, Amount FROM Transactions WHERE Id = $id";
            selectCommand.Parameters.AddWithValue("$id", id);

            using SqliteDataReader reader = selectCommand.ExecuteReader();
            if (!reader.Read())
            {
                dbTransaction.Commit();
                return;
            }

            accountId = reader.GetInt32(0);
            amount = reader.GetDecimal(1);
        }

        using SqliteCommand deleteCommand = connection.CreateCommand();
        deleteCommand.Transaction = dbTransaction;
        deleteCommand.CommandText = "DELETE FROM Transactions WHERE Id = $id";
        deleteCommand.Parameters.AddWithValue("$id", id);
        deleteCommand.ExecuteNonQuery();

        using SqliteCommand updateBalanceCommand = connection.CreateCommand();
        updateBalanceCommand.Transaction = dbTransaction;
        updateBalanceCommand.CommandText = "UPDATE Accounts SET Balance = Balance - $amount WHERE Id = $accountId";
        updateBalanceCommand.Parameters.AddWithValue("$amount", amount);
        updateBalanceCommand.Parameters.AddWithValue("$accountId", accountId);

        if (updateBalanceCommand.ExecuteNonQuery() != 1)
            throw new InvalidOperationException($"Account with ID {accountId} was not found.");

        dbTransaction.Commit();
    }

    public void DeleteCategory(int id)
    {
        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        using SqliteTransaction dbTransaction = connection.BeginTransaction();

        using SqliteCommand deleteTransactionsCommand = connection.CreateCommand();
        deleteTransactionsCommand.Transaction = dbTransaction;
        deleteTransactionsCommand.CommandText = @"DELETE FROM Transactions WHERE AccountId IN (SELECT Id FROM Accounts WHERE CategoryId = $id)";
        deleteTransactionsCommand.Parameters.AddWithValue("$id", id);
        deleteTransactionsCommand.ExecuteNonQuery();

        using SqliteCommand deleteAccountsCommand = connection.CreateCommand();
        deleteAccountsCommand.Transaction = dbTransaction;
        deleteAccountsCommand.CommandText = "DELETE FROM Accounts WHERE CategoryId = $id";
        deleteAccountsCommand.Parameters.AddWithValue("$id", id);
        deleteAccountsCommand.ExecuteNonQuery();

        using SqliteCommand deleteCategoryCommand = connection.CreateCommand();
        deleteCategoryCommand.Transaction = dbTransaction;
        deleteCategoryCommand.CommandText = "DELETE FROM Categories WHERE Id = $id";
        deleteCategoryCommand.Parameters.AddWithValue("$id", id);
        deleteCategoryCommand.ExecuteNonQuery();

        dbTransaction.Commit();
    }

    public void DeleteAccount(int id)
    {
        using SqliteConnection connection = new(_connectionString);

        connection.Open();
        using SqliteTransaction dbTransaction = connection.BeginTransaction();

        using SqliteCommand deleteTransactionsCommand = connection.CreateCommand();
        deleteTransactionsCommand.Transaction = dbTransaction;
        deleteTransactionsCommand.CommandText = "DELETE FROM Transactions WHERE AccountId = $id";
        deleteTransactionsCommand.Parameters.AddWithValue("$id", id);
        deleteTransactionsCommand.ExecuteNonQuery();

        using SqliteCommand deleteAccountCommand = connection.CreateCommand();
        deleteAccountCommand.Transaction = dbTransaction;
        deleteAccountCommand.CommandText = "DELETE FROM Accounts WHERE Id = $id";
        deleteAccountCommand.Parameters.AddWithValue("$id", id);
        deleteAccountCommand.ExecuteNonQuery();

        dbTransaction.Commit();
    }
}