# Hangman (ASP.NET Core MVC, .NET 10, SQL Server)

Menu, game, win/loss, replay. No accounts, leaderboard or API.
Run with `dotnet run`, then open http://localhost:5080

## Structure and split

| File                                                                                                    | Owner  | Role                           |
| ------------------------------------------------------------------------------------------------------- | ------ | ------------------------------ |
| .gitignore, HangmanGame.csproj, Program.cs, README.md, appsettings.json, Properties/launchSettings.json | Shared | Setup                          |
| Models/Word.cs, Models/GameSession.cs                                                                   | Shared | Shared data (already written)  |
| Data/IWordRepository.cs                                                                                 | Shared | Contract (already written)     |
| Data/MockWordRepository.cs                                                                              | A      | Fake words to work without SQL |
| Data/GameRepository.cs                                                                                  | B      | SQL Server access              |
| Database/init.sql                                                                                       | B      | Database, tables, words        |
| appsettings.Development.json.example                                                                    | B      | Connection string example      |
| Game/GameState.cs, Game/HangmanEngine.cs                                                                | A      | Game rules                     |
| Controllers/HomeController.cs, Controllers/GameController.cs                                            | A      | Menu and game                  |
| Views/\_ViewStart, \_ViewImports, Shared/\_Layout                                                       | A      | Page setup                     |
| Views/Home/Index, Views/Game/Play                                                                       | A      | Menu and game screens          |
| wwwroot/css/site.css, wwwroot/js/game.js                                                                | A      | Style and keyboard             |

## Contract (already written; change only if both agree)

Namespaces follow folders: HangmanGame.Models, HangmanGame.Data, HangmanGame.Game, HangmanGame.Controllers.

**Word**: `int Id`, `string Category`, `string Text`, `byte Difficulty`

**GameSession**: `int Id`, `int WordId`, `int WrongGuesses`, `bool Won`, `DateTime PlayedAt`

**IWordRepository**

| Method                                                             | Expected behaviour                          |
| ------------------------------------------------------------------ | ------------------------------------------- |
| `Task<List<string>> GetCategoriesAsync()`                          | Each category once. Empty list, never null. |
| `Task<Word?> GetRandomWordAsync(string category, byte difficulty)` | Random match, or null if none.              |
| `Task SaveSessionAsync(GameSession session)`                       | Called once, when a game is won or lost.    |

Rules: difficulty 1 = easy, 2 = medium, 3 = hard. Words use A-Z only (no spaces or accents),
letter case is ignored. A player loses at 6 wrong guesses.

**Database HangmanDb** (column names match the models)

- Words: Id INT IDENTITY PK, Category NVARCHAR(50), Text NVARCHAR(50), Difficulty TINYINT
- GameSessions: Id INT IDENTITY PK, WordId INT FK, WrongGuesses INT, Won BIT, PlayedAt DATETIME2

## Program.cs

- A: AddControllersWithViews, AddDistributedMemoryCache, AddSession, UseStaticFiles,
  UseRouting, UseSession, MapControllerRoute (default: Home/Index)
- A: register IWordRepository as MockWordRepository
- B, at merge: change that registration to GameRepository

## Student A tasks

1. MockWordRepository, then GameState and HangmanEngine.
2. Controllers and views: menu (category, difficulty), masked word, letter buttons,
   SVG gallows with 6 parts, win/loss message, replay.
3. Keep the game state in the session as JSON. Show a message if no word is found.

## Student B tasks

1. init.sql with several categories, each with words of difficulty 1, 2 and 3.
2. GameRepository using Microsoft.Data.SqlClient with SQL parameters.
3. Connection string name: `HangmanDb`. Put yours in appsettings.Development.json
   (never pushed) and copy its shape, without private data, into the .example file.
4. Test alone with a temporary local registration in Program.cs (do not push it).

## Git

Pull before you push. Merge at the end of the first half-day, not only the last night.
Tip: create your method stubs with `throw new NotImplementedException();` first.
