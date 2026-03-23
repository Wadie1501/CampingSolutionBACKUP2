using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.Data.SqlClient;
using CampingLib.Models;

namespace CampingLib.DAL
{
    public class ReserveringComponentDAL
    {
        private DatabaseConnection db = new DatabaseConnection();

        public List<ReserveringComponent> GetAll()
        {
            List<ReserveringComponent> lijst = new List<ReserveringComponent>();

            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT * FROM ReserveringComponent";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ReserveringComponent rc = new ReserveringComponent();
                    rc.Id = (int)reader["Id"];
                    rc.ReserveringId = (int)reader["ReserveringId"];
                    rc.ComponentId = (int)reader["ComponentId"];
                    rc.Aantal = (int)reader["Aantal"];

                    lijst.Add(rc);
                }
            }

            return lijst;
        }

        public ReserveringComponent GetById(int id)
        {
            ReserveringComponent rc = null;

            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT * FROM ReserveringComponent WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    rc = new ReserveringComponent();
                    rc.Id = (int)reader["Id"];
                    rc.ReserveringId = (int)reader["ReserveringId"];
                    rc.ComponentId = (int)reader["ComponentId"];
                    rc.Aantal = (int)reader["Aantal"];
                }
            }

            return rc;
        }

        public void Add(ReserveringComponent rc)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"INSERT INTO ReserveringComponent 
                                (ReserveringId, ComponentId, Aantal) 
                                VALUES (@ReserveringId, @ComponentId, @Aantal)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ReserveringId", rc.ReserveringId);
                cmd.Parameters.AddWithValue("@ComponentId", rc.ComponentId);
                cmd.Parameters.AddWithValue("@Aantal", rc.Aantal);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(ReserveringComponent rc)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"UPDATE ReserveringComponent 
                                SET ReserveringId = @ReserveringId, 
                                    ComponentId = @ComponentId, 
                                    Aantal = @Aantal 
                                WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ReserveringId", rc.ReserveringId);
                cmd.Parameters.AddWithValue("@ComponentId", rc.ComponentId);
                cmd.Parameters.AddWithValue("@Aantal", rc.Aantal);
                cmd.Parameters.AddWithValue("@Id", rc.Id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "DELETE FROM ReserveringComponent WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
