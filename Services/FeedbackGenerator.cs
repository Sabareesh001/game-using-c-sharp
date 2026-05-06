using Game.Interfaces;

namespace Game.Services
{
    internal class FeedbackGenerator : IFeedbackGenerator
    {
        public string GenerateFeedback(string guess, string word)
        {
            char[] feedback = new char[guess.Length*2];
            string tempWord = word;
            for (int i = 0; i < guess.Length; i++)
            {
                feedback[i*2 + 1] = ' ';
                if (guess[i] == word[i])
                {
                    feedback[i*2] = 'G';
                    tempWord = tempWord.Remove(i, 1).Insert(i, "_");
                }
                else
                {
                    feedback[i*2] = 'X';
                }
            }
            for(int i = 0; i < guess.Length; i++)
            {
                if (feedback[i*2] == 'X' && tempWord.Contains(guess[i]))
                {
                    feedback[i*2] = 'Y';
                }
            }
            guess = guess.ToUpper();
            string newGuess = "";
            for(int i = 0; i < guess.Length; i++)
            {
                newGuess += guess[i] + " ";
            }
            return new string(newGuess+"\n"+new string(feedback));
        }
    }
}