using AdressbuchHTL.Models;
using AdressbuchHTL.Services;

namespace AdressbuchHTL.Tests
{
    public class SuchServiceTests
    {
        private SuchService _suche = new SuchService();

        private List<Person> Personen()
        {
            List<Person> personen = new List<Person>();
            personen.Add(TestDaten.Anna());
            personen.Add(TestDaten.Ben());
            return personen;
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Suche_LeererBegriff_LiefertAllePersonen(string begriff)
        {
            Assert.Equal(2, _suche.Suche(Personen(), begriff).Count);
        }

        [Fact]
        public void Suche_NachVorname_FindetPerson()
        {
            List<Person> treffer = _suche.Suche(Personen(), "anna");

            Assert.Single(treffer);
            Assert.Equal("Huber", treffer[0].Nachname);
        }

        [Fact]
        public void Suche_NachNachname_IgnoriertGrossKleinschreibung()
        {
            List<Person> treffer = _suche.Suche(Personen(), "GRUBER");

            Assert.Single(treffer);
            Assert.Equal("Ben", treffer[0].Vorname);
        }

        [Fact]
        public void Suche_NachVollemNamen_FindetPerson()
        {
            List<Person> treffer = _suche.Suche(Personen(), "Anna Huber");

            Assert.Single(treffer);
        }

        [Fact]
        public void Suche_NachKlasse_FindetPerson()
        {
            List<Person> treffer = _suche.Suche(Personen(), "1bhit");

            Assert.Single(treffer);
            Assert.Equal("Ben", treffer[0].Vorname);
        }

        [Fact]
        public void Suche_NachInteresse_FindetPerson()
        {
            List<Person> treffer = _suche.Suche(Personen(), "programmieren");

            Assert.Single(treffer);
            Assert.Equal("Anna", treffer[0].Vorname);
        }

        [Fact]
        public void Suche_GemeinsamerBegriff_FindetMehrerePersonen()
        {
            Assert.Equal(2, _suche.Suche(Personen(), "hit").Count);
        }

        [Fact]
        public void Suche_KeinTreffer_LiefertLeereListe()
        {
            Assert.Empty(_suche.Suche(Personen(), "Schach"));
        }
    }
}
