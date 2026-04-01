namespace KirtasiyeOtomasyonu;

partial class MainMdiForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();

        this.menuStrip1            = new System.Windows.Forms.MenuStrip();
        this.menuDosya             = new System.Windows.Forms.ToolStripMenuItem();
        this.menuKullaniciBilgi    = new System.Windows.Forms.ToolStripMenuItem();
        this.menuTumunuKapat       = new System.Windows.Forms.ToolStripMenuItem();
        this.menuSep1              = new System.Windows.Forms.ToolStripSeparator();
        this.menuCikis             = new System.Windows.Forms.ToolStripMenuItem();
        this.menuStokYonetimi      = new System.Windows.Forms.ToolStripMenuItem();
        this.menuSatisIslemi       = new System.Windows.Forms.ToolStripMenuItem();
        this.menuRaporlar          = new System.Windows.Forms.ToolStripMenuItem();
        this.menuHakkindaItem      = new System.Windows.Forms.ToolStripMenuItem();

        this.statusStrip1          = new System.Windows.Forms.StatusStrip();
        this.toolStripStatusApp    = new System.Windows.Forms.ToolStripStatusLabel();
        this.toolStripStatusKullanici = new System.Windows.Forms.ToolStripStatusLabel();
        this.toolStripStatusSpring = new System.Windows.Forms.ToolStripStatusLabel();
        this.toolStripStatusSaat   = new System.Windows.Forms.ToolStripStatusLabel();

        this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
        this.timer1      = new System.Windows.Forms.Timer(this.components);

        this.menuStrip1.SuspendLayout();
        this.statusStrip1.SuspendLayout();
        this.SuspendLayout();

        // ── menuStrip1 ──────────────────────────────────────────────
        this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(28, 40, 80);
        this.menuStrip1.ForeColor = System.Drawing.Color.White;
        this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDosya, this.menuStokYonetimi,
            this.menuSatisIslemi, this.menuRaporlar, this.menuHakkindaItem });
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name     = "menuStrip1";
        this.menuStrip1.Size     = new System.Drawing.Size(1100, 24);
        this.menuStrip1.TabIndex = 0;

        // Dosya menüsü
        this.menuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuKullaniciBilgi, this.menuTumunuKapat, this.menuSep1, this.menuCikis });
        this.menuDosya.ForeColor = System.Drawing.Color.White;
        this.menuDosya.Name      = "menuDosya";
        this.menuDosya.Text      = "Dosya";

        this.menuKullaniciBilgi.Name   = "menuKullaniciBilgi";
        this.menuKullaniciBilgi.Text   = "Kullanıcı Bilgisi";
        this.menuKullaniciBilgi.Click += new System.EventHandler(this.menuKullaniciBilgi_Click);

        this.menuTumunuKapat.Name   = "menuTumunuKapat";
        this.menuTumunuKapat.Text   = "Tüm Pencereleri Kapat";
        this.menuTumunuKapat.Click += new System.EventHandler(this.menuTumunuKapat_Click);

        this.menuSep1.Name = "menuSep1";

        this.menuCikis.Name   = "menuCikis";
        this.menuCikis.Text   = "Çıkış";
        this.menuCikis.Click += new System.EventHandler(this.menuCikis_Click);

        // Stok Yönetimi menüsü
        this.menuStokYonetimi.ForeColor = System.Drawing.Color.White;
        this.menuStokYonetimi.Name      = "menuStokYonetimi";
        this.menuStokYonetimi.Text      = "Stok Yönetimi";
        this.menuStokYonetimi.Click    += new System.EventHandler(this.menuStok_Click);

        // Satış İşlemi menüsü
        this.menuSatisIslemi.ForeColor = System.Drawing.Color.White;
        this.menuSatisIslemi.Name      = "menuSatisIslemi";
        this.menuSatisIslemi.Text      = "Satış İşlemi";
        this.menuSatisIslemi.Click    += new System.EventHandler(this.menuSatis_Click);

        // Raporlar menüsü
        this.menuRaporlar.ForeColor = System.Drawing.Color.White;
        this.menuRaporlar.Name      = "menuRaporlar";
        this.menuRaporlar.Text      = "Raporlar";
        this.menuRaporlar.Click    += new System.EventHandler(this.menuRapor_Click);

        // Hakkında menüsü
        this.menuHakkindaItem.ForeColor = System.Drawing.Color.White;
        this.menuHakkindaItem.Name      = "menuHakkindaItem";
        this.menuHakkindaItem.Text      = "Hakkında";
        this.menuHakkindaItem.Click    += new System.EventHandler(this.menuHakkinda_Click);

        // ── statusStrip1 ─────────────────────────────────────────────
        this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(28, 40, 80);
        this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusApp, this.toolStripStatusKullanici,
            this.toolStripStatusSpring, this.toolStripStatusSaat });
        this.statusStrip1.Location = new System.Drawing.Point(0, 550);
        this.statusStrip1.Name     = "statusStrip1";
        this.statusStrip1.Size     = new System.Drawing.Size(1100, 22);
        this.statusStrip1.TabIndex = 1;

        this.toolStripStatusApp.ForeColor = System.Drawing.Color.LightSkyBlue;
        this.toolStripStatusApp.Name      = "toolStripStatusApp";
        this.toolStripStatusApp.Text      = "  Kırtasiye Otomasyonu v2.0  ";

        this.toolStripStatusKullanici.ForeColor = System.Drawing.Color.LightGreen;
        this.toolStripStatusKullanici.Name      = "toolStripStatusKullanici";
        this.toolStripStatusKullanici.Text      = "";

        this.toolStripStatusSpring.Name   = "toolStripStatusSpring";
        this.toolStripStatusSpring.Spring = true;

        this.toolStripStatusSaat.ForeColor = System.Drawing.Color.LightYellow;
        this.toolStripStatusSaat.Name      = "toolStripStatusSaat";
        this.toolStripStatusSaat.Text      = "";

        // ── notifyIcon1 ───────────────────────────────────────────────
        this.notifyIcon1.Text    = "Kırtasiye Otomasyonu";
        this.notifyIcon1.Visible = true;
        this.notifyIcon1.Icon    = System.Drawing.SystemIcons.Application;

        // ── timer1 ───────────────────────────────────────────────────
        this.timer1.Interval = 1000;
        this.timer1.Tick    += new System.EventHandler(this.timer1_Tick);

        // ── MainMdiForm ───────────────────────────────────────────────
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor           = System.Drawing.Color.FromArgb(235, 238, 248);
        this.ClientSize          = new System.Drawing.Size(1100, 580);
        this.Controls.Add(this.menuStrip1);
        this.Controls.Add(this.statusStrip1);
        this.IsMdiContainer      = true;
        this.MainMenuStrip       = this.menuStrip1;
        this.MinimumSize         = new System.Drawing.Size(900, 600);
        this.Name                = "MainMdiForm";
        this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text                = "Kırtasiye Otomasyonu - Ana Panel";
        this.WindowState         = System.Windows.Forms.FormWindowState.Maximized;
        this.Load               += new System.EventHandler(this.MainMdiForm_Load);
        this.FormClosing        += new System.Windows.Forms.FormClosingEventHandler(this.MainMdiForm_FormClosing);

        this.menuStrip1.ResumeLayout(false);
        this.menuStrip1.PerformLayout();
        this.statusStrip1.ResumeLayout(false);
        this.statusStrip1.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.MenuStrip          menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem  menuDosya;
    private System.Windows.Forms.ToolStripMenuItem  menuKullaniciBilgi;
    private System.Windows.Forms.ToolStripMenuItem  menuTumunuKapat;
    private System.Windows.Forms.ToolStripSeparator menuSep1;
    private System.Windows.Forms.ToolStripMenuItem  menuCikis;
    private System.Windows.Forms.ToolStripMenuItem  menuStokYonetimi;
    private System.Windows.Forms.ToolStripMenuItem  menuSatisIslemi;
    private System.Windows.Forms.ToolStripMenuItem  menuRaporlar;
    private System.Windows.Forms.ToolStripMenuItem  menuHakkindaItem;
    private System.Windows.Forms.StatusStrip        statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusApp;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusKullanici;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusSpring;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusSaat;
    private System.Windows.Forms.NotifyIcon         notifyIcon1;
    private System.Windows.Forms.Timer              timer1;
}
