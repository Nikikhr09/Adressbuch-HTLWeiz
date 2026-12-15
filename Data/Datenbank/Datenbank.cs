using Microsoft.Data.Sqlite;

namespace AdressbuchHTL.Data
{
    // Speichert die Personen in einer SQLite-Datei.
    // Hinweis: Den SQLite-Teil haben wir mit Hilfe von KI gemacht,
    // weil wir Datenbanken in C# gerade erst lernen.
    public class Datenbank : IDatenbank
    {
        private string _verbindungsText;

        public Datenbank(string pfad)
        {
            // so weiß SQLite welche Datei es nehmen soll
            _verbindungsText = "Data Source=" + pfad;

            // Tabelle nur anlegen wenn es sie noch nicht gibt
            Ausfuehren("CREATE TABLE IF NOT EXISTS Personen (" +
                       "Telefonnummer TEXT PRIMARY KEY, Vorname TEXT, Nachname TEXT, " +
                       "Email TEXT, Klasse TEXT, Interessen TEXT)", null);
        }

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

        public void Einfuegen(Person person)
        {
            Ausfuehren("INSERT INTO Personen VALUES " +
                       "(@telefonnummer, @vorname, @nachname, @email, @klasse, @interessen)", person);
        }

        public void Aendern(Person person)
        {
            Ausfuehren("UPDATE Personen SET Vorname = @vorname, Nachname = @nachname, Email = @email, " +
                       "Klasse = @klasse, Interessen = @interessen WHERE Telefonnummer = @telefonnummer", person);
        }

        public void Loeschen(string telefonnummer)
        {
            // Person nur mit Telefonnummer, damit wir Ausfuehren verwenden können
            Person person = new Person();
            person.Telefonnummer = telefonnummer;

            Ausfuehren("DELETE FROM Personen WHERE Telefonnummer = @telefonnummer", person);
        }

        // Führt einen SQL-Befehl aus. Die Werte kommen als Parameter (@vorname usw.) dazu
        // und nicht direkt in den Text, sonst geht z.B. ein Apostroph im Namen kaputt. (mit KI)
        private void Ausfuehren(string sql, Person? person)
        {
            using (SqliteConnection verbindung = new SqliteConnection(_verbindungsText))
            {
                verbindung.Open();

                SqliteCommand befehl = new SqliteCommand(sql, verbindung);

                if (person != null)
                {
                    befehl.Parameters.AddWithValue("@vorname", person.Vorname);
                    befehl.Parameters.AddWithValue("@nachname", person.Nachname);
                    befehl.Parameters.AddWithValue("@email", person.Email);
                    befehl.Parameters.AddWithValue("@telefonnummer", person.Telefonnummer);
                    befehl.Parameters.AddWithValue("@klasse", person.Klasse);
                    befehl.Parameters.AddWithValue("@interessen", person.Interessen);
                }

                befehl.ExecuteNonQuery();
            }
        }
    }
}
