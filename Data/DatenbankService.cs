using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using AdressbuchHTL.Models;

namespace AdressbuchHTL.Data
{
    public class DatenbankService
    {
        private DatabaseConnection db;

        public DatenbankService()
        {
            db = new DatabaseConnection();
        }

        public void PersonHinzufuegen(Person person)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string sql =
                    "INSERT INTO Personen " +
                    "(Vorname, Nachname, Telefonnummer, Interessen, Klasse) " +
                    "VALUES " +
                    "(@Vorname, @Nachname, @Telefonnummer, @Interessen, @Klasse)";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Vorname", person.Vorname);
                cmd.Parameters.AddWithValue("@Nachname", person.Nachname);
                cmd.Parameters.AddWithValue("@Telefonnummer", person.Telefonnummer);
                cmd.Parameters.AddWithValue("@Interessen", person.Interessen);
                cmd.Parameters.AddWithValue("@Klasse", person.Klasse);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Person> LadePersonen()
        {
            List<Person> personen = new List<Person>();

            using (SqlConnection con = db.GetConnection())
            {
                string sql = "SELECT * FROM Personen";

                SqlCommand cmd = new SqlCommand(sql, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Person person = new Person();

                    person.Vorname = reader["Vorname"].ToString();
                    person.Nachname = reader["Nachname"].ToString();
                    person.Telefonnummer = reader["Telefonnummer"].ToString();
                    person.Interessen = reader["Interessen"].ToString();
                    person.Klasse = reader["Klasse"].ToString();

                    personen.Add(person);
                }
            }

            return personen;
        }

        public void PersonLoeschen(string telefonnummer)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string sql =
                    "DELETE FROM Personen " +
                    "WHERE Telefonnummer = @Telefonnummer";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue(
                    "@Telefonnummer",
                    telefonnummer);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void PersonAktualisieren(Person person)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string sql =
                    "UPDATE Personen SET " +
                    "Vorname=@Vorname, " +
                    "Nachname=@Nachname, " +
                    "Interessen=@Interessen, " +
                    "Klasse=@Klasse " +
                    "WHERE Telefonnummer=@Telefonnummer";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Vorname", person.Vorname);
                cmd.Parameters.AddWithValue("@Nachname", person.Nachname);
                cmd.Parameters.AddWithValue("@Telefonnummer", person.Telefonnummer);
                cmd.Parameters.AddWithValue("@Interessen", person.Interessen);
                cmd.Parameters.AddWithValue("@Klasse", person.Klasse);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}