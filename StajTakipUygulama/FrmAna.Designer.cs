namespace StajTakipUygulama
{
    partial class FrmAna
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            stsMesaj = new StatusStrip();
            tabAna = new TabControl();
            tabStaj = new TabPage();
            cmbDurumFiltre = new ComboBox();
            btnListele = new Button();
            btnOnayla = new Button();
            btnReddet = new Button();
            btnTamamla = new Button();
            dgvStajlar = new DataGridView();
            tabBasvur = new TabPage();
            cmbOgrenci = new ComboBox();
            cmbFirma = new ComboBox();
            cmbDanisman = new ComboBox();
            dtpBaslangic = new DateTimePicker();
            dtpBitis = new DateTimePicker();
            btnBasvuruYap = new Button();
            dgvGecmis = new DataGridView();
            lblSonuc = new Label();
            tabRapor = new TabPage();
            dgvAktif = new DataGridView();
            dgvBolumRapor = new DataGridView();
            dgvLog = new DataGridView();

            tabAna.SuspendLayout();
            tabStaj.SuspendLayout();
            tabBasvur.SuspendLayout();
            tabRapor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStajlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            SuspendLayout();

            // stsMesaj
            stsMesaj.Location = new Point(0, 428);
            stsMesaj.Name = "stsMesaj";
            stsMesaj.Size = new Size(800, 22);
            stsMesaj.TabIndex = 0;

            // tabAna
            tabAna.Controls.Add(tabStaj);
            tabAna.Controls.Add(tabBasvur);
            tabAna.Controls.Add(tabRapor);
            tabAna.Location = new Point(12, 12);
            tabAna.Name = "tabAna";
            tabAna.SelectedIndex = 0;
            tabAna.Size = new Size(776, 405);
            tabAna.TabIndex = 1;
            tabAna.SelectedIndexChanged += tabAna_SelectedIndexChanged;

            // tabStaj
            tabStaj.Controls.Add(cmbDurumFiltre);
            tabStaj.Controls.Add(btnListele);
            tabStaj.Controls.Add(btnOnayla);
            tabStaj.Controls.Add(btnReddet);
            tabStaj.Controls.Add(btnTamamla);
            tabStaj.Controls.Add(dgvStajlar);
            tabStaj.Location = new Point(4, 24);
            tabStaj.Name = "tabStaj";
            tabStaj.Padding = new Padding(3);
            tabStaj.Size = new Size(768, 377);
            tabStaj.TabIndex = 0;
            tabStaj.Text = "Stajlar";
            tabStaj.UseVisualStyleBackColor = true;

            // cmbDurumFiltre
            cmbDurumFiltre.FormattingEnabled = true;
            cmbDurumFiltre.Location = new Point(16, 18);
            cmbDurumFiltre.Name = "cmbDurumFiltre";
            cmbDurumFiltre.Size = new Size(160, 23);
            cmbDurumFiltre.TabIndex = 0;

            // btnListele
            btnListele.Location = new Point(185, 18);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(95, 25);
            btnListele.TabIndex = 1;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;

            // btnOnayla
            btnOnayla.Location = new Point(16, 330);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(100, 30);
            btnOnayla.TabIndex = 2;
            btnOnayla.Text = "Onayla";
            btnOnayla.UseVisualStyleBackColor = true;
            btnOnayla.Click += btnOnayla_Click;

            // btnReddet
            btnReddet.Location = new Point(125, 330);
            btnReddet.Name = "btnReddet";
            btnReddet.Size = new Size(100, 30);
            btnReddet.TabIndex = 3;
            btnReddet.Text = "Reddet";
            btnReddet.UseVisualStyleBackColor = true;
            btnReddet.Click += btnReddet_Click;

            // btnTamamla
            btnTamamla.Location = new Point(234, 330);
            btnTamamla.Name = "btnTamamla";
            btnTamamla.Size = new Size(100, 30);
            btnTamamla.TabIndex = 4;
            btnTamamla.Text = "Tamamla";
            btnTamamla.UseVisualStyleBackColor = true;
            btnTamamla.Click += btnTamamla_Click;

            // dgvStajlar
            dgvStajlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStajlar.Location = new Point(16, 55);
            dgvStajlar.Name = "dgvStajlar";
            dgvStajlar.Size = new Size(736, 265);
            dgvStajlar.TabIndex = 5;

            // tabBasvur
            tabBasvur.Controls.Add(cmbOgrenci);
            tabBasvur.Controls.Add(cmbFirma);
            tabBasvur.Controls.Add(cmbDanisman);
            tabBasvur.Controls.Add(dtpBaslangic);
            tabBasvur.Controls.Add(dtpBitis);
            tabBasvur.Controls.Add(btnBasvuruYap);
            tabBasvur.Controls.Add(dgvGecmis);
            tabBasvur.Controls.Add(lblSonuc);
            tabBasvur.Location = new Point(4, 24);
            tabBasvur.Name = "tabBasvur";
            tabBasvur.Padding = new Padding(3);
            tabBasvur.Size = new Size(768, 377);
            tabBasvur.TabIndex = 1;
            tabBasvur.Text = "Yeni Başvuru";
            tabBasvur.UseVisualStyleBackColor = true;

            // cmbOgrenci
            cmbOgrenci.FormattingEnabled = true;
            cmbOgrenci.Location = new Point(16, 18);
            cmbOgrenci.Name = "cmbOgrenci";
            cmbOgrenci.Size = new Size(260, 23);
            cmbOgrenci.TabIndex = 0;
            cmbOgrenci.SelectedIndexChanged += cmbOgrenci_SelectedIndexChanged;

            // cmbFirma
            cmbFirma.FormattingEnabled = true;
            cmbFirma.Location = new Point(16, 55);
            cmbFirma.Name = "cmbFirma";
            cmbFirma.Size = new Size(260, 23);
            cmbFirma.TabIndex = 1;

            // cmbDanisman
            cmbDanisman.FormattingEnabled = true;
            cmbDanisman.Location = new Point(16, 92);
            cmbDanisman.Name = "cmbDanisman";
            cmbDanisman.Size = new Size(260, 23);
            cmbDanisman.TabIndex = 2;

            // dtpBaslangic
            dtpBaslangic.Location = new Point(300, 18);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(200, 23);
            dtpBaslangic.TabIndex = 3;

            // dtpBitis
            dtpBitis.Location = new Point(300, 55);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(200, 23);
            dtpBitis.TabIndex = 4;

            // btnBasvuruYap
            btnBasvuruYap.Location = new Point(300, 92);
            btnBasvuruYap.Name = "btnBasvuruYap";
            btnBasvuruYap.Size = new Size(140, 28);
            btnBasvuruYap.TabIndex = 5;
            btnBasvuruYap.Text = "Başvuru Yap";
            btnBasvuruYap.UseVisualStyleBackColor = true;
            btnBasvuruYap.Click += btnBasvuruYap_Click;

            // lblSonuc
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(16, 132);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(0, 15);
            lblSonuc.TabIndex = 6;

            // dgvGecmis
            dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecmis.Location = new Point(16, 160);
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.Size = new Size(736, 200);
            dgvGecmis.TabIndex = 7;

            // tabRapor
            tabRapor.Controls.Add(dgvAktif);
            tabRapor.Controls.Add(dgvBolumRapor);
            tabRapor.Controls.Add(dgvLog);
            tabRapor.Location = new Point(4, 24);
            tabRapor.Name = "tabRapor";
            tabRapor.Padding = new Padding(3);
            tabRapor.Size = new Size(768, 377);
            tabRapor.TabIndex = 2;
            tabRapor.Text = "Rapor ve Log";
            tabRapor.UseVisualStyleBackColor = true;

            // dgvAktif
            dgvAktif.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAktif.Location = new Point(16, 16);
            dgvAktif.Name = "dgvAktif";
            dgvAktif.Size = new Size(736, 110);
            dgvAktif.TabIndex = 0;

            // dgvBolumRapor
            dgvBolumRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBolumRapor.Location = new Point(16, 135);
            dgvBolumRapor.Name = "dgvBolumRapor";
            dgvBolumRapor.Size = new Size(736, 105);
            dgvBolumRapor.TabIndex = 1;

            // dgvLog
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Location = new Point(16, 250);
            dgvLog.Name = "dgvLog";
            dgvLog.Size = new Size(736, 115);
            dgvLog.TabIndex = 2;

            // FrmAna
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabAna);
            Controls.Add(stsMesaj);
            Name = "FrmAna";
            Text = "Staj Takip";
            Load += FrmAna_Load;

            tabAna.ResumeLayout(false);
            tabStaj.ResumeLayout(false);
            tabBasvur.ResumeLayout(false);
            tabBasvur.PerformLayout();
            tabRapor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStajlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip stsMesaj;
        private TabControl tabAna;
        private TabPage tabStaj;
        private ComboBox cmbDurumFiltre;
        private Button btnListele;
        private Button btnOnayla;
        private Button btnReddet;
        private Button btnTamamla;
        private DataGridView dgvStajlar;
        private TabPage tabBasvur;
        private ComboBox cmbOgrenci;
        private ComboBox cmbFirma;
        private ComboBox cmbDanisman;
        private DateTimePicker dtpBaslangic;
        private DateTimePicker dtpBitis;
        private Button btnBasvuruYap;
        private DataGridView dgvGecmis;
        private Label lblSonuc;
        private TabPage tabRapor;
        private DataGridView dgvAktif;
        private DataGridView dgvBolumRapor;
        private DataGridView dgvLog;
    }
}