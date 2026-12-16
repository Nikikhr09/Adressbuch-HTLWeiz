using AdressbuchHTL.Data;
using Microsoft.Data.Sqlite;

namespace AdressbuchHTL.Tests
{
    public class AdressbuchTests
    {
        // Testperson Anna, Rückgabe: fertig ausgefüllte Person
        private Person Anna()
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

        // Testperson Ben, Rückgabe: fertig ausgefüllte Person
        private Person Ben()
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

        // ---------- Hinzufügen ----------

        // gültige Person ist danach in der Liste
        [Fact]
        public void Hinzufuegen_GueltigePerson_WirdGefunden()
        {
            Adressbuch adressbuch = new Adressbuch();

            adressbuch.Hinzufuegen(Anna());

            List<Person> personen = adressbuch.AllePersonen();
            Assert.Single(personen);
            Assert.Equal("Anna", personen[0].Vorname);
            Assert.Equal("anna.huber@schule.at", personen[0].Email);
        }

        // Leerzeichen am Rand werden weggeschnitten
        [Fact]
        public void Hinzufuegen_LeerzeichenAmRand_WerdenEntfernt()
        {
            Adressbuch adressbuch = new Adressbuch();
            Person person = Anna();
            person.Vorname = "  Anna  ";

            adressbuch.Hinzufuegen(person);

            Assert.Equal("Anna", adressbuch.AllePersonen()[0].Vorname);
        }

        // ohne Vorname muss ein Fehler kommen
        [Fact]
        public void Hinzufuegen_LeererVorname_WirftFehler()
        {
            Adressbuch adressbuch = new Adressbuch();
            Person person = Anna();
            person.Vorname = "";

            Assert.Throws<Exception>(() => adressbuch.Hinzufuegen(person));
            Assert.Empty(adressbuch.AllePersonen());
        }

        // ohne Nachname muss ein Fehler kommen
        [Fact]
        public void Hinzufuegen_LeererNachname_WirftFehler()
        {
            Adressbuch adressbuch = new Adressbuch();
            Person person = Anna();
            person.Nachname = "";

            Assert.Throws<Exception>(() => adressbuch.Hinzufuegen(person));
        }

        // email = verschiedene falsche E-Mails, jede muss einen Fehler werfen
        [Theory]
        [InlineData("anna.huber")]
        [InlineData("anna@")]
        [InlineData("@schule.at")]
        [InlineData("anna@schule")]
        [InlineData("anna huber@schule.at")]
        [InlineData("")]
        public void Hinzufuegen_UngueltigeEmail_WirftFehler(string email)
        {
            Adressbuch adressbuch = new Adressbuch();
            Person person = Anna();
            person.Email = email;

            Assert.Throws<Exception>(() => adressbuch.Hinzufuegen(person));
            Assert.Empty(adressbuch.AllePersonen());
        }

        // telefon = falsche Nummern, jede muss einen Fehler werfen
        [Theory]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("12345")]
        [InlineData("0664 12a4567")]
        public void Hinzufuegen_UngueltigeTelefonnummer_WirftFehler(string telefon)
        {
            Adressbuch adressbuch = new Adressbuch();
            Person person = Anna();
            person.Telefonnummer = telefon;

            Assert.Throws<Exception>(() => adressbuch.Hinzufuegen(person));
        }

        // telefon = richtige Nummern in verschiedenen Schreibweisen
        [Theory]
        [InlineData("+43 664 1234567")]
        [InlineData("0664/1234567")]
        [InlineData("0660-7654321")]
        public void Hinzufuegen_GueltigeTelefonnummer_WirdAkzeptiert(string telefon)
        {
            Adressbuch adressbuch = new Adressbuch();
            Person person = Anna();
            person.Telefonnummer = telefon;

            adressbuch.Hinzufuegen(person);

            Assert.Single(adressbuch.AllePersonen());
        }

        // die gleiche Telefonnummer zweimal geht nicht
        [Fact]
        public void Hinzufuegen_GleicheTelefonnummerZweimal_WirftFehler()
        {
            Adressbuch adressbuch = new Adressbuch();
            adressbuch.Hinzufuegen(Anna());

            Person doppelt = Ben();
            doppelt.Telefonnummer = Anna().Telefonnummer;

            Assert.Throws<Exception>(() => adressbuch.Hinzufuegen(doppelt));
            Assert.Single(adressbuch.AllePersonen());
        }

        // ---------- Löschen ----------

        // nach dem Löschen von Anna ist nur noch Ben da
        [Fact]
        public void Loeschen_VorhandenePerson_WirdEntfernt()
        {
            Adressbuch adressbuch = new Adressbuch();
            adressbuch.Hinzufuegen(Anna());
            adressbuch.Hinzufuegen(Ben());

            adressbuch.Loeschen(Anna().Telefonnummer);

            List<Person> personen = adressbuch.AllePersonen();
            Assert.Single(personen);
            Assert.Equal("Ben", personen[0].Vorname);
        }

        // Nummer die es nicht gibt -> Fehler
        [Fact]
        public void Loeschen_UnbekannteTelefonnummer_WirftFehler()
        {
            Adressbuch adressbuch = new Adressbuch();

            Assert.Throws<Exception>(() => adressbuch.Loeschen("000000"));
        }

        // ---------- Aktualisieren ----------

        // Klasse und Interessen werden geändert
        [Fact]
        public void Aktualisieren_VorhandenePerson_AendertDieDaten()
        {
            Adressbuch adressbuch = new Adressbuch();
            adressbuch.Hinzufuegen(Anna());

            Person geaendert = Anna();
            geaendert.Klasse = "4AHIT";
            geaendert.Interessen = "Schach";
            adressbuch.Aktualisieren(geaendert);

            Person gespeichert = adressbuch.AllePersonen()[0];
            Assert.Equal("4AHIT", gespeichert.Klasse);
            Assert.Equal("Schach", gespeichert.Interessen);
        }

        // Person die es nicht gibt -> Fehler
        [Fact]
        public void Aktualisieren_UnbekanntePerson_WirftFehler()
        {
            Adressbuch adressbuch = new Adressbuch();

            Assert.Throws<Exception>(() => adressbuch.Aktualisieren(Anna()));
        }

        // bei falscher E-Mail bleibt die alte gespeichert
        [Fact]
        public void Aktualisieren_UngueltigeEmail_WirftFehlerUndAendertNichts()
        {
            Adressbuch adressbuch = new Adressbuch();
            adressbuch.Hinzufuegen(Anna());

            Person geaendert = Anna();
            geaendert.Email = "kaputt";

            Assert.Throws<Exception>(() => adressbuch.Aktualisieren(geaendert));
            Assert.Equal("anna.huber@schule.at", adressbuch.AllePersonen()[0].Email);
        }

        // ---------- Suchen ----------

        // Rückgabe: Adressbuch mit Anna und Ben (für die Such-Tests)
        private Adressbuch AdressbuchMitZweiPersonen()
        {
            Adressbuch adressbuch = new Adressbuch();
            adressbuch.Hinzufuegen(Anna());
            adressbuch.Hinzufuegen(Ben());
            return adressbuch;
        }

        // begriff = leer oder nur Leerzeichen, dann kommen alle
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Suchen_OhneBegriff_LiefertAllePersonen(string begriff)
        {
            Adressbuch adressbuch = AdressbuchMitZweiPersonen();

            Assert.Equal(2, adressbuch.Suchen(begriff).Count);
        }

        // Suche nach dem Vornamen
        [Fact]
        public void Suchen_NachVorname_FindetPerson()
        {
            List<Person> treffer = AdressbuchMitZweiPersonen().Suchen("anna");

            Assert.Single(treffer);
            Assert.Equal("Huber", treffer[0].Nachname);
        }

        // Groß/Kleinschreibung ist bei der Suche egal
        [Fact]
        public void Suchen_NachNachname_IgnoriertGrossKleinschreibung()
        {
            List<Person> treffer = AdressbuchMitZweiPersonen().Suchen("GRUBER");

            Assert.Single(treffer);
            Assert.Equal("Ben", treffer[0].Vorname);
        }

        // Suche nach der Klasse
        [Fact]
        public void Suchen_NachKlasse_FindetPerson()
        {
            List<Person> treffer = AdressbuchMitZweiPersonen().Suchen("1bhit");

            Assert.Single(treffer);
            Assert.Equal("Ben", treffer[0].Vorname);
        }

        // Suche nach einem Interesse
        [Fact]
        public void Suchen_NachInteresse_FindetPerson()
        {
            List<Person> treffer = AdressbuchMitZweiPersonen().Suchen("programmieren");

            Assert.Single(treffer);
            Assert.Equal("Anna", treffer[0].Vorname);
        }

        // nichts passt -> leere Liste
        [Fact]
        public void Suchen_KeinTreffer_LiefertLeereListe()
        {
            Assert.Empty(AdressbuchMitZweiPersonen().Suchen("Schach"));
        }

        // ---------- Datenbank (echte SQLite-Datei im Temp-Ordner) ----------
        // Die Datenbank-Tests haben wir mit Hilfe von KI geschrieben.

        // Rückgabe: Pfad zu einer neuen Datenbank-Datei im Temp-Ordner
        private string NeuerDatenbankPfad()
        {
            // Guid = zufälliger Name, damit sich die Tests nicht in die Quere kommen
            return Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".db");
        }

        // pfad = Test-Datenbank, die wieder gelöscht wird
        private void DatenbankLoeschen(string pfad)
        {
            // sonst ist die Datei unter Windows noch gesperrt
            SqliteConnection.ClearAllPools();
            File.Delete(pfad);
        }

        // gespeicherte Personen sind nach dem Neuladen noch da
        [Fact]
        public void Datenbank_NachNeuemStart_SindDieEintraegeNochDa()
        {
            string pfad = NeuerDatenbankPfad();

            try
            {
                Adressbuch erstes = new Adressbuch(pfad);
                erstes.Hinzufuegen(Anna());
                erstes.Hinzufuegen(Ben());

                // neues Adressbuch mit derselben Datei = Programm wurde neu gestartet
                Adressbuch zweites = new Adressbuch(pfad);

                Assert.Equal(2, zweites.AllePersonen().Count);

                List<Person> treffer = zweites.Suchen("Anna");
                Assert.Single(treffer);
                Assert.Equal("Fußball, Programmieren", treffer[0].Interessen);
                Assert.Equal("anna.huber@schule.at", treffer[0].Email);
            }
            finally
            {
                DatenbankLoeschen(pfad);
            }
        }

        // gelöschte Person ist auch nach dem Neuladen weg
        [Fact]
        public void Datenbank_NachLoeschen_FehltDiePersonAuchNachNeuladen()
        {
            string pfad = NeuerDatenbankPfad();

            try
            {
                Adressbuch erstes = new Adressbuch(pfad);
                erstes.Hinzufuegen(Anna());
                erstes.Hinzufuegen(Ben());
                erstes.Loeschen(Anna().Telefonnummer);

                Adressbuch zweites = new Adressbuch(pfad);

                Assert.Single(zweites.AllePersonen());
                Assert.Equal("Ben", zweites.AllePersonen()[0].Vorname);
            }
            finally
            {
                DatenbankLoeschen(pfad);
            }
        }

        // Änderung ist auch nach dem Neuladen gespeichert
        [Fact]
        public void Datenbank_NachAktualisieren_BleibtDieAenderungErhalten()
        {
            string pfad = NeuerDatenbankPfad();

            try
            {
                Adressbuch erstes = new Adressbuch(pfad);
                erstes.Hinzufuegen(Anna());

                Person geaendert = Anna();
                geaendert.Klasse = "4AHIT";
                erstes.Aktualisieren(geaendert);

                Adressbuch zweites = new Adressbuch(pfad);

                Assert.Equal("4AHIT", zweites.AllePersonen()[0].Klasse);
            }
            finally
            {
                DatenbankLoeschen(pfad);
            }
        }
    }
}
