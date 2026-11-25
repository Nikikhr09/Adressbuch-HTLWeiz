using Microsoft.Data.SqlClient;

namespace AdressbuchHTL.Data
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            @"Server=localhost;
              Database=AdressbuchDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}