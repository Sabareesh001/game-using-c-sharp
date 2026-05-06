namespace Game.Interfaces
{
    public interface IWordProvider
    {
        string[] Words { get; set; }
        string GetRandomWord();
    }
}