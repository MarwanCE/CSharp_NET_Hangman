namespace HangmanGame.Game;

public static class HangmanEngine
{
    public static bool IsLost(GameState state) => state.WrongGuesses >= 6;

    public static bool IsWon(GameState state)
    {
        foreach (char c in state.Word)
        {
            if (!state.GuessedLetters.Contains(c)) return false;
        }
        return true;
    }

    public static bool Guess(GameState state, char letter)
    {
        letter = char.ToUpper(letter);

        if (IsWon(state) || IsLost(state) || state.GuessedLetters.Contains(letter))
            return false;

        state.GuessedLetters += letter;
        if (!state.Word.Contains(letter)) state.WrongGuesses++;
        return true;
    }
}