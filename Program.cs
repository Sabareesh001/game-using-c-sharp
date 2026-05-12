using Game.Data;
using Game.Repositories;
using Game.Services;
using Game.Services.Interact;
using Game.Exceptions;

internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Welcome to the Word Guessing Game!");
            
            var dataSetProvider = new DataSetProvider();
            var userRepository = new UserRepository(dataSetProvider);
            var gameRepository = new GameRepository(dataSetProvider);
            var wordRepository = new WordRepository(dataSetProvider);
            
            UserInteract userInteract = new(userRepository, gameRepository);
            userInteract.StartUserInteraction();
            if(!CurrentUserSession.IsUserLoggedIn())
            {
                Console.WriteLine("No user logged in. Exiting game.");
                return;
            }
            GameService game = new(new WordProvider(wordRepository), new FeedbackGenerator(), new GuessValidator(), gameRepository);
            game.PlayGames();
        }
        catch (DataAccessException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Database error: {ex.Message}");
            Console.ResetColor();
            Environment.Exit(1);
        }
        catch (WordProviderException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Word provider error: {ex.Message}");
            Console.ResetColor();
            Environment.Exit(1);
        }
        catch (ArgumentNullException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Configuration error: {ex.Message}");
            Console.ResetColor();
            Environment.Exit(1);
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            Console.ResetColor();
            Environment.Exit(1);
        }
    }
}