namespace AdressbuchHTL.Data
{
    public class Adressbuch
    {
        private List<Person> _personen = new List<Person>();

        // bleibt null wenn ohne Datenbank gearbeitet wird
        private IDatenbank? _datenbank;

        // Ohne Datenbank, nur im Arbeitsspeicher (für die Tests)
        public Adressbuch()
        {
        }

        // Mit Datenbank: alle Personen werden gleich geladen
        public Adressbuch(string pfad)
        {
            _datenbank = new Datenbank(pfad);
            _personen = _datenbank.AlleLaden();
        }

        public List<Person> AllePersonen()
        {
            return _personen;
        }

        public void Hinzufuegen(Person person)
        {
            Pruefen(person);

            // Telefonnummer darf es nur einmal geben
            if (Finden(person.Telefonnummer) != null)
            {
                throw new Exception("Diese Telefonnummer ist schon eingetragen.");
            }

            _personen.Add(person);

            if (_datenbank != null)
            {
                _datenbank.Einfuegen(person);
            }
        }

        public void Loeschen(string telefonnummer)
        {
            Person? person = Finden(telefonnummer.Trim());

            if (person == null)
            {
                throw new Exception("Es gibt keine Person mit dieser Telefonnummer.");
            }

            _personen.Remove(person);

            if (_datenbank != null)
            {
                _datenbank.Loeschen(person.Telefonnummer);
            }
        }

        // Die Telefonnummer bleibt gleich, alles andere wird geändert
        public void Aktualisieren(Person person)
        {
            Pruefen(person);

            Person? altePerson = Finden(person.Telefonnummer);

            if (altePerson == null)
            {
                throw new Exception("Es gibt keine Person mit dieser Telefonnummer.");
            }

            altePerson.Vorname = person.Vorname;
            altePerson.Nachname = person.Nachname;
            altePerson.Email = person.Email;
            altePerson.Klasse = person.Klasse;
            altePerson.Interessen = person.Interessen;

            if (_datenbank != null)
            {
                _datenbank.Aendern(altePerson);
            }
        }

        // Sucht in Name, Klasse und Interessen, Groß/Klein ist egal
        public List<Person> Suchen(string begriff)
        {
            begriff = begriff.Trim().ToLower();

            if (begriff == "")
            {
                return _personen;
            }

            List<Person> treffer = new List<Person>();

            foreach (Person person in _personen)
            {
                string name = (person.Vorname + " " + person.Nachname).ToLower();

                if (name.Contains(begriff) || person.Klasse.ToLower().Contains(begriff)
                    || person.Interessen.ToLower().Contains(begriff))
                {
                    treffer.Add(person);
                }
            }

            return treffer;
        }

        // gibt null zurück wenn es die Nummer nicht gibt
        private Person? Finden(string telefonnummer)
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

        // Leerzeichen am Rand entfernen und Eingaben prüfen
        private void Pruefen(Person person)
        {
            person.Vorname = person.Vorname.Trim();
            person.Nachname = person.Nachname.Trim();
            person.Email = person.Email.Trim();
            person.Telefonnummer = person.Telefonnummer.Trim();
            person.Klasse = person.Klasse.Trim();
            person.Interessen = person.Interessen.Trim();

            if (person.Vorname == "")
            {
                throw new Exception("Der Vorname darf nicht leer sein.");
            }

            if (person.Nachname == "")
            {
                throw new Exception("Der Nachname darf nicht leer sein.");
            }

            if (!EmailIstGueltig(person.Email))
            {
                throw new Exception("Die E-Mail ist ungültig (z. B. name@schule.at).");
            }

            if (!TelefonIstGueltig(person.Telefonnummer))
            {
                throw new Exception("Die Telefonnummer ist ungültig (mindestens 6 Ziffern).");
            }
        }

        // einfache Prüfung ohne Regex
        private bool EmailIstGueltig(string email)
        {
            int atStelle = email.IndexOf('@');
            int punktStelle = email.LastIndexOf('.');

            // kein @ oder @ ganz am Anfang
            if (atStelle < 1)
            {
                return false;
            }

            // mehr als ein @ oder ein Leerzeichen
            if (atStelle != email.LastIndexOf('@') || email.Contains(" "))
            {
                return false;
            }

            // nach dem @ braucht es Text, dann einen Punkt, dann wieder Text
            if (punktStelle < atStelle + 2 || punktStelle == email.Length - 1)
            {
                return false;
            }

            return true;
        }

        private bool TelefonIstGueltig(string telefon)
        {
            int ziffern = 0;

            foreach (char zeichen in telefon)
            {
                if (char.IsDigit(zeichen))
                {
                    ziffern++;
                }
                else if (zeichen != '+' && zeichen != '-' && zeichen != '/' && zeichen != ' ')
                {
                    return false;
                }
            }

            // weniger als 6 Ziffern ist keine echte Nummer
            return ziffern >= 6;
        }
    }
}
