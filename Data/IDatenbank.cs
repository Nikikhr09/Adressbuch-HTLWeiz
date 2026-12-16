namespace AdressbuchHTL.Data
{
    // Was jede Datenbank fürs Adressbuch können muss.
    // Im Unterricht: Interface = nur die Methoden, ohne Code.
    public interface IDatenbank
    {
        // Rückgabe: alle gespeicherten Personen
        List<Person> AlleLaden();

        // speichert eine neue Person
        void Einfuegen(Person person);

        // ändert die Person mit der gleichen Telefonnummer
        void Aendern(Person person);

        // löscht die Person mit dieser Telefonnummer
        void Loeschen(string telefonnummer);
    }
}
