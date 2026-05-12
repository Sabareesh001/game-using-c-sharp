namespace Game.Exceptions
{
    public class WordProviderException : System.Exception
    {
        public WordProviderException() { }
        public WordProviderException(string message) : base(message) { }
        public WordProviderException(string message, System.Exception innerException) : base(message, innerException) { }
    }
}
