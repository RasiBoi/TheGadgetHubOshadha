using System.Data;
using System.Data.SqlClient;

namespace GadgetHub.Data
{
    /// <summary>
    /// Handles all direct communication with the database.
    /// </summary>
    public static class DataAccessLayer
    {
        /// <summary>
        /// Creates and returns a new SqlConnection object.
        /// The connection string points to your specific SQL Server instance and database.
        /// </summary>
        private static SqlConnection CreateConnection()
        {
            // IMPORTANT: Make sure the 'Server' name matches your SQL Server instance exactly.
            // You mentioned 'DESKTOP-T3GH1V1'.
            string connectionString = @"Server=DESKTOP-T3GH1V1;Database=gadgethub;Trusted_Connection=True;";

            // For SQL Server Express, the name might be 'DESKTOP-T3GH1V1\SQLEXPRESS'
            // string connectionString = @"Server=DESKTOP-T3GH1V1\SQLEXPRESS;Database=gadgethub;Trusted_Connection=True;";

            return new SqlConnection(connectionString);
        }

        /// <summary>
        /// Executes queries that don't return data (INSERT, UPDATE, DELETE).
        /// </summary>
        public static void ExecuteNonQuery(SqlCommand command)
        {
            using (var connection = CreateConnection())
            {
                command.Connection = connection;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Executes queries that return a single value (e.g., an ID after an INSERT).
        /// </summary>
        public static object ExecuteScalar(SqlCommand command)
        {
            using (var connection = CreateConnection())
            {
                command.Connection = connection;
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        /// <summary>
        /// Executes queries that return a set of data.
        /// </summary>
        public static DataTable ExecuteQuery(SqlCommand command)
        {
            var dataTable = new DataTable();
            using (var connection = CreateConnection())
            {
                command.Connection = connection;
                var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }
            return dataTable;
        }
    }
}