using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace KirtasiyeOtomasyonu;

public partial class StokForm : Form
{
    private int seciliUrunId = 0;
    private readonly ErrorProvider errorProvider1 = new ErrorProvider();
    private DataTable tumUrunler = new DataTable();

    public StokForm()
    {
        InitializeComponent();
    }

    private void StokForm_Load(object sender, EventArgs e)
    {
        LoadUrunler();
        txtUrunAdi.Focus();
    }

    // ── Veri Yükleme ───────────────────────────────────────────────────
    private void LoadUrunler()
    {
        using var conn = DatabaseHelper.GetConnection();
        conn.Open();
        const string sql = "SELECT Id, UrunAdi, Kategori, Fiyat, StokMiktari, Barkod, FotoPath FROM Urunler ORDER BY UrunAdi";
        using var cmd = new SqliteCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        tumUrunler = new DataTable();
        tumUrunler.Load(reader);
        UygulaFiltre();
    }

    private void UygulaFiltre()
    {
        string arama = txtArama.Text.Trim().ToLower();
        if (string.IsNullOrEmpty(arama))
        {
            dgvUrunler.DataSource = tumUrunler;
        }
        else
        {
            var dv = tumUrunler.DefaultView;
            dv.RowFilter = $"UrunAdi LIKE '%{arama}%' OR Barkod LIKE '%{arama}%' OR Kategori LIKE '%{arama}%'";
            dgvUrunler.DataSource = dv.ToTable();
        }
    }

    private void txtArama_TextChanged(object sender, EventArgs e) => UygulaFiltre();

    // ── Doğrulama ──────────────────────────────────────────────────────
    private bool DogrulaForm()
    {
        errorProvider1.Clear();
        bool gecerli = true;

        if (string.IsNullOrWhiteSpace(txtUrunAdi.Text))
        {
            errorProvider1.SetError(txtUrunAdi, "Ürün adı boş bırakılamaz!");
            gecerli = false;
        }
        if (string.IsNullOrWhiteSpace(txtKategori.Text))
        {
            errorProvider1.SetError(txtKategori, "Kategori boş bırakılamaz!");
            gecerli = false;
        }
        if (!double.TryParse(txtFiyat.Text.Replace(',', '.'),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out _))
        {
            errorProvider1.SetError(txtFiyat, "Geçerli bir fiyat giriniz (örn: 12.50)!");
            gecerli = false;
        }
        return gecerli;
    }

    // ── CRUD ───────────────────────────────────────────────────────────
    private void btnKaydet_Click(object sender, EventArgs e)
    {
        if (!DogrulaForm()) return;

        double fiyat = double.Parse(txtFiyat.Text.Replace(',', '.'),
            System.Globalization.CultureInfo.InvariantCulture);

        using var conn = DatabaseHelper.GetConnection();
        conn.Open();

        if (seciliUrunId == 0)
        {
            // Ekle
            const string sql = "INSERT INTO Urunler (UrunAdi, Kategori, Fiyat, StokMiktari, Barkod, FotoPath) VALUES (@P1,@P2,@P3,@P4,@P5,@P6)";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@P1", txtUrunAdi.Text.Trim());
            cmd.Parameters.AddWithValue("@P2", txtKategori.Text.Trim());
            cmd.Parameters.AddWithValue("@P3", fiyat);
            cmd.Parameters.AddWithValue("@P4", (int)nudStok.Value);
            cmd.Parameters.AddWithValue("@P5", txtBarkod.Text.Trim());
            cmd.Parameters.AddWithValue("@P6", txtFotoPath.Text.Trim());
            cmd.ExecuteNonQuery();

            MessageBox.Show("Ürün başarıyla eklendi!", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (this.MdiParent is MainMdiForm mf)
                mf.BildirimGoster("Ürün Eklendi", $"'{txtUrunAdi.Text}' stoğa eklendi.");
        }
        else
        {
            // Güncelle
            const string sql = "UPDATE Urunler SET UrunAdi=@P1, Kategori=@P2, Fiyat=@P3, StokMiktari=@P4, Barkod=@P5, FotoPath=@P6 WHERE Id=@P7";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@P1", txtUrunAdi.Text.Trim());
            cmd.Parameters.AddWithValue("@P2", txtKategori.Text.Trim());
            cmd.Parameters.AddWithValue("@P3", fiyat);
            cmd.Parameters.AddWithValue("@P4", (int)nudStok.Value);
            cmd.Parameters.AddWithValue("@P5", txtBarkod.Text.Trim());
            cmd.Parameters.AddWithValue("@P6", txtFotoPath.Text.Trim());
            cmd.Parameters.AddWithValue("@P7", seciliUrunId);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Ürün başarıyla güncellendi!", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        Temizle();
        LoadUrunler();
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (seciliUrunId == 0)
        {
            MessageBox.Show("Lütfen silinecek ürünü seçiniz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"'{txtUrunAdi.Text}' ürününü silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqliteCommand("DELETE FROM Urunler WHERE Id=@P1", conn);
            cmd.Parameters.AddWithValue("@P1", seciliUrunId);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Ürün silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
            LoadUrunler();
        }
    }

    private void btnTemizle_Click(object sender, EventArgs e) => Temizle();

    private void Temizle()
    {
        seciliUrunId = 0;
        txtUrunAdi.Clear();
        txtKategori.Clear();
        txtFiyat.Clear();
        txtBarkod.Clear();
        txtFotoPath.Clear();
        nudStok.Value = 0;
        picUrun.Image = null;
        errorProvider1.Clear();
        btnKaydet.Text = "Kaydet (Ekle)";
        dgvUrunler.ClearSelection();
        txtUrunAdi.Focus();
    }

    // ── DataGridView seçimi ────────────────────────────────────────────
    private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgvUrunler.Rows[e.RowIndex];
        seciliUrunId       = Convert.ToInt32(row.Cells["Id"].Value);
        txtUrunAdi.Text    = row.Cells["UrunAdi"].Value?.ToString() ?? "";
        txtKategori.Text   = row.Cells["Kategori"].Value?.ToString() ?? "";
        txtFiyat.Text      = row.Cells["Fiyat"].Value?.ToString() ?? "";
        nudStok.Value      = Convert.ToInt32(row.Cells["StokMiktari"].Value);
        txtBarkod.Text     = row.Cells["Barkod"].Value?.ToString() ?? "";
        string fotoPath    = row.Cells["FotoPath"].Value?.ToString() ?? "";
        txtFotoPath.Text   = fotoPath;

        picUrun.Image = null;
        if (!string.IsNullOrEmpty(fotoPath) && File.Exists(fotoPath))
        {
            try { picUrun.Image = Image.FromFile(fotoPath); } catch { }
        }

        btnKaydet.Text = "Kaydet (Güncelle)";
        errorProvider1.Clear();
    }

    // ── Fotoğraf ──────────────────────────────────────────────────────
    private void btnFotoSec_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title  = "Ürün Fotoğrafı Seç",
            Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tüm Dosyalar|*.*"
        };
        if (ofd.ShowDialog() == DialogResult.OK)
        {
            txtFotoPath.Text = ofd.FileName;
            try { picUrun.Image = Image.FromFile(ofd.FileName); }
            catch (Exception ex)
            {
                MessageBox.Show("Resim yüklenemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // ── KeyPress Kısıtlamaları ─────────────────────────────────────────
    // Sadece harf + boşluk
    private void txtHarfOnly_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !char.IsControl(e.KeyChar))
            e.Handled = true;
    }

    // Sadece rakam + nokta/virgül (fiyat)
    private void txtSayiOnly_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',' && !char.IsControl(e.KeyChar))
            e.Handled = true;
    }

    // Sadece rakam (barkod)
    private void txtBarkodOnly_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            e.Handled = true;
    }

    // ── ContextMenu Handlers ───────────────────────────────────────────
    private void menuCtxKopyala_Click(object sender, EventArgs e)
    {
        if (dgvUrunler.SelectedRows.Count == 0) return;
        var row = dgvUrunler.SelectedRows[0];
        string bilgi = $"ID: {row.Cells["Id"].Value}\nÜrün: {row.Cells["UrunAdi"].Value}" +
                       $"\nKategori: {row.Cells["Kategori"].Value}\nFiyat: {row.Cells["Fiyat"].Value}" +
                       $"\nStok: {row.Cells["StokMiktari"].Value}\nBarkod: {row.Cells["Barkod"].Value}";
        Clipboard.SetText(bilgi);
        MessageBox.Show("Bilgiler panoya kopyalandı!", "Kopyalandı",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void menuCtxSil_Click(object sender, EventArgs e)    => btnSil_Click(sender, e);
    private void menuCtxYenile_Click(object sender, EventArgs e)
    {
        LoadUrunler();
        MessageBox.Show("Liste yenilendi.", "Yenilendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
