using System.Data;
using System.Data.SqlClient;

namespace BibliotecaIpaa.Controllers.ConnectionString
{
    public class ConnectionFactory
    {
        private readonly string _connectionString;

        public ConnectionFactory()
        {
            //  DESKTOP-VRTRUEC\\SQLEXPRESS
            _connectionString = "Data Source=DESKTOP-39OR05T\\ELOTEC;Initial Catalog=BibliotecaIpaaServer;Integrated Security=True;";
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
