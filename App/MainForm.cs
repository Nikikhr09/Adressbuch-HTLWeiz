using AdressbuchHTL.Data;

namespace AdressbuchHTL
{
    public partial class MainForm : Form
    {
        // Die Datenbank liegt im Projektordner App.
        // Das Programm läuft in App\bin\Debug\net10.0-windows, deshalb 3 Ordner nach oben.
        // (Pfad mit KI rausgefunden)
        private string _pfad = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "adressbuch.db"));

        private Adressbuch _adressbuch;

        // Die Personen, die gerade in der Tabelle angezeigt werden
        private List<Person> _angezeigt = new List<Person>();

        public MainForm()
        {
            InitializeComponent();
            _adressbuch = new Adressbuch(_pfad);
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            Anzeigen();
        }

        private void Anzeigen()
        {
            _angezeigt = _adressbuch.Suchen(txtSuche.Text);

            // zuerst null, sonst aktualisiert sich die Tabelle nicht
            dgvPersonen.DataSource = null;
            dgvPersonen.DataSource = _angezeigt;

            lblStatus.Text = _angezeigt.Count + " Einträge | Datenbank: " + _pfad;
        }

        private Person EingabeLesen()
        {
            Person person = new Person();
            person.Vorname = txtVorname.Text;
            person.Nachname = txtNachname.Text;
            person.Email = txtEmail.Text;
            person.Telefonnummer = txtTelefonnummer.Text;
            person.Klasse = txtKlasse.Text;
            person.Interessen = txtInteressen.Text;
            return person;
        }

        private void FelderLeeren()
        {
            txtVorname.Text = "";
            txtNachname.Text = "";
            txtEmail.Text = "";
            txtTelefonnummer.Text = "";
            txtKlasse.Text = "";
            txtInteressen.Text = "";
            txtTelefonnummer.ReadOnly = false;
        }

        private void btnHinzufuegen_Click(object? sender, EventArgs e)
        {
            try
            {
                _adressbuch.Hinzufuegen(EingabeLesen());
                FelderLeeren();
                Anzeigen();
            }
            catch (Exception ex)
            {
                // Fehlertext kommt aus Pruefen() im Adressbuch
                MessageBox.Show(ex.Message, "Fehler");
            }
        }

        private void btnAktualisieren_Click(object? sender, EventArgs e)
        {
            try
            {
                _adressbuch.Aktualisieren(EingabeLesen());
                Anzeigen();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler");
            }
        }

        private void btnLoeschen_Click(object? sender, EventArgs e)
        {
            if (dgvPersonen.CurrentRow == null)
            {
                MessageBox.Show("Bitte zuerst eine Person auswählen.", "Hinweis");
                return;
            }

            Person person = _angezeigt[dgvPersonen.CurrentRow.Index];

            DialogResult antwort = MessageBox.Show(person.Vorname + " " + person.Nachname + " wirklich löschen?",
                "Löschen", MessageBoxButtons.YesNo);

            if (antwort == DialogResult.Yes)
            {
                _adressbuch.Loeschen(person.Telefonnummer);
                FelderLeeren();
                Anzeigen();
            }
        }

        private void btnLeeren_Click(object? sender, EventArgs e)
        {
            FelderLeeren();
        }

        private void txtSuche_TextChanged(object? sender, EventArgs e)
        {
            Anzeigen();
        }

        // Klick auf eine Zeile: Daten in die Felder übernehmen
        private void dgvPersonen_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            // Klick auf die Überschrift ignorieren
            if (e.RowIndex < 0)
            {
                return;
            }

            Person person = _angezeigt[e.RowIndex];

            txtVorname.Text = person.Vorname;
            txtNachname.Text = person.Nachname;
            txtEmail.Text = person.Email;
            txtTelefonnummer.Text = person.Telefonnummer;
            txtKlasse.Text = person.Klasse;
            txtInteressen.Text = person.Interessen;

            // Die Telefonnummer ist der Schlüssel und darf nicht geändert werden
            txtTelefonnummer.ReadOnly = true;
        }
    }
}
