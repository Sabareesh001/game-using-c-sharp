namespace Game.Exceptions
{
    public class DataAccessException : System.Exception
    {
        public DataAccessException() { }
        public DataAccessException(string message) : base(message) { }
        public DataAccessException(string message, System.Exception innerException) : base(message, innerException) { }
    }
}
