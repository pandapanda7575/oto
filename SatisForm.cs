using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace KirtasiyeOtomasyonu;

public partial class SatisForm : Form
{
    private readonly ErrorProvider errorProvider1 = new ErrorProvider();

    public SatisForm()
    {
        InitializeComponent();
    }

    private void SatisForm_Load(object sender, EventArgs e)
    {
        LoadUrunlerToCombo();
    }

    private void LoadUrunlerToCombo()
    {
        using var conn = DatabaseHelper.GetConnection();
        conn.Open();
        const string sql = "SELECT Id, UrunAdi, Fiyat, StokMiktari FROM Urunler WHERE StokMiktari > 0 ORDER BY UrunAdi";
        using var cmd     = new SqliteCommand(sql, conn);
        using var reader  = cmd.ExecuteReader();
        var dt = new DataTable();
        dt.Load(reader);
        cmbUrun.DataSource    = dt;
        cmbUrun.DisplayMember = "UrunAdi";
        cmbUrun.ValueMember   = "Id";
        HesaplaToplamTutar();
    }

    private void HesaplaToplamTutar()
    {
        if (cmbUrun.SelectedItem is DataRowView row &&
            double.TryParse(row["Fiyat"].ToString(), out double fiyat))
        {
            double toplam = fiyat * (double)nudAdet.Value;
            lblToplamTutar.Text = toplam.ToString("N2") + " ₺";

            // Stok uyarısı
            int stok = Convert.ToInt32(row["StokMiktari"]);
            lblStokBilgi.Text      = $"Mevcut Stok: {stok} adet";
            lblStokBilgi.ForeColor = stok <= 5
                ? System.Drawing.Color.Red
                : System.Drawing.Color.FromArgb(39, 174, 96);
        }
    }

    private void cmbUrun_SelectedIndexChanged(object sender, EventArgs e) => HesaplaToplamTutar();
    private void nudAdet_ValueChanged(object sender, EventArgs e)         => HesaplaToplamTutar();

    private void btnSatisYap_Click(object sender, EventArgs e)
    {
        errorProvider1.Clear();

        if (cmbUrun.SelectedItem == null)
        {
            MessageBox.Show("Lütfen satılacak ürünü seçiniz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!(cmbUrun.SelectedItem is DataRowView row)) return;

        int    urunId      = Convert.ToInt32(row["Id"]);
        string urunAdi     = row["UrunAdi"].ToString() ?? "";
        double fiyat       = Convert.ToDouble(row["Fiyat"]);
        int    adet        = (int)nudAdet.Value;
        double toplamTutar = fiyat * adet;

        using var conn = DatabaseHelper.GetConnection();
        conn.Open();

        // Stok kontrol
        int mevcutStok;
        using (var stokCmd = new SqliteCommand("SELECT StokMiktari FROM Urunler WHERE Id=@P1", conn))
        {
            stokCmd.Parameters.AddWithValue("@P1", urunId);
            mevcutStok = Convert.ToInt32(stokCmd.ExecuteScalar() ?? 0);
        }

        if (mevcutStok < adet)
        {
            MessageBox.Show($"Yetersiz stok!\nMevcut Stok: {mevcutStok} adet", "Stok Yetersiz",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var tr = conn.BeginTransaction();
        try
        {
            // Stok azalt
            using (var cmd = new SqliteCommand(
                "UPDATE Urunler SET StokMiktari = StokMiktari - @P1 WHERE Id=@P2", conn, tr))
            {
                cmd.Parameters.AddWithValue("@P1", adet);
                cmd.Parameters.AddWithValue("@P2", urunId);
                cmd.ExecuteNonQuery();
            }

            // Satış kaydet
            using (var cmd = new SqliteCommand(
                "INSERT INTO Satislar (UrunId, UrunAdi, Adet, ToplamTutar, Tarih, KullaniciAdi) VALUES (@P1,@P2,@P3,@P4,@P5,@P6)", conn, tr))
            {
                cmd.Parameters.AddWithValue("@P1", urunId);
                cmd.Parameters.AddWithValue("@P2", urunAdi);
                cmd.Parameters.AddWithValue("@P3", adet);
                cmd.Parameters.AddWithValue("@P4", toplamTutar);
                cmd.Parameters.AddWithValue("@P5", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@P6", UserSession.KullaniciAdi);
                cmd.ExecuteNonQuery();
            }

            tr.Commit();

            MessageBox.Show($"Satış başarıyla tamamlandı!\n\nÜrün: {urunAdi}\nAdet: {adet}\nToplam: {toplamTutar:N2} ₺",
                "Satış Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Bildirim
            if (this.MdiParent is MainMdiForm mf)
                mf.BildirimGoster("Satış Tamamlandı",
                    $"{urunAdi} - {adet} adet - {toplamTutar:N2} ₺", ToolTipIcon.Info);

            nudAdet.Value = 1;
            LoadUrunlerToCombo();
        }
        catch (Exception ex)
        {
            tr.Rollback();
            MessageBox.Show("Satış sırasında hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnIptal_Click(object sender, EventArgs e)
    {
        nudAdet.Value = 1;
        cmbUrun.SelectedIndex = 0;
        errorProvider1.Clear();
    }
}
