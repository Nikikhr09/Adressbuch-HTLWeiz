namespace AdressbuchHTL.Data
{
    // Was jede Datenbank fürs Adressbuch können muss.
    // Im Unterricht: Interface = nur die Methoden, ohne Code.
    public interface IDatenbank
    {
        List<Person> AlleLaden();

        void Einfuegen(Person person);

        void Aendern(Person person);

        void Loeschen(string telefonnummer);
    }
}
