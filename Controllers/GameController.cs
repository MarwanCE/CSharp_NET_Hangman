using System.Text.Json;
using HangmanGame.Data;
using HangmanGame.Game;
using HangmanGame.Models;
using Microsoft.AspNetCore.Mvc;

namespace HangmanGame.Controllers;

public class GameController : Controller
{
    private readonly IWordRepository _repository;

    public GameController(IWordRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> Start(string category, byte difficulty)
    {
        var word = await _repository.GetRandomWordAsync(category, difficulty);
        if (word == null)
        {
            TempData["Message"] = "No word found.";
            return RedirectToAction("Index", "Home");
        }

        Save(new GameState
        {
            WordId = word.Id,
            Word = word.Text.ToUpper(),
            Category = category,
            Difficulty = difficulty
        });
        return RedirectToAction("Play");
    }

    public IActionResult Play()
    {
        var state = Load();
        if (state == null) return RedirectToAction("Index", "Home");
        return View(state);
    }

    [HttpPost]
    public async Task<IActionResult> Guess(char letter)
    {
        var state = Load();
        if (state == null) return RedirectToAction("Index", "Home");

        if (HangmanEngine.Guess(state, letter))
        {
            Save(state);

            if (HangmanEngine.IsWon(state) || HangmanEngine.IsLost(state))
            {
                await _repository.SaveSessionAsync(new GameSession
                {
                    WordId = state.WordId,
                    WrongGuesses = state.WrongGuesses,
                    Won = HangmanEngine.IsWon(state),
                    PlayedAt = DateTime.Now
                });
            }
        }
        return RedirectToAction("Play");
    }

    private void Save(GameState state) =>
        HttpContext.Session.SetString("game", JsonSerializer.Serialize(state));

    private GameState? Load()
    {
        var json = HttpContext.Session.GetString("game");
        return json == null ? null : JsonSerializer.Deserialize<GameState>(json);
    }
}