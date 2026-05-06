namespace Game.Interfaces
{
    public interface IGuessValidator
    {
        bool ValidateGuess(string guess, string word);
    }
}