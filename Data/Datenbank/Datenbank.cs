using Microsoft.Data.Sqlite;

namespace AdressbuchHTL.Data
{
    // Speichert die Personen in einer SQLite-Datei.
    // Den SQLite-Teil haben wir mit Hilfe von KI gemacht, weil wir das gerade erst lernen.
    public class Datenbank : IDatenbank
    {
        private string _verbindungsText; //merkt sich welche Datei verwendet wird

        // pfad = wo die .db-Datei liegt, legt die Tabelle an falls es sie noch nicht gibt
        // Beim Erstellen wird die Verbindung geöffnet und die Tabelle angelegt, falls es sie noch nicht gibt
        public Datenbank(string pfad)
        {
            _verbindungsText = "Data Source=" + pfad;

            using (SqliteConnection verbindung = new SqliteConnection(_verbindungsText))
            {
                verbindung.Open();

                string sql = "CREATE TABLE IF NOT EXISTS Personen (Telefonnummer TEXT PRIMARY KEY, " +
                             "Vorname TEXT, Nachname TEXT, Email TEXT, Klasse TEXT, Interessen TEXT)"; //legt Tabelle nur bei allerersten mal an

                SqliteCommand befehl = new SqliteCommand(sql, verbindung); //verbindet SQL-Text mit der Verbindung
                befehl.ExecuteNonQuery(); //führt Befehl aus, es kommen keine Daten zurück
            }
        }

        // Rückgabe: Liste mit allen Personen aus der Tabelle
        public List<Person> AlleLaden()
        {
            List<Person> personen = new List<Person>();

            using (SqliteConnection verbindung = new SqliteConnection(_verbindungsText))
            {
                verbindung.Open();

                SqliteCommand befehl = new SqliteCommand("SELECT * FROM Personen", verbindung);
                SqliteDataReader leser = befehl.ExecuteReader();

                // jede Zeile in der Tabelle wird zu einer Person
                while (leser.Read())
                {
                    Person person = new Person();
                    person.Vorname = leser["Vorname"].ToString();
                    person.Nachname = leser["Nachname"].ToString();
                    person.Email = leser["Email"].ToString();
                    person.Telefonnummer = leser["Telefonnummer"].ToString();
                    person.Klasse = leser["Klasse"].ToString();
                    person.Interessen = leser["Interessen"].ToString();
                    personen.Add(person);
                }
            }

            return personen;
        }

        // Speichert eine neue Person in der Tabelle
        public void Einfuegen(Person person)
        {
            using (SqliteConnection verbindung = new SqliteConnection(_verbindungsText))
            {
                verbindung.Open();

                string sql = "INSERT INTO Personen VALUES (@telefonnummer, @vorname, @nachname, @email, @klasse, @interessen)";

                // die @-Platzhalter werden hier mit den echten Werten befüllt
                SqliteCommand befehl = new SqliteCommand(sql, verbindung);
                befehl.Parameters.AddWithValue("@telefonnummer", person.Telefonnummer);
                befehl.Parameters.AddWithValue("@vorname", person.Vorname);
                befehl.Parameters.AddWithValue("@nachname", person.Nachname);
                befehl.Parameters.AddWithValue("@email", person.Email);
                befehl.Parameters.AddWithValue("@klasse", person.Klasse);
                befehl.Parameters.AddWithValue("@interessen", person.Interessen);
                befehl.ExecuteNonQuery();
            }
        }

        // Ändert die Person mit der gleichen Telefonnummer
        public void Aendern(Person person)
        {
            using (SqliteConnection verbindung = new SqliteConnection(_verbindungsText))
            {
                verbindung.Open();

                string sql = "UPDATE Personen SET Vorname = @vorname, Nachname = @nachname, Email = @email, " + // SET sagt, welche Spalten neu Werte bekommen
                             "Klasse = @klasse, Interessen = @interessen WHERE Telefonnummer = @telefonnummer";

                SqliteCommand befehl = new SqliteCommand(sql, verbindung);
                befehl.Parameters.AddWithValue("@telefonnummer", person.Telefonnummer);
                befehl.Parameters.AddWithValue("@vorname", person.Vorname);
                befehl.Parameters.AddWithValue("@nachname", person.Nachname);
                befehl.Parameters.AddWithValue("@email", person.Email);
                befehl.Parameters.AddWithValue("@klasse", person.Klasse);
                befehl.Parameters.AddWithValue("@interessen", person.Interessen);
                befehl.ExecuteNonQuery();
            }
        }

        // Löscht die Person mit dieser Telefonnummer aus der Tabelle
        public void Loeschen(string telefonnummer)
        {
            using (SqliteConnection verbindung = new SqliteConnection(_verbindungsText))
            {
                verbindung.Open();

                SqliteCommand befehl = new SqliteCommand("DELETE FROM Personen WHERE Telefonnummer = @telefonnummer", verbindung);
                befehl.Parameters.AddWithValue("@telefonnummer", telefonnummer);
                befehl.ExecuteNonQuery();
            }
        }
    }
}
