#nullable disable

namespace AdressbuchHTL
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblVorname = new Label();
            lblNachname = new Label();
            lblEmail = new Label();
            lblTelefonnummer = new Label();
            lblKlasse = new Label();
            lblInteressen = new Label();
            lblSuche = new Label();
            lblStatus = new Label();
            txtVorname = new TextBox();
            txtNachname = new TextBox();
            txtEmail = new TextBox();
            txtTelefonnummer = new TextBox();
            txtKlasse = new TextBox();
            txtInteressen = new TextBox();
            txtSuche = new TextBox();
            btnHinzufuegen = new Button();
            btnAktualisieren = new Button();
            btnLoeschen = new Button();
            btnLeeren = new Button();
            dgvPersonen = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPersonen).BeginInit();
            SuspendLayout();
            //
            // lblVorname
            //
            lblVorname.AutoSize = true;
            lblVorname.Location = new Point(20, 23);
            lblVorname.Name = "lblVorname";
            lblVorname.Text = "Vorname";
            //
            // txtVorname
            //
            txtVorname.Location = new Point(120, 20);
            txtVorname.MaxLength = 50;
            txtVorname.Name = "txtVorname";
            txtVorname.Size = new Size(250, 23);
            //
            // lblNachname
            //
            lblNachname.AutoSize = true;
            lblNachname.Location = new Point(400, 23);
            lblNachname.Name = "lblNachname";
            lblNachname.Text = "Nachname";
            //
            // txtNachname
            //
            txtNachname.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNachname.Location = new Point(520, 20);
            txtNachname.MaxLength = 50;
            txtNachname.Name = "txtNachname";
            txtNachname.Size = new Size(260, 23);
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 58);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "E-Mail";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(120, 55);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(250, 23);
            //
            // lblTelefonnummer
            //
            lblTelefonnummer.AutoSize = true;
            lblTelefonnummer.Location = new Point(400, 58);
            lblTelefonnummer.Name = "lblTelefonnummer";
            lblTelefonnummer.Text = "Telefonnummer";
            //
            // txtTelefonnummer
            //
            txtTelefonnummer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTelefonnummer.Location = new Point(520, 55);
            txtTelefonnummer.MaxLength = 20;
            txtTelefonnummer.Name = "txtTelefonnummer";
            txtTelefonnummer.Size = new Size(260, 23);
            //
            // lblKlasse
            //
            lblKlasse.AutoSize = true;
            lblKlasse.Location = new Point(20, 93);
            lblKlasse.Name = "lblKlasse";
            lblKlasse.Text = "Klasse";
            //
            // txtKlasse
            //
            txtKlasse.Location = new Point(120, 90);
            txtKlasse.MaxLength = 20;
            txtKlasse.Name = "txtKlasse";
            txtKlasse.Size = new Size(250, 23);
            //
            // lblInteressen
            //
            lblInteressen.AutoSize = true;
            lblInteressen.Location = new Point(400, 93);
            lblInteressen.Name = "lblInteressen";
            lblInteressen.Text = "Interessen";
            //
            // txtInteressen
            //
            txtInteressen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtInteressen.Location = new Point(520, 90);
            txtInteressen.MaxLength = 255;
            txtInteressen.Name = "txtInteressen";
            txtInteressen.Size = new Size(260, 23);
            //
            // btnHinzufuegen
            //
            btnHinzufuegen.Location = new Point(20, 130);
            btnHinzufuegen.Name = "btnHinzufuegen";
            btnHinzufuegen.Size = new Size(110, 30);
            btnHinzufuegen.Text = "Hinzufügen";
            btnHinzufuegen.UseVisualStyleBackColor = true;
            btnHinzufuegen.Click += btnHinzufuegen_Click;
            //
            // btnAktualisieren
            //
            btnAktualisieren.Location = new Point(140, 130);
            btnAktualisieren.Name = "btnAktualisieren";
            btnAktualisieren.Size = new Size(110, 30);
            btnAktualisieren.Text = "Aktualisieren";
            btnAktualisieren.UseVisualStyleBackColor = true;
            btnAktualisieren.Click += btnAktualisieren_Click;
            //
            // btnLoeschen
            //
            btnLoeschen.Location = new Point(260, 130);
            btnLoeschen.Name = "btnLoeschen";
            btnLoeschen.Size = new Size(90, 30);
            btnLoeschen.Text = "Löschen";
            btnLoeschen.UseVisualStyleBackColor = true;
            btnLoeschen.Click += btnLoeschen_Click;
            //
            // btnLeeren
            //
            btnLeeren.Location = new Point(360, 130);
            btnLeeren.Name = "btnLeeren";
            btnLeeren.Size = new Size(150, 30);
            btnLeeren.Text = "Neu / Felder leeren";
            btnLeeren.UseVisualStyleBackColor = true;
            btnLeeren.Click += btnLeeren_Click;
            //
            // lblSuche
            //
            lblSuche.AutoSize = true;
            lblSuche.Location = new Point(20, 183);
            lblSuche.Name = "lblSuche";
            lblSuche.Text = "Suche";
            //
            // txtSuche
            //
            txtSuche.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSuche.Location = new Point(120, 180);
            txtSuche.Name = "txtSuche";
            txtSuche.PlaceholderText = "Nach Name, Klasse oder Interesse suchen";
            txtSuche.Size = new Size(660, 23);
            txtSuche.TextChanged += txtSuche_TextChanged;
            //
            // dgvPersonen
            //
            dgvPersonen.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPersonen.AllowUserToAddRows = false;
            dgvPersonen.AllowUserToDeleteRows = false;
            dgvPersonen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersonen.Location = new Point(20, 215);
            dgvPersonen.MultiSelect = false;
            dgvPersonen.Name = "dgvPersonen";
            dgvPersonen.ReadOnly = true;
            dgvPersonen.RowHeadersVisible = false;
            dgvPersonen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonen.Size = new Size(760, 300);
            dgvPersonen.CellClick += dgvPersonen_CellClick;
            //
            // lblStatus
            //
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 525);
            lblStatus.Name = "lblStatus";
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 555);
            MinimumSize = new Size(700, 480);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Adressbuch HTL Weiz";
            Controls.Add(lblVorname);
            Controls.Add(txtVorname);
            Controls.Add(lblNachname);
            Controls.Add(txtNachname);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblTelefonnummer);
            Controls.Add(txtTelefonnummer);
            Controls.Add(lblKlasse);
            Controls.Add(txtKlasse);
            Controls.Add(lblInteressen);
            Controls.Add(txtInteressen);
            Controls.Add(btnHinzufuegen);
            Controls.Add(btnAktualisieren);
            Controls.Add(btnLoeschen);
            Controls.Add(btnLeeren);
            Controls.Add(lblSuche);
            Controls.Add(txtSuche);
            Controls.Add(dgvPersonen);
            Controls.Add(lblStatus);
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPersonen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblVorname;
        private Label lblNachname;
        private Label lblEmail;
        private Label lblTelefonnummer;
        private Label lblKlasse;
        private Label lblInteressen;
        private Label lblSuche;
        private Label lblStatus;
        private TextBox txtVorname;
        private TextBox txtNachname;
        private TextBox txtEmail;
        private TextBox txtTelefonnummer;
        private TextBox txtKlasse;
        private TextBox txtInteressen;
        private TextBox txtSuche;
        private Button btnHinzufuegen;
        private Button btnAktualisieren;
        private Button btnLoeschen;
        private Button btnLeeren;
        private DataGridView dgvPersonen;
    }
}
