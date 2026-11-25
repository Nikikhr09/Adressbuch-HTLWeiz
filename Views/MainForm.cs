using AdressbuchHTL.Controller;
using AdressbuchHTL.Models;

namespace AdressbuchHTL
{
    public partial class MainForm : Form
    {
        private readonly AdressbuchController
            controller;

        public MainForm()
        {
            InitializeComponent();

            controller =
                new AdressbuchController();
        }

        private void MainForm_Load(
            object sender,
            EventArgs e)
        {
            PersonenAnzeigen();
        }

        private void PersonenAnzeigen()
        {
            dgvPersonen.DataSource = null;
            dgvPersonen.DataSource =
                controller.Laden();
        }

        private void btnHinzufuegen_Click(
            object sender,
            EventArgs e)
        {
            Person person =
                new Person
                {
                    Vorname =
                        txtVorname.Text,

                    Nachname =
                        txtNachname.Text,

                    Telefonnummer =
                        txtTelefonnummer.Text,

                    Interessen =
                        txtInteressen.Text,

                    Klasse =
                        txtKlasse.Text
                };

            controller.Hinzufuegen(person);

            PersonenAnzeigen();
        }

        private void btnLoeschen_Click(
            object sender,
            EventArgs e)
        {
            if (dgvPersonen.CurrentRow != null)
            {
                string telefonnummer =
                    dgvPersonen
                    .CurrentRow
                    .Cells["Telefonnummer"]
                    .Value
                    .ToString();

                controller.Loeschen(
                    telefonnummer);

                PersonenAnzeigen();
            }
        }
    }
}