using Game.Interfaces;

namespace Game.Services
{
    internal class FeedbackGenerator : IFeedbackGenerator
    {
        public string GenerateFeedback(string guess, string word)
        {
            if (string.IsNullOrEmpty(guess))
                throw new ArgumentException("Guess cannot be null or empty.", nameof(guess));
            if (string.IsNullOrEmpty(word))
                throw new ArgumentException("Word cannot be null or empty.", nameof(word));
            if (guess.Length != word.Length)
                throw new ArgumentException("Guess and word must have the same length.", nameof(guess));

            try
            {
                char[] feedback = new char[guess.Length * 2];
                string tempWord = word;
                
                for (int i = 0; i < guess.Length; i++)
                {
                    feedback[i * 2 + 1] = ' ';
                    if (guess[i] == word[i])
                    {
                        feedback[i * 2] = 'G';
                        tempWord = tempWord.Remove(i, 1).Insert(i, "_");
                    }
                    else
                    {
                        feedback[i * 2] = 'X';
                    }
                }
                
                for (int i = 0; i < guess.Length; i++)
                {
                    if (feedback[i * 2] == 'X' && tempWord.Contains(guess[i]))
                    {
                        feedback[i * 2] = 'Y';
                    }
                }
                
                string upperGuess = guess.ToUpper();
                string formattedGuess = "";
                for (int i = 0; i < upperGuess.Length; i++)
                {
                    formattedGuess += upperGuess[i] + " ";
                }
                
                return formattedGuess + "\n" + new string(feedback);
            }
            catch (Exception ex) when (!(ex is ArgumentException))
            {
                throw new Exception("Error generating feedback for guess.", ex);
            }
        }
    }
}