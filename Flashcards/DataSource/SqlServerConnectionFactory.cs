using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Flashcards.DataSource;

public class SqlServerConnectionFactory(ILogger<SqlServerConnectionFactory> _logger, string _connectionString)
{
    public IDbConnection CreateConnection()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public void InitializeDatabase()
    {
        _logger.LogInformation("Initializing database");
        CreateStacksTable();
        CreateFlashCardsTable();
        _logger.LogInformation("Database initialized successfully");
    }
    
    private void CreateStacksTable()
    {
        try
        {
            _logger.LogInformation("Creating stacks table");
            using var connection = CreateConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"IF NOT EXISTS (
                SELECT 1 FROM sys.tables WHERE name = 'stacks'
                )
                BEGIN
                    CREATE TABLE stacks (
                        id INT IDENTITY(1,1) PRIMARY KEY,
                        name NVARCHAR(255) UNIQUE NOT NULL
                    );
                END;
                ";
            command.ExecuteNonQuery();
            _logger.LogInformation("Created stacks table");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to create stacks table: {ex.Message} ");
            throw;
        }
    }

    private void CreateFlashCardsTable()
    {
        try
        {
            _logger.LogInformation("Creating flash cards table");
            using var connection = CreateConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"IF NOT EXISTS (
                SELECT 1 FROM sys.tables WHERE name = 'flashcards'
            )
            BEGIN
                CREATE TABLE flashcards (
                    id INT IDENTITY(1,1) PRIMARY KEY,
                    stackId INT NOT NULL,
                    body NVARCHAR(MAX) NOT NULL,
                    title NVARCHAR(255) NOT NULL,
                    CONSTRAINT FK_Flashcards_Stacks FOREIGN KEY (stackId) REFERENCES stacks (id)
                );
            END;";
            command.ExecuteNonQuery();
            _logger.LogInformation("Created flash cards table");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to create flash cards table: {ex.Message} ");
            throw;
        }
    }
}