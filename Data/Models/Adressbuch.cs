namespace AdressbuchHTL.Data
{
    public class Adressbuch
    {
        private List<Person> _personen = new List<Person>(); //_personen: Liste im Arbeitsspeicher

        // ist null, wenn ohne Datenbank gearbeitet wird (bei den Tests)
        private IDatenbank _datenbank = null; // _datenbank hat Typ Interface, null = am Anfang keine db da

        // Ohne Datenbank, nur im Arbeitsspeicher (für die Tests)
        public Adressbuch() 
        {
        }

        // pfad = Datei der Datenbank, alle Personen werden gleich in die Liste geladen
        public Adressbuch(string pfad)
        {
            _datenbank = new Datenbank(pfad);
            _personen = _datenbank.AlleLaden();
        }

        // Rückgabe: Liste mit allen Personen
        public List<Person> AllePersonen()
        {
            return _personen;
        }

        // Prüft die Person und fügt sie hinzu
        public void Hinzufuegen(Person person)
        {
            Pruefen(person);

            if (Finden(person.Telefonnummer) != null) // Finden sucht die Nummer
            {
                throw new Exception("Diese Telefonnummer ist schon eingetragen.");
            }

            _personen.Add(person);

            if (_datenbank != null)
            {
                _datenbank.Einfuegen(person);
            }
        }

        // Löscht die Person mit dieser Telefonnummer
        public void Loeschen(string telefonnummer)
        {
            Person person = Finden(telefonnummer);

            if (person == null)
            {
                throw new Exception("Es gibt keine Person mit dieser Telefonnummer.");
            }

            _personen.Remove(person);

            if (_datenbank != null)
            {
                _datenbank.Loeschen(telefonnummer);
            }
        }

        // Sucht die Person über die Telefonnummer und ändert alles andere
        public void Aktualisieren(Person person)
        {
            Pruefen(person);

            Person altePerson = Finden(person.Telefonnummer); // Person erhält neue Daten aus den Textfeldern

            if (altePerson == null) // altePerson, die schon in der Liste ist
            {
                throw new Exception("Es gibt keine Person mit dieser Telefonnummer.");
            }

            altePerson.Vorname = person.Vorname;
            altePerson.Nachname = person.Nachname;
            altePerson.Email = person.Email;          // neuen Werte werden in die alte Person kopiert
            altePerson.Klasse = person.Klasse;
            altePerson.Interessen = person.Interessen;

            if (_datenbank != null)
            {
                _datenbank.Aendern(altePerson);
            }
        }

        // begriff = Suchtext, Rückgabe: alle Personen bei denen der Text im Namen,
        // in der Klasse oder in den Interessen vorkommt (Groß/Klein ist egal)
        public List<Person> Suchen(string begriff)
        {
            begriff = begriff.Trim().ToLower();

            List<Person> treffer = new List<Person>();

            foreach (Person person in _personen)
            {
                string text = person.Vorname + " " + person.Nachname + " " + person.Klasse + " " + person.Interessen;

                if (text.ToLower().Contains(begriff))
                {
                    treffer.Add(person);
                }
            }

            return treffer;
        }

        // Rückgabe: die Person mit dieser Telefonnummer, oder null wenn es sie nicht gibt
        private Person Finden(string telefonnummer)
        {
            foreach (Person person in _personen)
            {
                if (person.Telefonnummer == telefonnummer)
                {
                    return person;
                }
            }

            return null;
        }

        // Entfernt Leerzeichen am Rand und prüft die Eingaben, wirft sonst einen Fehler
        private void Pruefen(Person person)
        {
            person.Vorname = person.Vorname.Trim();
            person.Nachname = person.Nachname.Trim();
            person.Email = person.Email.Trim();
            person.Telefonnummer = person.Telefonnummer.Trim();
            person.Klasse = person.Klasse.Trim();
            person.Interessen = person.Interessen.Trim();

            if (person.Vorname == "" || person.Nachname == "")
            {
                throw new Exception("Vorname und Nachname dürfen nicht leer sein.");
            }

            // E-Mail braucht ein @ (nicht am Anfang) und einen Punkt, Leerzeichen sind verboten
            if (!person.Email.Contains("@") || !person.Email.Contains(".") ||
                person.Email.StartsWith("@") || person.Email.Contains(" "))
            {
                throw new Exception("Die E-Mail ist ungültig (z. B. name@schule.at).");
            }

            // Telefonnummer: Ziffern zählen, Buchstaben sind verboten
            int ziffern = 0;

            foreach (char zeichen in person.Telefonnummer)
            {
                if (char.IsDigit(zeichen))
                {
                    ziffern++;
                }

                if (char.IsLetter(zeichen))
                {
                    throw new Exception("In der Telefonnummer dürfen keine Buchstaben sein.");
                }
            }

            if (ziffern < 6)
            {
                throw new Exception("Die Telefonnummer braucht mindestens 6 Ziffern.");
            }
        }
    }
}
