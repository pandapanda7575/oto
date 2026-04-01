using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using Microsoft.Win32;

namespace KirtasiyeOtomasyonu;

public partial class LoginForm : Form
{
    private readonly ErrorProvider errorProvider1 = new ErrorProvider();

    public LoginForm()
    {
        InitializeComponent();
        YukleKayitliKullanici();
    }

    // Kayıtlı kullanıcı adını Registry'den yükle
    private void YukleKayitliKullanici()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\KirtasiyeOtomasyonu");
            if (key != null)
            {
                bool beniHatirla = key.GetValue("BeniHatirla")?.ToString() == "1";
                string? kayitliAd = key.GetValue("KullaniciAdi")?.ToString();
                if (beniHatirla && !string.IsNullOrEmpty(kayitliAd))
                {
                    txtKullaniciAdi.Text = kayitliAd;
                    chkBeniHatirla.Checked = true;
                    txtSifre.Focus();
                }
            }
        }
        catch { /* Registry okunamadıysa yoksay */ }
    }

    private void btnGiris_Click(object sender, EventArgs e)
    {
        errorProvider1.Clear();
        bool hataVar = false;

        if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
        {
            errorProvider1.SetError(txtKullaniciAdi, "Kullanıcı adı boş bırakılamaz!");
            hataVar = true;
        }
        if (string.IsNullOrWhiteSpace(txtSifre.Text))
        {
            errorProvider1.SetError(txtSifre, "Şifre boş bırakılamaz!");
            hataVar = true;
        }
        if (hataVar) return;

        try
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            const string query = "SELECT Id, KullaniciAdi, Yetki FROM Kullanicilar WHERE KullaniciAdi=@u AND Sifre=@s";
            using var cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@u", txtKullaniciAdi.Text.Trim());
            cmd.Parameters.AddWithValue("@s", txtSifre.Text);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                UserSession.KullaniciId  = reader.GetInt32(0);
                UserSession.KullaniciAdi = reader.GetString(1);
                UserSession.Yetki        = reader.GetString(2);

                KaydetRegistry();
                this.Hide();
                var mainForm = new MainMdiForm();
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
            }
            else
            {
                errorProvider1.SetError(txtSifre, "Kullanıcı adı veya şifre hatalı!");
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.Clear();
                txtSifre.Focus();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı bağlantı hatası:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void KaydetRegistry()
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\KirtasiyeOtomasyonu");
            if (chkBeniHatirla.Checked)
            {
                key?.SetValue("KullaniciAdi", txtKullaniciAdi.Text.Trim());
                key?.SetValue("BeniHatirla", "1");
            }
            else
            {
                key?.DeleteValue("KullaniciAdi", false);
                key?.SetValue("BeniHatirla", "0");
            }
        }
        catch { }
    }

    private void btnCikis_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }
}
