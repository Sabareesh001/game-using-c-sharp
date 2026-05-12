namespace Game.Interfaces
{
    public interface IGameService
    {
        int Attempts { get; set; }
        string Word { get; set; }
        void  StartGame();
    }
}