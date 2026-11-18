using System.Collections.Generic;

namespace AdressbuchHTL.Models
{
    public class Person
    {
        public int Id { get; set; }

        public string Vorname { get; set; }

        public string Nachname { get; set; }

        public string Email { get; set; }

        public string Telefonnummer { get; set; }

        public string Klasse { get; set; }

        public List<string> Interessen { get; set; }

        public Person()
        {
            Interessen = new List<string>();
        }

        public string VollerName
        {
            get { return Vorname + " " + Nachname; }
        }
    }
}