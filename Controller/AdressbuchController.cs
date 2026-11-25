using AdressbuchHTL.Data;
using AdressbuchHTL.Models;

namespace AdressbuchHTL.Controller
{
    public class AdressbuchController
    {
        private readonly DatenbankService datenbank;

        public AdressbuchController()
        {
            datenbank =
                new DatenbankService();
        }

        public void Hinzufuegen(Person person)
        {
            datenbank.PersonHinzufuegen(person);
        }

        public List<Person> Laden()
        {
            return datenbank.LadePersonen();
        }

        public void Loeschen(
            string telefonnummer)
        {
            datenbank.PersonLoeschen(
                telefonnummer);
        }

        public void Aktualisieren(
            Person person)
        {
            datenbank.PersonAktualisieren(
                person);
        }
    }
}