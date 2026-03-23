using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.Data.SqlClient;
using CampingLib.Models;

namespace CampingLib.DAL
{
    public class CategorieDAL
    {
        private DatabaseConnection db = new DatabaseConnection();

        public List<Categorie> GetAll()
        {
            List<Categorie> lijst = new List<Categorie>();

            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT * FROM Categorie";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Categorie c = new Categorie();
                    c.Id = (int)reader["Id"];
                    c.Naam = reader["Naam"].ToString();

                    lijst.Add(c);
                }
            }

            return lijst;
        }

        public Categorie GetById(int id)
        {
            Categorie c = null;

            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT * FROM Categorie WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    c = new Categorie();
                    c.Id = (int)reader["Id"];
                    c.Naam = reader["Naam"].ToString();
                }
            }

            return c;
        }

        public void Add(Categorie c)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "INSERT INTO Categorie (Naam) VALUES (@Naam)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Naam", c.Naam);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Categorie c)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "UPDATE Categorie SET Naam = @Naam WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Naam", c.Naam);
                cmd.Parameters.AddWithValue("@Id", c.Id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "DELETE FROM Categorie WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
