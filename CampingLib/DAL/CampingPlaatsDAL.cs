using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.Data.SqlClient;
using CampingLib.Models;

namespace CampingLib.DAL
{
    public class CampingPlaatsDAL
    {
        private DatabaseConnection db = new DatabaseConnection();

        public List<CampingPlaats> GetAll()
        {
            List<CampingPlaats> lijst = new List<CampingPlaats>();

            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT * FROM CampingPlaats";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    CampingPlaats cp = new CampingPlaats();
                    cp.Id = (int)reader["Id"];
                    cp.Naam = reader["Naam"].ToString();
                    cp.AantalPersonen = (int)reader["AantalPersonen"];

                    lijst.Add(cp);
                }
            }

            return lijst;
        }

        public CampingPlaats GetById(int id)
        {
            CampingPlaats cp = null;

            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT * FROM CampingPlaats WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    cp = new CampingPlaats();
                    cp.Id = (int)reader["Id"];
                    cp.Naam = reader["Naam"].ToString();
                    cp.AantalPersonen = (int)reader["AantalPersonen"];
                }
            }

            return cp;
        }
        public void Add(CampingPlaats cp)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "INSERT INTO CampingPlaats (Naam, AantalPersonen) VALUES (@Naam, @Aantal)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Naam", cp.Naam);
                cmd.Parameters.AddWithValue("@Aantal", cp.AantalPersonen);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Update(CampingPlaats cp)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "UPDATE CampingPlaats SET Naam = @Naam, AantalPersonen = @Aantal WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Naam", cp.Naam);
                cmd.Parameters.AddWithValue("@Aantal", cp.AantalPersonen);
                cmd.Parameters.AddWithValue("@Id", cp.Id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Delete(int id)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "DELETE FROM CampingPlaats WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}