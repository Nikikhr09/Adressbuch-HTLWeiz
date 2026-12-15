using AdressbuchHTL.Data;
using AdressbuchHTL.Models;
using AdressbuchHTL.Services;

namespace AdressbuchHTL.Controller
{
    public class AdressbuchController
    {
        private readonly IPersonenRepository _repository;
        private readonly SuchService _suchService = new SuchService();

        // normal: Daten kommen aus der Datenbank
        public AdressbuchController()
        {
            _repository = new DatenbankService();
        }

        // für die Tests: z.B. mit dem Adressbuch im Arbeitsspeicher
        public AdressbuchController(IPersonenRepository repository)
        {
            _repository = repository;
        }

        public void Hinzufuegen(Person person)
        {
            PruefeEingaben(person);
            _repository.PersonHinzufuegen(person);
        }

        public List<Person> Laden()
        {
            return _repository.LadePersonen();
        }

        public List<Person> Suchen(string suchbegriff)
        {
            return _suchService.Suche(Laden(), suchbegriff);
        }

        public void Loeschen(string telefonnummer)
        {
            _repository.PersonLoeschen(telefonnummer.Trim());
        }

        public void Aktualisieren(Person person)
        {
            PruefeEingaben(person);
            _repository.PersonAktualisieren(person);
        }

        // Entfernt Leerzeichen am Rand und wirft einen Fehler, wenn etwas nicht passt.
        private void PruefeEingaben(Person person)
        {
            person.Vorname = person.Vorname.Trim();
            person.Nachname = person.Nachname.Trim();
            person.Email = person.Email.Trim();
            person.Telefonnummer = person.Telefonnummer.Trim();
            person.Klasse = person.Klasse.Trim();
            person.Interessen = person.Interessen.Trim();

            List<string> fehler = PersonValidator.Pruefen(person);

            if (fehler.Count > 0)
            {
                throw new ArgumentException(string.Join("\n", fehler));
            }
        }
    }
}
