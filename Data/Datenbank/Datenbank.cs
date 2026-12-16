using Microsoft.Data.Sqlite;

namespace AdressbuchHTL.Data
{
    // Speichert die Personen in einer SQLite-Datei.
    // Hinweis: Den SQLite-Teil haben wir mit Hilfe von KI gemacht,
    // weil wir Datenbanken in C# gerade erst lernen.
    public class Datenbank : IDatenbank
    {
        private string _verbindungsText;

        // pfad = wo die .db-Datei liegt, die Tabelle wird angelegt falls nötig
        public Datenbank(string pfad)
        {
            // so weiß SQLite welche Datei es nehmen soll
            _verbindungsText = "Data Source=" + pfad;

            using (SqliteConnection verbindung = new SqliteConnection(_verbindungsText))
            {
                verbindung.Open();

                // Tabelle nur anlegen wenn es sie noch nicht gibt
                string sql = "CREATE TABLE IF NOT EXISTS Personen (" +
                             "Telefonnummer TEXT PRIMARY KEY, Vorname TEXT, Nachname TEXT, " +
                             "Email TEXT, Klasse TEXT, Interessen TEXT)";

                SqliteCommand befehl = new SqliteCommand(sql, verbindung);
                befehl.ExecuteNonQuery();
            }
        }

        // Liest alle Personen aus der Tabelle, Rückgabe: Liste mit allen Personen
        public List<Person> AlleLaden()
        {
            List<Person> personen = new List<Person>();

            using (SqliteConnection verbindung = new SqliteConnection(_verbindungsText))
            {
                verbindung.Open();

                string sql = "SELECT Vorname, Nachname, Email, Telefonnummer, Klasse, Interessen FROM Personen";
                SqliteCommand befehl = new SqliteCommand(sql, verbindung);
                SqliteDataReader leser = befehl.ExecuteReader();

                // jede Zeile aus der Tabelle wird zu einer Person
                while (leser.Read())
                {
                    Person person = new Person();
                    person.Vorname = leser.GetString(0);
                    person.Nachname = leser.GetString(1);
                    person.Email = leser.GetString(2);
                    person.Telefonnummer = leser.GetString(3);
                    person.Klasse = leser.GetString(4);
                    person.Interessen = leser.GetString(5);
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

                string sql = "INSERT INTO Personen (Telefonnummer, Vorname, Nachname, Email, Klasse, Interessen) " +
                             "VALUES (@telefonnummer, @vorname, @nachname, @email, @klasse, @interessen)";

                SqliteCommand befehl = new SqliteCommand(sql, verbindung);
                ParameterSetzen(befehl, person);
                befehl.ExecuteNonQuery();
            }
        }

        // Ändert die Daten der Person, gefunden wird sie über die Telefonnummer
        public void Aendern(Person person)
        {
            using (SqliteConnection verbindung = new SqliteConnection(_verbindungsText))
            {
                verbindung.Open();

                string sql = "UPDATE Personen SET Vorname = @vorname, Nachname = @nachname, Email = @email, " +
                             "Klasse = @klasse, Interessen = @interessen WHERE Telefonnummer = @telefonnummer";

                SqliteCommand befehl = new SqliteCommand(sql, verbindung);
                ParameterSetzen(befehl, person);
                befehl.ExecuteNonQuery();
            }
        }

        // Löscht die Person mit dieser Telefonnummer aus der Tabelle
        public void Loeschen(string telefonnummer)
        {
            using (SqliteConnection verbindung = new SqliteConnection(_verbindungsText))
            {
                verbindung.Open();

                string sql = "DELETE FROM Personen WHERE Telefonnummer = @telefonnummer";

                SqliteCommand befehl = new SqliteCommand(sql, verbindung);
                befehl.Parameters.AddWithValue("@telefonnummer", telefonnummer);
                befehl.ExecuteNonQuery();
            }
        }

        // Schreibt die Werte der Person als Parameter (@vorname usw.) in den Befehl.
        // Nicht direkt in den SQL-Text, sonst geht z.B. ein Apostroph im Namen kaputt. (mit KI)
        private void ParameterSetzen(SqliteCommand befehl, Person person)
        {
            befehl.Parameters.AddWithValue("@vorname", person.Vorname);
            befehl.Parameters.AddWithValue("@nachname", person.Nachname);
            befehl.Parameters.AddWithValue("@email", person.Email);
            befehl.Parameters.AddWithValue("@telefonnummer", person.Telefonnummer);
            befehl.Parameters.AddWithValue("@klasse", person.Klasse);
            befehl.Parameters.AddWithValue("@interessen", person.Interessen);
        }
    }
}
