using Game.Interfaces;
using Game.Exceptions;
using Game.Repositories;
using Game.Models;
using Game.Data;

namespace Game.Services
{
    internal class GameService : IGameService
    {
        public int Attempts { get; set; }
        public int Score { get; set; }
        public string Word { get; set; } = "";
        public HashSet<string> guesses = new();
        private readonly string[] _comments = ["Genius!","Excellent!","Great Job!","Good Work!","Nice try!","That was close!"];
        private readonly IWordProvider _wordProvider;
        private const int MAX_ATTEMPTS = 6;
        private readonly IFeedbackGenerator _feedbackGenerator;
        private readonly IGuessValidator _guessValidator;
        private readonly GameRepository? _gameRepository;

        public GameService(IWordProvider wordProvider, IFeedbackGenerator feedbackGenerator, IGuessValidator guessValidator, GameRepository? gameRepository = null)
        {
            _wordProvider = wordProvider ?? throw new ArgumentNullException(nameof(wordProvider));
            _feedbackGenerator = feedbackGenerator ?? throw new ArgumentNullException(nameof(feedbackGenerator));
            _guessValidator = guessValidator ?? throw new ArgumentNullException(nameof(guessValidator));
            _gameRepository = gameRepository;
            Attempts = 0;
        }

        public void StartGame()
        {
            try
            {
                Word = _wordProvider.GetRandomWord();
            }
            catch (WordProviderException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Cannot start game: {ex.Message}");
                Console.ResetColor();
                throw;
            }

            Score = 100;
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
                try
                {
                    isValidGuess = _guessValidator.ValidateGuess(userGuess, answer);
                }
                catch (InvalidGuessException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Invalid guess: {ex.Message}");
                    Console.ResetColor();
                    continue;
                }
                catch (ArgumentException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Invalid input: {ex.Message}");
                    Console.ResetColor();
                    continue;
                }
                
                if (isValidGuess)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{_comments[Attempts]} You've guessed the word '{Word}' in {Attempts + 1} attempts!");
                    Console.WriteLine($"Your score: {Score}");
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
                    Attempts++;
                    Score -= 10;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Your guess '{guess}' is incorrect.");
                    try
                    {
                        Console.WriteLine(_feedbackGenerator.GenerateFeedback(userGuess, answer));
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Error generating feedback: {ex.Message}");
                        Console.ResetColor();
                    }
                    Console.WriteLine($"Wrong guess! You have {MAX_ATTEMPTS - Attempts} attempts left.");
                    Console.WriteLine($"Current score: {Score}");
                    Console.ResetColor();
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Game Over! The correct word was '{Word}'.");
            Console.WriteLine($"Final score: {Score}");
            Console.ResetColor();
        }

        public void PlayGames()
        {
            while (true)
            {
                Attempts = 0;
                guesses.Clear();
                try
                {
                    StartGame();
                }
                catch (WordProviderException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Word provider error: {ex.Message}");
                    Console.ResetColor();
                    return;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"An unexpected error occurred during the game: {ex.Message}");
                    Console.ResetColor();
                    return;
                }

                RecordGameScore();
                
                Console.Write("Do you want to play again? (y/n): ");
                string playAgain = Console.ReadLine() ?? "";
                if (!playAgain.ToLower().Equals("y"))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Thanks for playing! Goodbye!");
                    Console.ResetColor();
                    break;
                }
            }
        }

        private void RecordGameScore()
        {
            if (_gameRepository == null) return;
            
            if (!CurrentUserSession.IsUserLoggedIn())
            {
                Console.WriteLine("Please log in to record your score.");
                return;
            }

            try
            {
                var gameRecord = new Models.Game
                {
                    UserId = CurrentUserSession.GetCurrentUserId(),
                    Score = Score
                };
                
                _gameRepository.Add(gameRecord);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"Score recorded for {CurrentUserSession.GetCurrentUsername()}!");
                Console.ResetColor();
            }
            catch (DataAccessException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Database error - Failed to record score: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Failed to record score: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}