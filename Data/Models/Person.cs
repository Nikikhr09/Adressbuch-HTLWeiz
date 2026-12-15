namespace AdressbuchHTL.Data
{
    // Eine Person im Adressbuch. Die Telefonnummer gibt es nur einmal.
    public class Person
    {
        public string Vorname { get; set; } = "";

        public string Nachname { get; set; } = "";

        public string Email { get; set; } = "";

        public string Telefonnummer { get; set; } = "";

        public string Klasse { get; set; } = "";

        public string Interessen { get; set; } = "";
    }
}
