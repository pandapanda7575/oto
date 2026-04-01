namespace KirtasiyeOtomasyonu;

partial class StokForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components  = new System.ComponentModel.Container();

        // Panels
        this.pnlArama    = new System.Windows.Forms.Panel();
        this.pnlGiris    = new System.Windows.Forms.GroupBox();

        // Arama
        this.lblArama    = new System.Windows.Forms.Label();
        this.txtArama    = new System.Windows.Forms.TextBox();

        // Labels
        this.lblUrunAdi  = new System.Windows.Forms.Label();
        this.lblKategori = new System.Windows.Forms.Label();
        this.lblFiyat    = new System.Windows.Forms.Label();
        this.lblBarkod   = new System.Windows.Forms.Label();
        this.lblStok     = new System.Windows.Forms.Label();
        this.lblFoto     = new System.Windows.Forms.Label();

        // TextBoxes
        this.txtUrunAdi  = new System.Windows.Forms.TextBox();
        this.txtKategori = new System.Windows.Forms.TextBox();
        this.txtFiyat    = new System.Windows.Forms.TextBox();
        this.txtBarkod   = new System.Windows.Forms.TextBox();
        this.txtFotoPath = new System.Windows.Forms.TextBox();

        // NumericUpDown
        this.nudStok     = new System.Windows.Forms.NumericUpDown();

        // PictureBox
        this.picUrun     = new System.Windows.Forms.PictureBox();

        // Buttons
        this.btnKaydet   = new System.Windows.Forms.Button();
        this.btnSil      = new System.Windows.Forms.Button();
        this.btnTemizle  = new System.Windows.Forms.Button();
        this.btnFotoSec  = new System.Windows.Forms.Button();

        // DataGridView
        this.dgvUrunler  = new System.Windows.Forms.DataGridView();

        // ContextMenuStrip
        this.contextMenu1     = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.menuCtxKopyala   = new System.Windows.Forms.ToolStripMenuItem();
        this.menuCtxSil       = new System.Windows.Forms.ToolStripMenuItem();
        this.menuCtxSep       = new System.Windows.Forms.ToolStripSeparator();
        this.menuCtxYenile    = new System.Windows.Forms.ToolStripMenuItem();

        this.pnlArama.SuspendLayout();
        this.pnlGiris.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudStok)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.picUrun)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
        this.contextMenu1.SuspendLayout();
        this.SuspendLayout();

        // ── pnlArama ─────────────────────────────────────────────────
        this.pnlArama.BackColor = System.Drawing.Color.FromArgb(230, 232, 245);
        this.pnlArama.Controls.Add(this.txtArama);
        this.pnlArama.Controls.Add(this.lblArama);
        this.pnlArama.Dock     = System.Windows.Forms.DockStyle.Top;
        this.pnlArama.Name     = "pnlArama";
        this.pnlArama.Size     = new System.Drawing.Size(950, 38);
        this.pnlArama.TabIndex = 0;

        this.lblArama.AutoSize = true;
        this.lblArama.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblArama.Location = new System.Drawing.Point(8, 11);
        this.lblArama.Name     = "lblArama";
        this.lblArama.Text     = "Ara:";

        this.txtArama.Font            = new System.Drawing.Font("Segoe UI", 9F);
        this.txtArama.Location        = new System.Drawing.Point(42, 7);
        this.txtArama.Name            = "txtArama";
        this.txtArama.PlaceholderText = "Ürün adı, barkod veya kategori...";
        this.txtArama.Size            = new System.Drawing.Size(340, 23);
        this.txtArama.TabIndex        = 0;
        this.txtArama.TextChanged    += new System.EventHandler(this.txtArama_TextChanged);

        // ── pnlGiris (GroupBox) ───────────────────────────────────────
        this.pnlGiris.Dock     = System.Windows.Forms.DockStyle.Top;
        this.pnlGiris.Font     = new System.Drawing.Font("Segoe UI", 9F);
        this.pnlGiris.Location = new System.Drawing.Point(0, 38);
        this.pnlGiris.Name     = "pnlGiris";
        this.pnlGiris.Size     = new System.Drawing.Size(950, 200);
        this.pnlGiris.TabIndex = 1;
        this.pnlGiris.Text     = "Ürün Bilgileri";

        this.pnlGiris.Controls.Add(this.lblUrunAdi);
        this.pnlGiris.Controls.Add(this.txtUrunAdi);
        this.pnlGiris.Controls.Add(this.lblKategori);
        this.pnlGiris.Controls.Add(this.txtKategori);
        this.pnlGiris.Controls.Add(this.lblFiyat);
        this.pnlGiris.Controls.Add(this.txtFiyat);
        this.pnlGiris.Controls.Add(this.lblBarkod);
        this.pnlGiris.Controls.Add(this.txtBarkod);
        this.pnlGiris.Controls.Add(this.lblStok);
        this.pnlGiris.Controls.Add(this.nudStok);
        this.pnlGiris.Controls.Add(this.lblFoto);
        this.pnlGiris.Controls.Add(this.txtFotoPath);
        this.pnlGiris.Controls.Add(this.btnFotoSec);
        this.pnlGiris.Controls.Add(this.picUrun);
        this.pnlGiris.Controls.Add(this.btnKaydet);
        this.pnlGiris.Controls.Add(this.btnSil);
        this.pnlGiris.Controls.Add(this.btnTemizle);

        // Sol sütun: Ürün Adı (y=22)
        this.lblUrunAdi.AutoSize = true;
        this.lblUrunAdi.Font     = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.lblUrunAdi.Location = new System.Drawing.Point(10, 25);
        this.lblUrunAdi.Name     = "lblUrunAdi";
        this.lblUrunAdi.Text     = "Ürün Adı:";

        this.txtUrunAdi.Location  = new System.Drawing.Point(80, 22);
        this.txtUrunAdi.MaxLength = 100;
        this.txtUrunAdi.Name      = "txtUrunAdi";
        this.txtUrunAdi.Size      = new System.Drawing.Size(180, 23);
        this.txtUrunAdi.TabIndex  = 0;
        this.txtUrunAdi.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHarfOnly_KeyPress);

        // Kategori (y=52)
        this.lblKategori.AutoSize = true;
        this.lblKategori.Font     = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.lblKategori.Location = new System.Drawing.Point(10, 55);
        this.lblKategori.Name     = "lblKategori";
        this.lblKategori.Text     = "Kategori:";

        this.txtKategori.Location  = new System.Drawing.Point(80, 52);
        this.txtKategori.MaxLength = 60;
        this.txtKategori.Name      = "txtKategori";
        this.txtKategori.Size      = new System.Drawing.Size(180, 23);
        this.txtKategori.TabIndex  = 1;
        this.txtKategori.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHarfOnly_KeyPress);

        // Fiyat (y=82)
        this.lblFiyat.AutoSize = true;
        this.lblFiyat.Font     = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.lblFiyat.Location = new System.Drawing.Point(10, 85);
        this.lblFiyat.Name     = "lblFiyat";
        this.lblFiyat.Text     = "Fiyat (TL):";

        this.txtFiyat.Location  = new System.Drawing.Point(80, 82);
        this.txtFiyat.MaxLength = 12;
        this.txtFiyat.Name      = "txtFiyat";
        this.txtFiyat.Size      = new System.Drawing.Size(120, 23);
        this.txtFiyat.TabIndex  = 2;
        this.txtFiyat.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSayiOnly_KeyPress);

        // Barkod (y=112)
        this.lblBarkod.AutoSize = true;
        this.lblBarkod.Font     = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.lblBarkod.Location = new System.Drawing.Point(10, 115);
        this.lblBarkod.Name     = "lblBarkod";
        this.lblBarkod.Text     = "Barkod:";

        this.txtBarkod.Location  = new System.Drawing.Point(80, 112);
        this.txtBarkod.MaxLength = 30;
        this.txtBarkod.Name      = "txtBarkod";
        this.txtBarkod.Size      = new System.Drawing.Size(180, 23);
        this.txtBarkod.TabIndex  = 3;
        this.txtBarkod.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBarkodOnly_KeyPress);

        // Stok (y=142)
        this.lblStok.AutoSize = true;
        this.lblStok.Font     = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.lblStok.Location = new System.Drawing.Point(10, 145);
        this.lblStok.Name     = "lblStok";
        this.lblStok.Text     = "Stok Adedi:";

        this.nudStok.Location = new System.Drawing.Point(80, 142);
        this.nudStok.Maximum  = new decimal(new int[] { 99999, 0, 0, 0 });
        this.nudStok.Name     = "nudStok";
        this.nudStok.Size     = new System.Drawing.Size(100, 23);
        this.nudStok.TabIndex = 4;

        // Fotoğraf yolu (y=172)
        this.lblFoto.AutoSize = true;
        this.lblFoto.Font     = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.lblFoto.Location = new System.Drawing.Point(10, 175);
        this.lblFoto.Name     = "lblFoto";
        this.lblFoto.Text     = "Fotoğraf:";

        this.txtFotoPath.Location  = new System.Drawing.Point(80, 172);
        this.txtFotoPath.Name      = "txtFotoPath";
        this.txtFotoPath.ReadOnly  = true;
        this.txtFotoPath.Size      = new System.Drawing.Size(180, 23);
        this.txtFotoPath.TabIndex  = 6;

        this.btnFotoSec.Location               = new System.Drawing.Point(268, 172);
        this.btnFotoSec.Name                   = "btnFotoSec";
        this.btnFotoSec.Size                   = new System.Drawing.Size(80, 23);
        this.btnFotoSec.TabIndex               = 7;
        this.btnFotoSec.Text                   = "Seç...";
        this.btnFotoSec.UseVisualStyleBackColor = true;
        this.btnFotoSec.Click                  += new System.EventHandler(this.btnFotoSec_Click);

        // PictureBox (sağ taraf)
        this.picUrun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picUrun.Location    = new System.Drawing.Point(760, 20);
        this.picUrun.Name        = "picUrun";
        this.picUrun.Size        = new System.Drawing.Size(160, 160);
        this.picUrun.SizeMode    = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picUrun.TabIndex    = 8;
        this.picUrun.TabStop     = false;

        // Buttons (alt row)
        this.btnKaydet.BackColor              = System.Drawing.Color.FromArgb(39, 174, 96);
        this.btnKaydet.FlatAppearance.BorderSize = 0;
        this.btnKaydet.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnKaydet.Font                   = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnKaydet.ForeColor              = System.Drawing.Color.White;
        this.btnKaydet.Location               = new System.Drawing.Point(390, 22);
        this.btnKaydet.Name                   = "btnKaydet";
        this.btnKaydet.Size                   = new System.Drawing.Size(130, 35);
        this.btnKaydet.TabIndex               = 5;
        this.btnKaydet.Text                   = "Kaydet (Ekle)";
        this.btnKaydet.UseVisualStyleBackColor = false;
        this.btnKaydet.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnKaydet.Click                  += new System.EventHandler(this.btnKaydet_Click);

        this.btnSil.BackColor              = System.Drawing.Color.FromArgb(231, 76, 60);
        this.btnSil.FlatAppearance.BorderSize = 0;
        this.btnSil.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnSil.Font                   = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnSil.ForeColor              = System.Drawing.Color.White;
        this.btnSil.Location               = new System.Drawing.Point(390, 65);
        this.btnSil.Name                   = "btnSil";
        this.btnSil.Size                   = new System.Drawing.Size(130, 35);
        this.btnSil.TabIndex               = 9;
        this.btnSil.Text                   = "Sil";
        this.btnSil.UseVisualStyleBackColor = false;
        this.btnSil.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnSil.Click                  += new System.EventHandler(this.btnSil_Click);

        this.btnTemizle.BackColor              = System.Drawing.Color.FromArgb(149, 165, 166);
        this.btnTemizle.FlatAppearance.BorderSize = 0;
        this.btnTemizle.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnTemizle.Font                   = new System.Drawing.Font("Segoe UI", 9F);
        this.btnTemizle.ForeColor              = System.Drawing.Color.White;
        this.btnTemizle.Location               = new System.Drawing.Point(390, 108);
        this.btnTemizle.Name                   = "btnTemizle";
        this.btnTemizle.Size                   = new System.Drawing.Size(130, 35);
        this.btnTemizle.TabIndex               = 10;
        this.btnTemizle.Text                   = "Temizle";
        this.btnTemizle.UseVisualStyleBackColor = false;
        this.btnTemizle.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnTemizle.Click                  += new System.EventHandler(this.btnTemizle_Click);

        // ── ContextMenuStrip ──────────────────────────────────────────
        this.contextMenu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuCtxKopyala, this.menuCtxSil, this.menuCtxSep, this.menuCtxYenile });
        this.contextMenu1.Name = "contextMenu1";

        this.menuCtxKopyala.Name   = "menuCtxKopyala";
        this.menuCtxKopyala.Text   = "Kopyala";
        this.menuCtxKopyala.Click += new System.EventHandler(this.menuCtxKopyala_Click);

        this.menuCtxSil.Name   = "menuCtxSil";
        this.menuCtxSil.Text   = "Sil";
        this.menuCtxSil.Click += new System.EventHandler(this.menuCtxSil_Click);

        this.menuCtxSep.Name = "menuCtxSep";

        this.menuCtxYenile.Name   = "menuCtxYenile";
        this.menuCtxYenile.Text   = "Yenile";
        this.menuCtxYenile.Click += new System.EventHandler(this.menuCtxYenile_Click);

        // ── DataGridView ──────────────────────────────────────────────
        this.dgvUrunler.AllowUserToAddRows    = false;
        this.dgvUrunler.AllowUserToDeleteRows = false;
        this.dgvUrunler.AutoSizeColumnsMode   = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvUrunler.ContextMenuStrip      = this.contextMenu1;
        this.dgvUrunler.Dock                  = System.Windows.Forms.DockStyle.Fill;
        this.dgvUrunler.Name                  = "dgvUrunler";
        this.dgvUrunler.ReadOnly              = true;
        this.dgvUrunler.RowTemplate.Height    = 26;
        this.dgvUrunler.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvUrunler.TabIndex              = 11;
        this.dgvUrunler.CellClick            += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUrunler_CellClick);

        // ── StokForm ─────────────────────────────────────────────────
        this.AcceptButton       = this.btnKaydet;
        this.CancelButton       = this.btnTemizle;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode      = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize         = new System.Drawing.Size(950, 580);
        this.Controls.Add(this.dgvUrunler);
        this.Controls.Add(this.pnlGiris);
        this.Controls.Add(this.pnlArama);
        this.MinimumSize        = new System.Drawing.Size(700, 500);
        this.Name               = "StokForm";
        this.Text               = "Stok Yönetimi";
        this.Load              += new System.EventHandler(this.StokForm_Load);

        this.pnlArama.ResumeLayout(false);
        this.pnlArama.PerformLayout();
        this.pnlGiris.ResumeLayout(false);
        this.pnlGiris.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudStok)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.picUrun)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
        this.contextMenu1.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Panel          pnlArama;
    private System.Windows.Forms.GroupBox       pnlGiris;
    private System.Windows.Forms.Label          lblArama;
    private System.Windows.Forms.TextBox        txtArama;
    private System.Windows.Forms.Label          lblUrunAdi;
    private System.Windows.Forms.Label          lblKategori;
    private System.Windows.Forms.Label          lblFiyat;
    private System.Windows.Forms.Label          lblBarkod;
    private System.Windows.Forms.Label          lblStok;
    private System.Windows.Forms.Label          lblFoto;
    private System.Windows.Forms.TextBox        txtUrunAdi;
    private System.Windows.Forms.TextBox        txtKategori;
    private System.Windows.Forms.TextBox        txtFiyat;
    private System.Windows.Forms.TextBox        txtBarkod;
    private System.Windows.Forms.TextBox        txtFotoPath;
    private System.Windows.Forms.NumericUpDown  nudStok;
    private System.Windows.Forms.PictureBox     picUrun;
    private System.Windows.Forms.Button         btnKaydet;
    private System.Windows.Forms.Button         btnSil;
    private System.Windows.Forms.Button         btnTemizle;
    private System.Windows.Forms.Button         btnFotoSec;
    private System.Windows.Forms.DataGridView   dgvUrunler;
    private System.Windows.Forms.ContextMenuStrip contextMenu1;
    private System.Windows.Forms.ToolStripMenuItem menuCtxKopyala;
    private System.Windows.Forms.ToolStripMenuItem menuCtxSil;
    private System.Windows.Forms.ToolStripSeparator menuCtxSep;
    private System.Windows.Forms.ToolStripMenuItem menuCtxYenile;
}
