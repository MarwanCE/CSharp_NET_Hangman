using HangmanGame.Data;
using Microsoft.AspNetCore.Mvc;

namespace HangmanGame.Controllers;

public class HomeController : Controller
{
    private readonly IWordRepository _repository;

    public HomeController(IWordRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _repository.GetCategoriesAsync();
        return View(categories);
    }
}