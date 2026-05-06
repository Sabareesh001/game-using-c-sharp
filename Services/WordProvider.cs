using Game.Interfaces;

namespace Game.Services
{
    internal class WordProvider : IWordProvider
    {
        public string[] Words { get; set; }

        public WordProvider()
        {
            Words = ["APPLE", "MANGO", "GRAPE", "TRAIN", "PLANT","BRAIN","CRANE","SLATE","BLAME","FRAME"];
        }

        public string GetRandomWord()
        {
            Random random = new();
            int index = random.Next(Words.Length);
            return Words[index];
        }
    }
}