using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace KirtasiyeOtomasyonu;

public partial class RaporForm : Form
{
    public RaporForm()
    {
        InitializeComponent();
    }

    private void RaporForm_Load(object sender, EventArgs e)
    {
        dtpBaslangic.Value = DateTime.Today.AddDays(-30);
        dtpBitis.Value     = DateTime.Today;
        LoadRapor();
    }

    private void LoadRapor()
    {
        using var conn = DatabaseHelper.GetConnection();
        conn.Open();

        string baslangic = dtpBaslangic.Value.ToString("yyyy-MM-dd") + " 00:00:00";
        string bitis     = dtpBitis.Value.ToString("yyyy-MM-dd")     + " 23:59:59";

        const string sql = @"
            SELECT Id, UrunAdi, Adet, ToplamTutar, Tarih, KullaniciAdi
            FROM Satislar
            WHERE Tarih BETWEEN @bas AND @bit
            ORDER BY Tarih DESC";

        using var cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@bas", baslangic);
        cmd.Parameters.AddWithValue("@bit", bitis);
        using var reader = cmd.ExecuteReader();
        var dt = new DataTable();
        dt.Load(reader);
        dgvSatislar.DataSource = dt;

        // Özet hesapla
        double toplam  = 0;
        int    topAdet = 0;
        foreach (DataRow row in dt.Rows)
        {
            toplam  += Convert.ToDouble(row["ToplamTutar"]);
            topAdet += Convert.ToInt32(row["Adet"]);
        }
        lblToplamSatis.Text = $"Toplam İşlem: {dt.Rows.Count}  |  Toplam Adet: {topAdet}  |  Ciro: {toplam:N2} ₺";
    }

    private void btnFiltrele_Click(object sender, EventArgs e) => LoadRapor();
    private void btnTumunuGoster_Click(object sender, EventArgs e)
    {
        dtpBaslangic.Value = new DateTime(2000, 1, 1);
        dtpBitis.Value     = DateTime.Today;
        LoadRapor();
    }
}
