using System;
using System.Windows.Forms;

namespace KirtasiyeOtomasyonu;

public partial class MainMdiForm : Form
{
    public MainMdiForm()
    {
        InitializeComponent();
    }

    private void MainMdiForm_Load(object sender, EventArgs e)
    {
        toolStripStatusKullanici.Text = $"  Kullanıcı: {UserSession.KullaniciAdi}  |  Yetki: {UserSession.Yetki}  ";
        timer1.Start();
        GuncelleSaat();

        notifyIcon1.ShowBalloonTip(3000, "Kırtasiye Otomasyonu",
            $"Hoş geldiniz, {UserSession.KullaniciAdi}!", ToolTipIcon.Info);
    }

    private void GuncelleSaat()
    {
        toolStripStatusSaat.Text = $"  {DateTime.Now:dd.MM.yyyy  HH:mm:ss}  ";
    }

    private void timer1_Tick(object sender, EventArgs e) => GuncelleSaat();

    // ── Menü tıklamaları ──────────────────────────────────────────────
    private void menuStok_Click(object sender, EventArgs e)    => AcAltForm(new StokForm());
    private void menuSatis_Click(object sender, EventArgs e)   => AcAltForm(new SatisForm());
    private void menuRapor_Click(object sender, EventArgs e)   => AcAltForm(new RaporForm());

    private void menuTumunuKapat_Click(object sender, EventArgs e)
    {
        foreach (Form f in this.MdiChildren) f.Close();
    }

    private void menuKullaniciBilgi_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            $"Kullanıcı Adı : {UserSession.KullaniciAdi}\nYetki          : {UserSession.Yetki}",
            "Kullanıcı Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void menuHakkinda_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "Kırtasiye Otomasyonu v2.0\n\nGeliştirme Ortamı : .NET 9 / WinForms\nVeritabanı        : SQLite",
            "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void menuCikis_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Uygulamadan çıkmak istediğinize emin misiniz?", "Çıkış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            notifyIcon1.Visible = false;
            Application.Exit();
        }
    }

    // ── Yardımcı ──────────────────────────────────────────────────────
    private void AcAltForm(Form form)
    {
        form.MdiParent = this;
        form.Show();
    }

    /// <summary>Diğer formlardan çağrılabilir bildiri metodu.</summary>
    public void BildirimGoster(string baslik, string mesaj, ToolTipIcon ikon = ToolTipIcon.Info)
    {
        notifyIcon1.ShowBalloonTip(3000, baslik, mesaj, ikon);
    }

    private void MainMdiForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        notifyIcon1.Visible = false;
    }
}
