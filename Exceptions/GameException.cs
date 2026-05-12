namespace Game.Exceptions
{
    public class GameException : System.Exception
    {
        public GameException() { }
        public GameException(string message) : base(message) { }
        public GameException(string message, System.Exception innerException) : base(message, innerException) { }
    }
}
