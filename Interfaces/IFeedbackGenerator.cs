namespace Game.Interfaces
{
    public interface IFeedbackGenerator
    {
        string GenerateFeedback(string guess, string word);
    }
}