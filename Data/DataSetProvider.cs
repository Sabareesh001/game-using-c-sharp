using System.Data;
using Data;
using Game.Exceptions;

namespace Game.Data
{
    public class DataSetProvider
    {
        public DataSet GetDataSet(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new ArgumentException("Query cannot be null or empty.", nameof(query));

            try
            {
                var dataSet = new DataSet();
                using (var connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    try
                    {
                        connection.Open();
                        using var command = new Npgsql.NpgsqlCommand(query, connection);
                        using var adapter = new Npgsql.NpgsqlDataAdapter(command);
                        adapter.Fill(dataSet);
                    }
                    catch (Npgsql.NpgsqlException ex)
                    {
                        throw new DataAccessException($"Database connection error: {ex.Message}", ex);
                    }
                }
                return dataSet;
            }
            catch (DataAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Error executing query: {ex.Message}", ex);
            }
        }
    }
}