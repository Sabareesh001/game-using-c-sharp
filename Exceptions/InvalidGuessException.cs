namespace Game.Exceptions
{
    public class InvalidGuessException : System.Exception
    {
        public InvalidGuessException() { }
        public InvalidGuessException(string message) : base(message) { }
    }
    
}