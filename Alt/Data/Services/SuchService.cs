using AdressbuchHTL.Models;

namespace AdressbuchHTL.Services
{
    public class SuchService
    {
        // Sucht in Name, Klasse und Interessen (Groß/Klein ist egal).
        // Ohne Suchbegriff kommen alle Personen zurück.
        public List<Person> Suche(List<Person> personen, string suchbegriff)
        {
            if (string.IsNullOrWhiteSpace(suchbegriff))
            {
                return personen;
            }

            suchbegriff = suchbegriff.Trim().ToLower();

            List<Person> treffer = new List<Person>();

            foreach (Person p in personen)
            {
                string name = (p.Vorname + " " + p.Nachname).ToLower();

                if (name.Contains(suchbegriff) ||
                    p.Klasse.ToLower().Contains(suchbegriff) ||
                    p.Interessen.ToLower().Contains(suchbegriff))
                {
                    treffer.Add(p);
                }
            }

            return treffer;
        }
    }
}
