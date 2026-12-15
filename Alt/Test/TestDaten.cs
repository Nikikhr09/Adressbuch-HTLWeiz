using AdressbuchHTL.Models;

namespace AdressbuchHTL.Tests
{
    public class TestDaten
    {
        public static Person Anna()
        {
            Person person = new Person();

            person.Vorname = "Anna";
            person.Nachname = "Huber";
            person.Email = "anna.huber@schule.at";
            person.Telefonnummer = "+43 664 1234567";
            person.Klasse = "3AHIT";
            person.Interessen = "Fußball, Programmieren";

            return person;
        }

        public static Person Ben()
        {
            Person person = new Person();

            person.Vorname = "Ben";
            person.Nachname = "Gruber";
            person.Email = "ben.gruber@schule.at";
            person.Telefonnummer = "0660 7654321";
            person.Klasse = "1BHIT";
            person.Interessen = "Gaming, Musik";

            return person;
        }
    }
}
