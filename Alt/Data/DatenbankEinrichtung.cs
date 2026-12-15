using Microsoft.Data.Sqlite;

namespace AdressbuchHTL.Data
{
    // Legt die Tabelle an, falls es sie noch nicht gibt.
    // Das Gleiche steht auch in SQL/CreateDatabase.sql.
    public class DatenbankEinrichtung
    {
        public static void Einrichten()
        {
            DatabaseConnection db = new DatabaseConnection();

            using (SqliteConnection con = db.GetConnection())
            {
                con.Open();

                string sql =
                    "CREATE TABLE IF NOT EXISTS Personen (" +
                    "Vorname TEXT NOT NULL, " +
                    "Nachname TEXT NOT NULL, " +
                    "Email TEXT NOT NULL DEFAULT '', " +
                    "Telefonnummer TEXT NOT NULL PRIMARY KEY, " +
                    "Interessen TEXT, " +
                    "Klasse TEXT)";

                SqliteCommand cmd = new SqliteCommand(sql, con);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
