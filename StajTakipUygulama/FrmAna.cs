using Microsoft.Data.SqlClient;
using StajTakipUygulama.Data;
using System.Data;

namespace StajTakipUygulama;

public partial class FrmAna : Form
{
    private readonly Db _db = new();

    public FrmAna()
    {
        InitializeComponent();
    }

    private void FrmAna_Load(object? sender, EventArgs e)
    {
        cmbDurumFiltre.Items.Clear();
        cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Başvuruldu", "Onaylandı", "Reddedildi", "Tamamlandı" });
        cmbDurumFiltre.SelectedIndex = 0;

        dtpBaslangic.Value = DateTime.Today;
        dtpBitis.Value = DateTime.Today.AddDays(30);

        YukleKombolar();
        ListeleStajlar();
        YukleRaporVeLog();
    }

    private void MesajYaz(string mesaj)
    {
        if (stsMesaj.Items.Count == 0)
        {
            stsMesaj.Items.Add(mesaj);
        }
        else
        {
            stsMesaj.Items[0].Text = mesaj;
        }
    }

    private void YukleKombolar()
    {
        try
        {
            var ogrenciler = _db.OgrencileriGetir();
            cmbOgrenci.DisplayMember = "Gorunen";
            cmbOgrenci.ValueMember = "OgrenciID";
            cmbOgrenci.DataSource = ogrenciler;

            var firmalar = _db.AktifFirmalariGetir();
            cmbFirma.DisplayMember = "Gorunen";
            cmbFirma.ValueMember = "FirmaID";
            cmbFirma.DataSource = firmalar;

            var danismanlar = _db.DanismanlariGetir();
            cmbDanisman.DisplayMember = "Gorunen";
            cmbDanisman.ValueMember = "DanismanID";
            cmbDanisman.DataSource = danismanlar;

            YukleOgrenciGecmisi();
        }
        catch (Exception ex)
        {
            MesajYaz("Veriler yüklenemedi: " + ex.Message);
        }
    }

    private void ListeleStajlar()
    {
        try
        {
            var durum = cmbDurumFiltre.SelectedItem?.ToString();
            dgvStajlar.DataSource = _db.StajListele(durum);
            MesajYaz("Staj listesi güncellendi.");
        }
        catch (Exception ex)
        {
            MesajYaz("Listeleme hatası: " + ex.Message);
        }
    }

    private void YukleOgrenciGecmisi()
    {
        if (cmbOgrenci.SelectedValue == null || cmbOgrenci.SelectedValue is DataRowView)
            return;

        try
        {
            int ogrenciId = Convert.ToInt32(cmbOgrenci.SelectedValue);
            dgvGecmis.DataSource = _db.OgrenciStajGecmisi(ogrenciId);
        }
        catch (Exception ex)
        {
            MesajYaz("Geçmiş yüklenemedi: " + ex.Message);
        }
    }

    private void YukleRaporVeLog()
    {
        try
        {
            dgvAktif.DataSource = _db.AktifStajlariGetir();
            dgvBolumRapor.DataSource = _db.BolumRaporuGetir();
            dgvLog.DataSource = _db.SonLoglariGetir();
        }
        catch (Exception ex)
        {
            MesajYaz("Rapor/Log yüklenemedi: " + ex.Message);
        }
    }

    private void DurumDegistir(string yeniDurum)
    {
        if (dgvStajlar.CurrentRow?.Cells["StajID"]?.Value == null)
        {
            MesajYaz("Lütfen tablodan bir staj kaydı seçin.");
            return;
        }

        int stajId = Convert.ToInt32(dgvStajlar.CurrentRow.Cells["StajID"].Value);

        try
        {
            _db.StajDurumGuncelle(stajId, yeniDurum);
            ListeleStajlar();
            YukleRaporVeLog();
            YukleKombolar();
            MesajYaz($"Staj durumu '{yeniDurum}' olarak güncellendi.");
        }
        catch (SqlException ex)
        {
            MesajYaz(ex.Message);
            MessageBox.Show(ex.Message, "İş Kuralı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MesajYaz("Hata: " + ex.Message);
        }
    }

    private void btnListele_Click(object? sender, EventArgs e)
    {
        ListeleStajlar();
    }

    private void btnOnayla_Click(object? sender, EventArgs e)
    {
        DurumDegistir("Onaylandı");
    }

    private void btnReddet_Click(object? sender, EventArgs e)
    {
        DurumDegistir("Reddedildi");
    }

    private void btnTamamla_Click(object? sender, EventArgs e)
    {
        DurumDegistir("Tamamlandı");
    }

    private void cmbOgrenci_SelectedIndexChanged(object? sender, EventArgs e)
    {
        YukleOgrenciGecmisi();
    }

    private void btnBasvuruYap_Click(object? sender, EventArgs e)
    {
        if (cmbOgrenci.SelectedValue == null || cmbFirma.SelectedValue == null || cmbDanisman.SelectedValue == null)
        {
            lblSonuc.Text = "Lütfen öğrenci, firma ve danışman seçin.";
            return;
        }

        try
        {
            int ogrenciId = Convert.ToInt32(cmbOgrenci.SelectedValue);
            int firmaId = Convert.ToInt32(cmbFirma.SelectedValue);
            int danismanId = Convert.ToInt32(cmbDanisman.SelectedValue);

            int yeniId = _db.StajBasvurusuOlustur(
                ogrenciId, firmaId, danismanId, dtpBaslangic.Value, dtpBitis.Value);

            lblSonuc.Text = $"Başvuru oluşturuldu. Staj ID: {yeniId}";
            MesajYaz(lblSonuc.Text);

            YukleKombolar();
            ListeleStajlar();
            YukleRaporVeLog();
        }
        catch (SqlException ex)
        {
            lblSonuc.Text = ex.Message;
            MesajYaz(ex.Message);
            MessageBox.Show(ex.Message, "Başvuru Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            lblSonuc.Text = "Hata: " + ex.Message;
            MesajYaz(lblSonuc.Text);
        }
    }

    private void tabAna_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabAna.SelectedIndex == 2)
        {
            YukleRaporVeLog();
        }
    }
}