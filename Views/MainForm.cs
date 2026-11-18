using System;
using System.Windows.Forms;
using AdressbuchHTL.Controller;
using AdressbuchHTL.Models;

namespace AdressbuchHTL
{
    public partial class MainForm : Form
    {
        private AdressbuchController controller;

        public MainForm()
        {
            InitializeComponent();

            controller = new AdressbuchController();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            AktualisiereListe();
        }

        private void AktualisiereListe()
        {
            lstPersonen.DataSource = null;
            lstPersonen.DataSource =
                controller.Adressbuch.Personen;

            lstPersonen.DisplayMember =
                "VollerName";
        }

        private void btnHinzufuegen_Click(
            object sender,
            EventArgs e)
        {
            Person person = new Person();

            person.Id =
                controller.Adressbuch.Personen.Count + 1;

            person.Vorname = txtVorname.Text;
            person.Nachname = txtNachname.Text;
            person.Email = txtEmail.Text;
            person.Telefonnummer = txtTelefon.Text;
            person.Klasse = txtKlasse.Text;

            controller.PersonHinzufuegen(person);

            AktualisiereListe();

            txtVorname.Clear();
            txtNachname.Clear();
            txtEmail.Clear();
            txtTelefon.Clear();
            txtKlasse.Clear();
        }

        private void btnLoeschen_Click(
            object sender,
            EventArgs e)
        {
            if (lstPersonen.SelectedItem is Person person)
            {
                controller.PersonLoeschen(person.Id);
                AktualisiereListe();
            }
        }
    }
}