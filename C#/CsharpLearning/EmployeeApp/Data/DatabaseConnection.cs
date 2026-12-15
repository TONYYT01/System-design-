using MySql.Data.MySqlClient;

namespace EmployeeApp.Data
{
    public class DatabaseConnection
    {
        private readonly string ConnectionString="Host=Localhost;database=Learning;port=3306;password=root123";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}