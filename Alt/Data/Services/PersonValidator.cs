using AdressbuchHTL.Models;

namespace AdressbuchHTL.Services
{
    public class PersonValidator
    {
        // Prüft die Eingaben und gibt eine Liste mit allen Fehlern zurück.
        // Ist die Liste leer, ist alles in Ordnung.
        // Die maximalen Längen passen zu den Spalten in der Datenbank.
        public static List<string> Pruefen(Person person)
        {
            List<string> fehler = new List<string>();

            if (person.Vorname == "")
            {
                fehler.Add("Vorname darf nicht leer sein.");
            }
            else if (person.Vorname.Length > 50)
            {
                fehler.Add("Vorname darf höchstens 50 Zeichen lang sein.");
            }

            if (person.Nachname == "")
            {
                fehler.Add("Nachname darf nicht leer sein.");
            }
            else if (person.Nachname.Length > 50)
            {
                fehler.Add("Nachname darf höchstens 50 Zeichen lang sein.");
            }

            if (person.Email == "")
            {
                fehler.Add("E-Mail darf nicht leer sein.");
            }
            else if (!EmailGueltig(person.Email))
            {
                fehler.Add("E-Mail ist ungültig (zum Beispiel name@schule.at).");
            }
            else if (person.Email.Length > 100)
            {
                fehler.Add("E-Mail darf höchstens 100 Zeichen lang sein.");
            }

            if (person.Telefonnummer == "")
            {
                fehler.Add("Telefonnummer darf nicht leer sein.");
            }
            else if (!TelefonGueltig(person.Telefonnummer))
            {
                fehler.Add("Telefonnummer ist ungültig (nur Ziffern, +, -, / und Leerzeichen, mindestens 6 Ziffern).");
            }
            else if (person.Telefonnummer.Length > 20)
            {
                fehler.Add("Telefonnummer darf höchstens 20 Zeichen lang sein.");
            }

            if (person.Klasse.Length > 20)
            {
                fehler.Add("Klasse darf höchstens 20 Zeichen lang sein.");
            }

            if (person.Interessen.Length > 255)
            {
                fehler.Add("Interessen dürfen höchstens 255 Zeichen lang sein.");
            }

            return fehler;
        }

        private static bool EmailGueltig(string email)
        {
            int at = email.IndexOf('@');

            // genau ein @, nicht am Anfang, keine Leerzeichen
            if (at <= 0 || at != email.LastIndexOf('@') || email.Contains(' '))
            {
                return false;
            }

            // nach dem @ muss ein Punkt kommen, mit mindestens einem Zeichen dazwischen
            int punkt = email.IndexOf('.', at);

            if (punkt < at + 2 || email.EndsWith("."))
            {
                return false;
            }

            return true;
        }

        private static bool TelefonGueltig(string telefon)
        {
            int ziffern = 0;

            for (int i = 0; i < telefon.Length; i++)
            {
                char zeichen = telefon[i];

                if (char.IsDigit(zeichen))
                {
                    ziffern++;
                }
                else if (zeichen == '+' && i == 0)
                {
                    // + ist nur am Anfang erlaubt
                }
                else if (zeichen != ' ' && zeichen != '/' && zeichen != '-')
                {
                    return false;
                }
            }

            return ziffern >= 6;
        }
    }
}
