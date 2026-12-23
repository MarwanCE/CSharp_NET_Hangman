using HangmanGame.Models;

namespace HangmanGame.Data;

public interface IWordRepository
{
    Task<List<string>> GetCategoriesAsync();
    Task<Word?> GetRandomWordAsync(string category, byte difficulty);
    Task SaveSessionAsync(GameSession session);
}
