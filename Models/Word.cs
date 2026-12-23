namespace HangmanGame.Models;

public class Word
{
    public int Id { get; set; }
    public string Category { get; set; } = "";
    public string Text { get; set; } = "";
    public byte Difficulty { get; set; }
}
