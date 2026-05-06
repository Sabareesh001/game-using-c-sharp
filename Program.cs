using Game.Services;

internal class Program
{
    private static void Main(string[] args)
    {
        GameService game = new(new WordProvider(), new FeedbackGenerator(), new GuessValidator());
        while (true)
        {
            game.StartGame();
            Console.WriteLine("Do you want to play again? (y/n)");
            string playAgain = Console.ReadLine() ?? "";
            if(!playAgain.ToLower().Equals("y"))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Thanks for playing! Goodbye!");
                Console.ResetColor();
                break;
            }
        }
    }
}