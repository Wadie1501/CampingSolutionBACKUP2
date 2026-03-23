using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.Data.SqlClient;
using CampingLib.Models;

namespace CampingLib.DAL
{
    public class ReserveringDAL
    {
        private DatabaseConnection db = new DatabaseConnection();

        public List<Reservering> GetAll()
        {
            List<Reservering> lijst = new List<Reservering>();

            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT * FROM Reservering";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Reservering r = new Reservering();
                    r.Id = (int)reader["Id"];
                    r.CampingPlaatsId = (int)reader["CampingPlaatsId"];
                    r.Naam = reader["Naam"].ToString();
                    r.Email = reader["Email"].ToString();
                    r.AankomstDatum = (DateTime)reader["AankomstDatum"];
                    r.VertrekDatum = (DateTime)reader["VertrekDatum"];

                    lijst.Add(r);
                }
            }

            return lijst;
        }

        public Reservering GetById(int id)
        {
            Reservering r = null;

            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT * FROM Reservering WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    r = new Reservering();
                    r.Id = (int)reader["Id"];
                    r.CampingPlaatsId = (int)reader["CampingPlaatsId"];
                    r.Naam = reader["Naam"].ToString();
                    r.Email = reader["Email"].ToString();
                    r.AankomstDatum = (DateTime)reader["AankomstDatum"];
                    r.VertrekDatum = (DateTime)reader["VertrekDatum"];
                }
            }

            return r;
        }

        public void Add(Reservering r)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"INSERT INTO Reservering 
                                (CampingPlaatsId, Naam, Email, AankomstDatum, VertrekDatum) 
                                VALUES (@CampingPlaatsId, @Naam, @Email, @Aankomst, @Vertrek)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@CampingPlaatsId", r.CampingPlaatsId);
                cmd.Parameters.AddWithValue("@Naam", r.Naam);
                cmd.Parameters.AddWithValue("@Email", r.Email);
                cmd.Parameters.AddWithValue("@Aankomst", r.AankomstDatum);
                cmd.Parameters.AddWithValue("@Vertrek", r.VertrekDatum);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Reservering r)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"UPDATE Reservering 
                                SET CampingPlaatsId = @CampingPlaatsId,
                                    Naam = @Naam,
                                    Email = @Email,
                                    AankomstDatum = @Aankomst,
                                    VertrekDatum = @Vertrek
                                WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@CampingPlaatsId", r.CampingPlaatsId);
                cmd.Parameters.AddWithValue("@Naam", r.Naam);
                cmd.Parameters.AddWithValue("@Email", r.Email);
                cmd.Parameters.AddWithValue("@Aankomst", r.AankomstDatum);
                cmd.Parameters.AddWithValue("@Vertrek", r.VertrekDatum);
                cmd.Parameters.AddWithValue("@Id", r.Id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "DELETE FROM Reservering WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}