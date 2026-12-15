using AdressbuchHTL.Models;
using AdressbuchHTL.Services;

namespace AdressbuchHTL.Tests
{
    public class PersonValidatorTests
    {
        [Fact]
        public void Pruefen_GueltigePerson_KeineFehler()
        {
            List<string> fehler = PersonValidator.Pruefen(TestDaten.Anna());

            Assert.Empty(fehler);
        }

        [Fact]
        public void Pruefen_KlasseUndInteressenLeer_KeineFehler()
        {
            Person person = TestDaten.Anna();
            person.Klasse = "";
            person.Interessen = "";

            Assert.Empty(PersonValidator.Pruefen(person));
        }

        [Fact]
        public void Pruefen_LeererVorname_Fehler()
        {
            Person person = TestDaten.Anna();
            person.Vorname = "";

            List<string> fehler = PersonValidator.Pruefen(person);

            Assert.Single(fehler);
            Assert.Contains("Vorname", fehler[0]);
        }

        [Fact]
        public void Pruefen_LeererNachname_Fehler()
        {
            Person person = TestDaten.Anna();
            person.Nachname = "";

            List<string> fehler = PersonValidator.Pruefen(person);

            Assert.Single(fehler);
            Assert.Contains("Nachname", fehler[0]);
        }

        [Theory]
        [InlineData("anna.huber")]
        [InlineData("anna@")]
        [InlineData("@schule.at")]
        [InlineData("anna@schule")]
        [InlineData("anna huber@schule.at")]
        public void Pruefen_UngueltigeEmail_Fehler(string email)
        {
            Person person = TestDaten.Anna();
            person.Email = email;

            List<string> fehler = PersonValidator.Pruefen(person);

            Assert.Single(fehler);
            Assert.Contains("E-Mail", fehler[0]);
        }

        [Fact]
        public void Pruefen_LeereEmail_Fehler()
        {
            Person person = TestDaten.Anna();
            person.Email = "";

            Assert.Single(PersonValidator.Pruefen(person));
        }

        [Theory]
        [InlineData("+43 664 1234567")]
        [InlineData("0664/1234567")]
        [InlineData("0660-7654321")]
        [InlineData("123456")]
        public void Pruefen_GueltigeTelefonnummer_KeineFehler(string telefon)
        {
            Person person = TestDaten.Anna();
            person.Telefonnummer = telefon;

            Assert.Empty(PersonValidator.Pruefen(person));
        }

        [Theory]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("12345")]
        [InlineData("0664 12a4567")]
        [InlineData("++43 664 1234567")]
        public void Pruefen_UngueltigeTelefonnummer_Fehler(string telefon)
        {
            Person person = TestDaten.Anna();
            person.Telefonnummer = telefon;

            List<string> fehler = PersonValidator.Pruefen(person);

            Assert.Single(fehler);
            Assert.Contains("Telefonnummer", fehler[0]);
        }

        [Fact]
        public void Pruefen_ZuLangeFelder_FehlerFuerJedesFeld()
        {
            Person person = TestDaten.Anna();
            person.Vorname = new string('a', 51);
            person.Klasse = new string('b', 21);
            person.Interessen = new string('c', 256);

            Assert.Equal(3, PersonValidator.Pruefen(person).Count);
        }

        [Fact]
        public void Pruefen_LeerePerson_VierFehler()
        {
            Person person = new Person();

            Assert.Equal(4, PersonValidator.Pruefen(person).Count);
        }
    }
}
