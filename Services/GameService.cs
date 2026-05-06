using Game.Interfaces;
using Game.Exceptions;
namespace Game.Services
{
    internal class GameService : IGameService
    {
        public int Attempts { get; set; }
        public string Word { get; set; } = "";
        public HashSet<string> guesses = new();
        private readonly string[] _comments = ["Genius!","Excellent!","Great Job!","Good Work!","Nice try!","That was close!"];
        private readonly IWordProvider _wordProvider;
        private const int MAX_ATTEMPTS = 6;
        private readonly IFeedbackGenerator _feedbackGenerator;
        private readonly IGuessValidator _guessValidator;

        public GameService(IWordProvider wordProvider,IFeedbackGenerator feedbackGenerator,IGuessValidator guessValidator)
        {
            _wordProvider = wordProvider;
            _feedbackGenerator = feedbackGenerator;
            _guessValidator = guessValidator;
            Attempts = 0;
        }

        public void StartGame()
        {
            Word = _wordProvider.GetRandomWord();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Welcome to the Word Guessing Game!");
            Console.WriteLine($"Try to guess the word. You have {MAX_ATTEMPTS} attempts.");
            Console.ResetColor();
            while (Attempts < MAX_ATTEMPTS)
            {
                Console.Write("Enter your guess: ");
                string guess = Console.ReadLine() ?? "";
                string answer = Word.ToLower().Trim();
                string userGuess = guess.ToLower().Trim();
                bool isValidGuess;
                try{
                    isValidGuess = _guessValidator.ValidateGuess(userGuess, answer);
                }
                catch (InvalidGuessException ex)
                {
                    Console.WriteLine(ex.Message);
                    continue;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                    continue;
                }
                if (isValidGuess)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{_comments[Attempts]} You've guessed the word '{Word}' in {Attempts + 1} attempts!");
                    Console.ResetColor();
                    return;
                }
                else
                {
                    if(guesses.Contains(userGuess))
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine("You've already guessed that word! Try a different one.");
                        Console.ResetColor();
                        continue;
                    }
                    guesses.Add(userGuess);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Your guess '{guess}' is incorrect.");
                    Console.WriteLine(_feedbackGenerator.GenerateFeedback(userGuess, answer));
                    Attempts++;
                    Console.WriteLine($"Wrong guess! You have {MAX_ATTEMPTS - Attempts} attempts left.");
                    Console.ResetColor();
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Game Over! The correct word was '{Word}'.");
            Console.ResetColor();
        }
    }
}