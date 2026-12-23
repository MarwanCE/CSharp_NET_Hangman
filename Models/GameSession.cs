namespace HangmanGame.Models;

public class GameSession
{
    public int Id { get; set; }
    public int WordId { get; set; }
    public int WrongGuesses { get; set; }
    public bool Won { get; set; }
    public DateTime PlayedAt { get; set; }
}
