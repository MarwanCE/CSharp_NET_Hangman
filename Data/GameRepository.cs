using System.Data;
using HangmanGame.Models;
using Microsoft.Data.SqlClient;

namespace HangmanGame.Data;

public class GameRepository : IWordRepository
{
    private readonly string _connectionString;

    public GameRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("HangmanDb")
            ?? throw new InvalidOperationException("Connection string 'HangmanDb' is missing.");
    }

    public async Task<List<string>> GetCategoriesAsync()
    {
        const string sql = "SELECT DISTINCT Category FROM dbo.Words ORDER BY Category;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var categories = new List<string>();
        while (await reader.ReadAsync())
        {
            categories.Add(reader.GetString(0));
        }
        return categories;
    }

    public async Task<Word?> GetRandomWordAsync(string category, byte difficulty)
    {
        const string sql = """
            SELECT TOP (1) Id, Category, [Text], Difficulty
            FROM dbo.Words
            WHERE Category = @Category AND Difficulty = @Difficulty
            ORDER BY NEWID();
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = category;
        command.Parameters.Add("@Difficulty", SqlDbType.TinyInt).Value = difficulty;
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new Word
        {
            Id = reader.GetInt32(0),
            Category = reader.GetString(1),
            Text = reader.GetString(2),
            Difficulty = reader.GetByte(3)
        };
    }

    public async Task SaveSessionAsync(GameSession session)
    {
        const string sql = """
            INSERT INTO dbo.GameSessions (WordId, WrongGuesses, Won, PlayedAt)
            VALUES (@WordId, @WrongGuesses, @Won, @PlayedAt);
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@WordId", SqlDbType.Int).Value = session.WordId;
        command.Parameters.Add("@WrongGuesses", SqlDbType.Int).Value = session.WrongGuesses;
        command.Parameters.Add("@Won", SqlDbType.Bit).Value = session.Won;
        command.Parameters.Add("@PlayedAt", SqlDbType.DateTime2).Value = session.PlayedAt;
        await command.ExecuteNonQueryAsync();
    }
}
