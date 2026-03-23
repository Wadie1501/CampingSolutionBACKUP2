using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.SqlClient;

namespace CampingLib.DAL
{
    public class DatabaseConnection
    {
        private string connectionString =
            "Data Source=LAPTOP-B9Q51NMJ;Initial Catalog=CampingDB;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}