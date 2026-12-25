using HangmanGame.Models;

namespace HangmanGame.Data;

public class MockWordRepository : IWordRepository
{
    public Task<List<string>> GetCategoriesAsync()
    {
        List<string> categories = new() { "Animals" };
        return Task.FromResult(categories);
    }

    public Task<Word?> GetRandomWordAsync(string category, byte difficulty)
    {
        Word? word = null;

        if (category == "Animals")
        {
            word = new Word { Id = 1, Category = "Animals", Text = "CAT", Difficulty = difficulty };
        }

        return Task.FromResult(word);
    }

    public Task SaveSessionAsync(GameSession session)
    {
        return Task.CompletedTask;
    }
}