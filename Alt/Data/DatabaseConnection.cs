using Microsoft.Data.Sqlite;

namespace AdressbuchHTL.Data
{
    public class DatabaseConnection
    {
        // Die Daten liegen in einer Datei neben dem Programm.
        // Die Datei wird beim ersten Start automatisch angelegt.
        private string _dateiname = "adressbuch.db";

        public SqliteConnection GetConnection()
        {
            string pfad = Path.Combine(AppContext.BaseDirectory, _dateiname);

            return new SqliteConnection("Data Source=" + pfad);
        }
    }
}
