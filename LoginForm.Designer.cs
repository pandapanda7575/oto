namespace KirtasiyeOtomasyonu;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.pnlMain          = new System.Windows.Forms.Panel();
        this.lblBaslik        = new System.Windows.Forms.Label();
        this.lblAltBaslik     = new System.Windows.Forms.Label();
        this.lblKullaniciAdi  = new System.Windows.Forms.Label();
        this.txtKullaniciAdi  = new System.Windows.Forms.TextBox();
        this.lblSifre         = new System.Windows.Forms.Label();
        this.txtSifre         = new System.Windows.Forms.TextBox();
        this.chkBeniHatirla   = new System.Windows.Forms.CheckBox();
        this.btnGiris         = new System.Windows.Forms.Button();
        this.btnCikis         = new System.Windows.Forms.Button();
        this.lblVarsayilan    = new System.Windows.Forms.Label();
        this.pnlMain.SuspendLayout();
        this.SuspendLayout();

        // pnlMain
        this.pnlMain.BackColor = System.Drawing.Color.FromArgb(245, 245, 252);
        this.pnlMain.Controls.Add(this.lblBaslik);
        this.pnlMain.Controls.Add(this.lblAltBaslik);
        this.pnlMain.Controls.Add(this.lblKullaniciAdi);
        this.pnlMain.Controls.Add(this.txtKullaniciAdi);
        this.pnlMain.Controls.Add(this.lblSifre);
        this.pnlMain.Controls.Add(this.txtSifre);
        this.pnlMain.Controls.Add(this.chkBeniHatirla);
        this.pnlMain.Controls.Add(this.btnGiris);
        this.pnlMain.Controls.Add(this.btnCikis);
        this.pnlMain.Controls.Add(this.lblVarsayilan);
        this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlMain.Name = "pnlMain";
        this.pnlMain.TabIndex = 0;

        // lblBaslik
        this.lblBaslik.AutoSize  = false;
        this.lblBaslik.Font      = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 30, 90);
        this.lblBaslik.Location  = new System.Drawing.Point(0, 55);
        this.lblBaslik.Name      = "lblBaslik";
        this.lblBaslik.Size      = new System.Drawing.Size(420, 42);
        this.lblBaslik.TabIndex  = 0;
        this.lblBaslik.Text      = "Kırtasiye Otomasyonu";
        this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // lblAltBaslik
        this.lblAltBaslik.AutoSize  = false;
        this.lblAltBaslik.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.lblAltBaslik.ForeColor = System.Drawing.Color.Gray;
        this.lblAltBaslik.Location  = new System.Drawing.Point(0, 102);
        this.lblAltBaslik.Name      = "lblAltBaslik";
        this.lblAltBaslik.Size      = new System.Drawing.Size(420, 22);
        this.lblAltBaslik.TabIndex  = 1;
        this.lblAltBaslik.Text      = "Sisteme giriş yapın";
        this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // lblKullaniciAdi
        this.lblKullaniciAdi.AutoSize  = true;
        this.lblKullaniciAdi.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblKullaniciAdi.ForeColor = System.Drawing.Color.FromArgb(50, 50, 110);
        this.lblKullaniciAdi.Location  = new System.Drawing.Point(60, 155);
        this.lblKullaniciAdi.Name      = "lblKullaniciAdi";
        this.lblKullaniciAdi.TabIndex  = 2;
        this.lblKullaniciAdi.Text      = "Kullanıcı Adı";

        // txtKullaniciAdi
        this.txtKullaniciAdi.Font     = new System.Drawing.Font("Segoe UI", 10F);
        this.txtKullaniciAdi.Location = new System.Drawing.Point(60, 175);
        this.txtKullaniciAdi.MaxLength= 50;
        this.txtKullaniciAdi.Name     = "txtKullaniciAdi";
        this.txtKullaniciAdi.Size     = new System.Drawing.Size(300, 30);
        this.txtKullaniciAdi.TabIndex = 0;

        // lblSifre
        this.lblSifre.AutoSize  = true;
        this.lblSifre.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblSifre.ForeColor = System.Drawing.Color.FromArgb(50, 50, 110);
        this.lblSifre.Location  = new System.Drawing.Point(60, 222);
        this.lblSifre.Name      = "lblSifre";
        this.lblSifre.TabIndex  = 4;
        this.lblSifre.Text      = "Şifre";

        // txtSifre
        this.txtSifre.Font         = new System.Drawing.Font("Segoe UI", 10F);
        this.txtSifre.Location     = new System.Drawing.Point(60, 242);
        this.txtSifre.MaxLength    = 50;
        this.txtSifre.Name         = "txtSifre";
        this.txtSifre.PasswordChar = '*';
        this.txtSifre.Size         = new System.Drawing.Size(300, 30);
        this.txtSifre.TabIndex     = 1;

        // chkBeniHatirla
        this.chkBeniHatirla.AutoSize  = true;
        this.chkBeniHatirla.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.chkBeniHatirla.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
        this.chkBeniHatirla.Location  = new System.Drawing.Point(60, 286);
        this.chkBeniHatirla.Name      = "chkBeniHatirla";
        this.chkBeniHatirla.TabIndex  = 2;
        this.chkBeniHatirla.Text      = "Beni Hatırla";

        // btnGiris
        this.btnGiris.BackColor              = System.Drawing.Color.FromArgb(41, 128, 185);
        this.btnGiris.FlatAppearance.BorderSize = 0;
        this.btnGiris.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnGiris.Font                   = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.btnGiris.ForeColor              = System.Drawing.Color.White;
        this.btnGiris.Location               = new System.Drawing.Point(60, 320);
        this.btnGiris.Name                   = "btnGiris";
        this.btnGiris.Size                   = new System.Drawing.Size(300, 42);
        this.btnGiris.TabIndex               = 3;
        this.btnGiris.Text                   = "Giriş Yap";
        this.btnGiris.UseVisualStyleBackColor = false;
        this.btnGiris.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnGiris.Click                  += new System.EventHandler(this.btnGiris_Click);

        // btnCikis
        this.btnCikis.BackColor              = System.Drawing.Color.FromArgb(189, 195, 199);
        this.btnCikis.FlatAppearance.BorderSize = 0;
        this.btnCikis.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnCikis.Font                   = new System.Drawing.Font("Segoe UI", 9F);
        this.btnCikis.ForeColor              = System.Drawing.Color.FromArgb(50, 50, 50);
        this.btnCikis.Location               = new System.Drawing.Point(60, 374);
        this.btnCikis.Name                   = "btnCikis";
        this.btnCikis.Size                   = new System.Drawing.Size(300, 32);
        this.btnCikis.TabIndex               = 4;
        this.btnCikis.Text                   = "Çıkış";
        this.btnCikis.UseVisualStyleBackColor = false;
        this.btnCikis.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnCikis.Click                  += new System.EventHandler(this.btnCikis_Click);

        // lblVarsayilan
        this.lblVarsayilan.AutoSize  = false;
        this.lblVarsayilan.Font      = new System.Drawing.Font("Segoe UI", 8F);
        this.lblVarsayilan.ForeColor = System.Drawing.Color.Gray;
        this.lblVarsayilan.Location  = new System.Drawing.Point(0, 425);
        this.lblVarsayilan.Name      = "lblVarsayilan";
        this.lblVarsayilan.Size      = new System.Drawing.Size(420, 18);
        this.lblVarsayilan.TabIndex  = 9;
        this.lblVarsayilan.Text      = "Varsayılan: admin / admin123";
        this.lblVarsayilan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // LoginForm
        this.AcceptButton       = this.btnGiris;
        this.CancelButton       = this.btnCikis;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode      = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor          = System.Drawing.Color.FromArgb(245, 245, 252);
        this.ClientSize         = new System.Drawing.Size(420, 460);
        this.Controls.Add(this.pnlMain);
        this.FormBorderStyle    = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox        = false;
        this.MinimizeBox        = false;
        this.Name               = "LoginForm";
        this.StartPosition      = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text               = "Kırtasiye Otomasyonu - Giriş";

        this.pnlMain.ResumeLayout(false);
        this.pnlMain.PerformLayout();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Panel    pnlMain;
    private System.Windows.Forms.Label   lblBaslik;
    private System.Windows.Forms.Label   lblAltBaslik;
    private System.Windows.Forms.Label   lblKullaniciAdi;
    private System.Windows.Forms.TextBox txtKullaniciAdi;
    private System.Windows.Forms.Label   lblSifre;
    private System.Windows.Forms.TextBox txtSifre;
    private System.Windows.Forms.CheckBox chkBeniHatirla;
    private System.Windows.Forms.Button  btnGiris;
    private System.Windows.Forms.Button  btnCikis;
    private System.Windows.Forms.Label   lblVarsayilan;
}
