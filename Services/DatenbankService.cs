using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AdressbuchHTL.Models;

namespace AdressbuchHTL.Services
{
    public class DatenbankService
    {
        private const string Dateiname = "personen.json";

        public void Speichern(List<Person> personen)
        {
            string json =
                JsonSerializer.Serialize(personen);

            File.WriteAllText(Dateiname, json);
        }

        public List<Person> Laden()
        {
            if (!File.Exists(Dateiname))
            {
                return new List<Person>();
            }

            string json =
                File.ReadAllText(Dateiname);

            return JsonSerializer.Deserialize<List<Person>>(json);
        }
    }
}