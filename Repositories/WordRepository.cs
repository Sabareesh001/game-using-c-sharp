using System.Data;
using Game.Models;
using Game.Interfaces;
using Game.Data;
using Game.Exceptions;
using Data;

namespace Game.Repositories
{
    public class WordRepository : IRepository<Models.Word>
    {
        private DataSetProvider _dataSetProvider;
        private readonly DataSet? dataSet;

        public WordRepository(DataSetProvider dataSetProvider)
        {
            _dataSetProvider = dataSetProvider ?? throw new ArgumentNullException(nameof(dataSetProvider));
            try
            {
                dataSet = _dataSetProvider.GetDataSet("SELECT * FROM words");
                if (dataSet?.Tables.Count == 0)
                {
                    throw new DataAccessException("Words table is empty or not found.");
                }
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException("Failed to initialize WordRepository.", ex);
            }
        }

        public List<Word> GetAll()
        {
            try
            {
                var words = new List<Word>();
                if (dataSet?.Tables[0]?.Rows.Count == 0)
                    return words;

                foreach (DataRow row in dataSet!.Tables[0]!.Rows)
                {
                    var word = new Word
                    {
                        Id = Convert.ToInt32(row["id"]),
                        WordString = row["word"]?.ToString() ?? ""
                    };
                    words.Add(word);
                }
                return words;
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException("Error retrieving all words.", ex);
            }
        }

        public Word? GetById(int id)
        {
            try
            {
                var row = dataSet!.Tables[0]!.Select($"id = {id}").FirstOrDefault();
                if (row == null) return null!;
                return new Models.Word
                {
                    Id = Convert.ToInt32(row["id"]),
                    WordString = row["word"]?.ToString() ?? ""
                };
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException($"Error retrieving word with id {id}.", ex);
            }
        }

        public void Add(Models.Word entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            try
            {
                using (var connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    connection.Open();
                    var query = "INSERT INTO words (word) VALUES (@word)";
                    using var command = new Npgsql.NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@word", entity.WordString ?? "");
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException("Error adding word to database.", ex);
            }
        }

        public void Update(Models.Word entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            try
            {
                using (var connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    connection.Open();
                    var query = "UPDATE words SET word = @word WHERE id = @id";
                    using var command = new Npgsql.NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@word", entity.WordString ?? "");
                    command.Parameters.AddWithValue("@id", entity.Id);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException($"Error updating word with id {entity.Id}.", ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using (var connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    connection.Open();
                    var query = "DELETE FROM words WHERE id = @id";
                    using var command = new Npgsql.NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException($"Error deleting word with id {id}.", ex);
            }
        }
    }
}
