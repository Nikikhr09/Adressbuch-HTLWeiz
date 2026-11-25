using AdressbuchHTL.Models;

namespace AdressbuchHTL.Services
{
    public class SuchService
    {
        public List<Person> Suche(
            List<Person> personen,
            string suchbegriff)
        {
            suchbegriff =
                suchbegriff.ToLower();

            return personen.Where(p =>
                p.Vorname.ToLower()
                    .Contains(suchbegriff)
                ||
                p.Nachname.ToLower()
                    .Contains(suchbegriff)
                ||
                p.Klasse.ToLower()
                    .Contains(suchbegriff)
                ||
                p.Interessen.ToLower()
                    .Contains(suchbegriff))
                .ToList();
        }
    }
}