using Game.Interfaces;
using Game.Repositories;
using Game.Models;
using Game.Exceptions;

namespace Game.Services
{
    internal class WordProvider : IWordProvider
    {
        public string[] Words { get; set; } = Array.Empty<string>();
        private readonly WordRepository _wordRepository;
        private static readonly Random _random = new();

        public WordProvider(WordRepository wordRepository)
        {
            _wordRepository = wordRepository ?? throw new ArgumentNullException(nameof(wordRepository));
            LoadWordsFromRepository();
        }

        private void LoadWordsFromRepository()
        {
            try
            {
                var wordsFromDb = _wordRepository.GetAll();
                
                if (wordsFromDb == null || wordsFromDb.Count == 0)
                {
                    throw new WordProviderException("No words found in the database.");
                }
                
                Console.WriteLine($"Loaded {wordsFromDb.Count} words from the database.");
                Words = wordsFromDb.Select(w => w.WordString ?? "").ToArray();
            }
            catch (WordProviderException)
            {
                throw;
            }
            catch (DataAccessException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Database error loading words: {ex.Message}");
                Console.ResetColor();
                throw new WordProviderException("Failed to load words from database.", ex);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error loading words from the database: {ex.Message}");
                Console.ResetColor();
                throw new WordProviderException("Unexpected error loading words.", ex);
            }
        }

        public string GetRandomWord()
        {
            if (Words == null || Words.Length == 0)
            {
                throw new WordProviderException("No words available to select from.");
            }

            int index = _random.Next(Words.Length);
            return Words[index];
        }
    }
}