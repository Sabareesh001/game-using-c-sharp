using Game.Interfaces;

namespace Game.Services
{
    internal class GuessValidator : IGuessValidator
    {
        public bool ValidateGuess(string guess, string word)
        {
            if (string.IsNullOrEmpty(guess) || string.IsNullOrEmpty(word))
            {
                throw new ArgumentException("Guess and word cannot be null or empty.");   
            }
            if(guess.Length != word.Length)
            {
                throw new Exceptions.InvalidGuessException("Guess must be the same length as the word.");
            }
            if(guess.Any(c => !char.IsLetter(c)))
            {
                throw new Exceptions.InvalidGuessException("Guess must only contain letters.");
            }

            return guess.Equals(word);
        }
    }
}