using System.Data;
using System.Reflection.Metadata;
using Game.Models;
using Game.Interfaces;
using Game.Data;
using Game.Exceptions;
using Data;
namespace Game.Repositories
{
    public class UserRepository:IRepository<User>
    {
        private  DataSetProvider _dataSetProvider;
        private readonly DataSet? dataSet;
        public UserRepository(DataSetProvider dataSetProvider)
        {
            _dataSetProvider = dataSetProvider ?? throw new ArgumentNullException(nameof(dataSetProvider));
            try
            {
                dataSet = _dataSetProvider.GetDataSet("SELECT * FROM users");
                if (dataSet?.Tables.Count == 0)
                {
                    throw new DataAccessException("Users table is empty or not found.");
                }
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException("Failed to initialize UserRepository.", ex);
            }
        }
        public List<User> GetAll()
        {
            try
            {
                var users = new List<User>();
                if (dataSet?.Tables[0]?.Rows.Count == 0)
                    return users;

                foreach (DataRow row in dataSet!.Tables[0]!.Rows)
                {
                    var user = new User
                    {
                        Id = Convert.ToInt32(row["id"]),
                        Username = row["username"]?.ToString() ?? "",
                        Password = row["password"]?.ToString() ?? ""
                    };
                    users.Add(user);
                }
                return users;
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException("Error retrieving all users.", ex);
            }
        }
        public User? GetById(int id)
        {
            try
            {
                var row = dataSet!.Tables[0]!.Select($"id = {id}").FirstOrDefault();
                if (row == null) return null!;
                return new User
                {
                    Id = Convert.ToInt32(row["id"]),
                    Username = row["username"]?.ToString() ?? "",
                    Password = row["password"]?.ToString() ?? ""
                };
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException($"Error retrieving user with id {id}.", ex);
            }
        }

        public void Add(User entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            try
            {
                using (var connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    connection.Open();
                    var query = "INSERT INTO users (username, password) VALUES (@username, @password)";
                    using var command = new Npgsql.NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@username", entity.Username ?? "");
                    command.Parameters.AddWithValue("@password", entity.Password ?? "");
                    command.ExecuteNonQuery();
                }
                RefreshDataSet();
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException("Error adding user to database.", ex);
            }
        }
         public void Update(User entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            try
            {
                using (var connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    connection.Open();
                    var query = "UPDATE users SET username = @username, password = @password WHERE id = @id";
                    using var command = new Npgsql.NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@username", entity.Username ?? "");
                    command.Parameters.AddWithValue("@password", entity.Password ?? "");
                    command.Parameters.AddWithValue("@id", entity.Id);
                    command.ExecuteNonQuery();
                }
                RefreshDataSet();
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException($"Error updating user with id {entity.Id}.", ex);
            }
        }

        private void RefreshDataSet()
        {
            try
            {
                dataSet?.Clear();
                var refreshedDataSet = _dataSetProvider.GetDataSet("SELECT * FROM users");
                if (refreshedDataSet?.Tables.Count > 0)
                {
                    foreach (DataRow row in refreshedDataSet.Tables[0].Rows)
                    {
                        dataSet?.Tables[0]?.ImportRow(row);
                    }
                }
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException("Failed to refresh user dataset.", ex);
            }
        }

         public void Delete(int id)
        {
            try
            {
                using (var connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    connection.Open();
                    var query = "DELETE FROM users WHERE id = @id";
                    using var command = new Npgsql.NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
                RefreshDataSet();
            }
            catch (Exception ex) when (!(ex is DataAccessException))
            {
                throw new DataAccessException($"Error deleting user with id {id}.", ex);
            }
        }


    }
}