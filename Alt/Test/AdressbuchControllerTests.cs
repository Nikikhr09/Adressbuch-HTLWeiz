using AdressbuchHTL.Controller;
using AdressbuchHTL.Models;

namespace AdressbuchHTL.Tests
{
    public class AdressbuchControllerTests
    {
        // Die Tests verwenden das Adressbuch im Arbeitsspeicher, also ohne Datenbank
        private AdressbuchController _controller = new AdressbuchController(new Adressbuch());

        [Fact]
        public void Hinzufuegen_GueltigePerson_WirdBeimLadenGefunden()
        {
            _controller.Hinzufuegen(TestDaten.Anna());

            List<Person> personen = _controller.Laden();

            Assert.Single(personen);
            Assert.Equal("Anna", personen[0].Vorname);
            Assert.Equal("anna.huber@schule.at", personen[0].Email);
        }

        [Fact]
        public void Hinzufuegen_ErsterEintrag_WirdUeberSucheGefunden()
        {
            _controller.Hinzufuegen(TestDaten.Anna());

            List<Person> treffer = _controller.Suchen("Fußball");

            Assert.Single(treffer);
            Assert.Equal("Anna", treffer[0].Vorname);
        }

        [Fact]
        public void Hinzufuegen_EingabenMitLeerzeichen_WerdenGetrimmt()
        {
            Person person = TestDaten.Anna();
            person.Vorname = "  Anna  ";
            person.Telefonnummer = " +43 664 1234567 ";

            _controller.Hinzufuegen(person);

            Person gespeichert = _controller.Laden()[0];
            Assert.Equal("Anna", gespeichert.Vorname);
            Assert.Equal("+43 664 1234567", gespeichert.Telefonnummer);
        }

        [Fact]
        public void Hinzufuegen_UngueltigeEmail_WirftArgumentException()
        {
            Person person = TestDaten.Anna();
            person.Email = "keine-email";

            Assert.Throws<ArgumentException>(() => _controller.Hinzufuegen(person));
            Assert.Empty(_controller.Laden());
        }

        [Fact]
        public void Hinzufuegen_LeererName_WirftArgumentException()
        {
            Person person = TestDaten.Anna();
            person.Vorname = "";

            Assert.Throws<ArgumentException>(() => _controller.Hinzufuegen(person));
        }

        [Fact]
        public void Hinzufuegen_GleicheTelefonnummerZweimal_WirftInvalidOperationException()
        {
            _controller.Hinzufuegen(TestDaten.Anna());

            Person doppelt = TestDaten.Ben();
            doppelt.Telefonnummer = TestDaten.Anna().Telefonnummer;

            Assert.Throws<InvalidOperationException>(() => _controller.Hinzufuegen(doppelt));
            Assert.Single(_controller.Laden());
        }

        [Fact]
        public void Laden_MehrerePersonen_SortiertNachNachname()
        {
            _controller.Hinzufuegen(TestDaten.Anna());
            _controller.Hinzufuegen(TestDaten.Ben());

            List<Person> personen = _controller.Laden();

            Assert.Equal("Gruber", personen[0].Nachname);
            Assert.Equal("Huber", personen[1].Nachname);
        }

        [Fact]
        public void Loeschen_VorhandenePerson_WirdEntfernt()
        {
            _controller.Hinzufuegen(TestDaten.Anna());
            _controller.Hinzufuegen(TestDaten.Ben());

            _controller.Loeschen(TestDaten.Anna().Telefonnummer);

            List<Person> personen = _controller.Laden();
            Assert.Single(personen);
            Assert.Equal("Ben", personen[0].Vorname);
        }

        [Fact]
        public void Loeschen_UnbekannteTelefonnummer_WirftInvalidOperationException()
        {
            Assert.Throws<InvalidOperationException>(() => _controller.Loeschen("000000"));
        }

        [Fact]
        public void Aktualisieren_VorhandenePerson_AendertDieDaten()
        {
            _controller.Hinzufuegen(TestDaten.Anna());

            Person geaendert = TestDaten.Anna();
            geaendert.Klasse = "4AHIT";
            geaendert.Interessen = "Schach";
            _controller.Aktualisieren(geaendert);

            Person gespeichert = _controller.Laden()[0];
            Assert.Equal("4AHIT", gespeichert.Klasse);
            Assert.Equal("Schach", gespeichert.Interessen);
        }

        [Fact]
        public void Aktualisieren_UnbekanntePerson_WirftInvalidOperationException()
        {
            Assert.Throws<InvalidOperationException>(() => _controller.Aktualisieren(TestDaten.Anna()));
        }

        [Fact]
        public void Aktualisieren_UngueltigeEmail_WirftArgumentExceptionUndAendertNichts()
        {
            _controller.Hinzufuegen(TestDaten.Anna());

            Person geaendert = TestDaten.Anna();
            geaendert.Email = "kaputt";

            Assert.Throws<ArgumentException>(() => _controller.Aktualisieren(geaendert));
            Assert.Equal("anna.huber@schule.at", _controller.Laden()[0].Email);
        }

        [Fact]
        public void Suchen_OhneBegriff_LiefertAllePersonen()
        {
            _controller.Hinzufuegen(TestDaten.Anna());
            _controller.Hinzufuegen(TestDaten.Ben());

            Assert.Equal(2, _controller.Suchen("").Count);
        }
    }
}
