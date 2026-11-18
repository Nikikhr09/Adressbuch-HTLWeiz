using AdressbuchHTL.Models;
using AdressbuchHTL.Services;

namespace AdressbuchHTL.Controller
{
    public class AdressbuchController
    {
        private DatenbankService datenbankService;

        public Adressbuch Adressbuch { get; private set; }

        public AdressbuchController()
        {
            datenbankService = new DatenbankService();

            Adressbuch = new Adressbuch();

            Adressbuch.Personen =
                datenbankService.Laden();
        }

        public void PersonHinzufuegen(Person person)
        {
            Adressbuch.PersonHinzufuegen(person);
            Speichern();
        }

        public void PersonLoeschen(int id)
        {
            Adressbuch.PersonEntfernen(id);
            Speichern();
        }

        public void Speichern()
        {
            datenbankService
                .Speichern(Adressbuch.Personen);
        }
    }
}