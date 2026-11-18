using System.Collections.Generic;

namespace AdressbuchHTL.Models
{
    public class Adressbuch
    {
        public List<Person> Personen { get; set; }

        public Adressbuch()
        {
            Personen = new List<Person>();
        }

        public void PersonHinzufuegen(Person person)
        {
            Personen.Add(person);
        }

        public void PersonEntfernen(int id)
        {
            Personen.RemoveAll(p => p.Id == id);
        }
    }
}