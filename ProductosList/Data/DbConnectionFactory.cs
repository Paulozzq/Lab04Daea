using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace ProductosList.Data
{
    public class DbConnectionFactory
    {
        private static readonly string _connectionString =
            "Server=LAB1502-004\\SQLEXPRESS;Database=Neptuno;User Id=PauloDevNeptuno;Password=123456789;TrustServerCertificate=True;";

        public static IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
