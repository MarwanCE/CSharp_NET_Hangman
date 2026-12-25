namespace HangmanGame.Game;

public class GameState
{
    public int WordId { get; set; }
    public string Word { get; set; } = "";
    public string GuessedLetters { get; set; } = "";
    public int WrongGuesses { get; set; }

    public string Category { get; set; } = "";
    public byte Difficulty { get; set; }
}