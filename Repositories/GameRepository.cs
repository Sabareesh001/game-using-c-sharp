using System.Data;
using Game.Models;
using Game.Interfaces;
using Game.Data;
using Game.Exceptions;
using Data;

namespace Game.Repositories
{
    public class GameRepository : IRepository<Models.Game>
    {
        private DataSetProvider _dataSetProvider;
        private readonly DataSet? dataSet;

        public GameRepository(DataSetProvider dataSetProvider)
        {
            _dataSetProvider = dataSetProvider ?? throw new ArgumentNullException(nameof(dataSetProvider));
            try
            {
                dataSet = _dataSetProvider.GetDataSet("SELECT * FROM games");
                if (dataSet?.Tables.Count == 0)
                {
                    throw new DataAccessException("Games table is empty or not found.");
                }
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException("Failed to initialize GameRepository.", ex);
            }
        }

        public List<Models.Game> GetAll()
        {
            try
            {
                var games = new List<Models.Game>();
                if (dataSet?.Tables[0]?.Rows.Count == 0)
                    return games;

                foreach (DataRow row in dataSet!.Tables[0]!.Rows)
                {
                    var game = new Models.Game
                    {
                        Id = Convert.ToInt32(row["id"]),
                        UserId = Convert.ToInt32(row["userId"]),
                        Score = Convert.ToInt32(row["score"])
                    };
                    games.Add(game);
                }
                return games;
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException("Error retrieving all games.", ex);
            }
        }

        public Models.Game? GetById(int id)
        {
            try
            {
                var row = dataSet!.Tables[0]!.Select($"id = {id}").FirstOrDefault();
                if (row == null) return null!;
                return new Models.Game
                {
                    Id = Convert.ToInt32(row["id"]),
                    UserId = Convert.ToInt32(row["userId"]),
                    Score = Convert.ToInt32(row["score"])
                };
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException($"Error retrieving game with id {id}.", ex);
            }
        }

        public List<Models.Game> GetByUserId(int userId)
        {
            try
            {
                var games = new List<Models.Game>();
                var rows = dataSet!.Tables[0]!.Select($"userId = {userId}");
                foreach (var row in rows)
                {
                    var game = new Models.Game
                    {
                        Id = Convert.ToInt32(row["id"]),
                        UserId = Convert.ToInt32(row["userId"]),
                        Score = Convert.ToInt32(row["score"])
                    };
                    games.Add(game);
                }
                return games;
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException($"Error retrieving games for user {userId}.", ex);
            }
        }

        public void Add(Models.Game entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            try
            {
                using (var connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    connection.Open();
                    var query = "INSERT INTO games (userId, score) VALUES (@userId, @score)";
                    using var command = new Npgsql.NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@userId", entity.UserId);
                    command.Parameters.AddWithValue("@score", entity.Score);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException("Error adding game to database.", ex);
            }
        }

        public void Update(Models.Game entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            try
            {
                using (var connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    connection.Open();
                    var query = "UPDATE games SET userId = @userId, score = @score WHERE id = @id";
                    using var command = new Npgsql.NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@userId", entity.UserId);
                    command.Parameters.AddWithValue("@score", entity.Score);
                    command.Parameters.AddWithValue("@id", entity.Id);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException($"Error updating game with id {entity.Id}.", ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using (var connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    connection.Open();
                    var query = "DELETE FROM games WHERE id = @id";
                    using var command = new Npgsql.NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException($"Error deleting game with id {id}.", ex);
            }
        }
    }
}
