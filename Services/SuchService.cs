using System.Collections.Generic;
using System.Linq;
using AdressbuchHTL.Models;

namespace AdressbuchHTL.Services
{
    public class SuchService
    {
        public List<Person> SucheNachName(
            List<Person> personen,
            string suchbegriff)
        {
            suchbegriff = suchbegriff.ToLower();

            return personen.Where(p =>
                p.Vorname.ToLower().Contains(suchbegriff) ||
                p.Nachname.ToLower().Contains(suchbegriff))
                .ToList();
        }

        public List<Person> SucheNachKlasse(
            List<Person> personen,
            string klasse)
        {
            return personen.Where(p =>
                p.Klasse.ToLower() == klasse.ToLower())
                .ToList();
        }

        public List<Person> SucheNachInteresse(
            List<Person> personen,
            string interesse)
        {
            return personen.Where(p =>
                p.Interessen.Contains(interesse))
                .ToList();
        }
    }
}