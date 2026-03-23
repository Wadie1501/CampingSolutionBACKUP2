using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using CampingLib.Models;
using System.Data.SqlClient;


namespace CampingLib.DAL
{
    public class ComponentDAL
    {
        private DatabaseConnection db = new DatabaseConnection();

        public List<Component> GetAll()
        {
            List<Component> lijst = new List<Component>();

            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT * FROM Component";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Component c = new Component();
                    c.Id = (int)reader["Id"];
                    c.Naam = reader["Naam"].ToString();
                    c.Prijs = (decimal)reader["Prijs"];
                    c.CategorieId = (int)reader["CategorieId"];

                    lijst.Add(c);
                }
            }

            return lijst;
        }

        public Component GetById(int id)
        {
            Component c = null;

            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT * FROM Component WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    c = new Component();
                    c.Id = (int)reader["Id"];
                    c.Naam = reader["Naam"].ToString();
                    c.Prijs = (decimal)reader["Prijs"];
                    c.CategorieId = (int)reader["CategorieId"];
                }
            }

            return c;
        }

        public void Add(Component c)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "INSERT INTO Component (Naam, Prijs, CategorieId) VALUES (@Naam, @Prijs, @CategorieId)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Naam", c.Naam);
                cmd.Parameters.AddWithValue("@Prijs", c.Prijs);
                cmd.Parameters.AddWithValue("@CategorieId", c.CategorieId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Component c)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "UPDATE Component SET Naam = @Naam, Prijs = @Prijs, CategorieId = @CategorieId WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Naam", c.Naam);
                cmd.Parameters.AddWithValue("@Prijs", c.Prijs);
                cmd.Parameters.AddWithValue("@CategorieId", c.CategorieId);
                cmd.Parameters.AddWithValue("@Id", c.Id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "DELETE FROM Component WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}