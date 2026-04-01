namespace KirtasiyeOtomasyonu;

partial class RaporForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.pnlFiltre       = new System.Windows.Forms.Panel();
        this.lblBaslangic    = new System.Windows.Forms.Label();
        this.dtpBaslangic    = new System.Windows.Forms.DateTimePicker();
        this.lblBitis        = new System.Windows.Forms.Label();
        this.dtpBitis        = new System.Windows.Forms.DateTimePicker();
        this.btnFiltrele     = new System.Windows.Forms.Button();
        this.btnTumunuGoster = new System.Windows.Forms.Button();
        this.lblToplamSatis  = new System.Windows.Forms.Label();
        this.dgvSatislar     = new System.Windows.Forms.DataGridView();

        this.pnlFiltre.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).BeginInit();
        this.SuspendLayout();

        // ── pnlFiltre ─────────────────────────────────────────────────
        this.pnlFiltre.BackColor = System.Drawing.Color.FromArgb(230, 232, 245);
        this.pnlFiltre.Controls.Add(this.lblBaslangic);
        this.pnlFiltre.Controls.Add(this.dtpBaslangic);
        this.pnlFiltre.Controls.Add(this.lblBitis);
        this.pnlFiltre.Controls.Add(this.dtpBitis);
        this.pnlFiltre.Controls.Add(this.btnFiltrele);
        this.pnlFiltre.Controls.Add(this.btnTumunuGoster);
        this.pnlFiltre.Controls.Add(this.lblToplamSatis);
        this.pnlFiltre.Dock     = System.Windows.Forms.DockStyle.Top;
        this.pnlFiltre.Name     = "pnlFiltre";
        this.pnlFiltre.Size     = new System.Drawing.Size(900, 75);
        this.pnlFiltre.TabIndex = 0;
        this.pnlFiltre.Padding  = new System.Windows.Forms.Padding(5);

        // Başlangıç tarihi
        this.lblBaslangic.AutoSize = true;
        this.lblBaslangic.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblBaslangic.Location = new System.Drawing.Point(8, 12);
        this.lblBaslangic.Name     = "lblBaslangic";
        this.lblBaslangic.Text     = "Başlangıç:";

        this.dtpBaslangic.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpBaslangic.Location = new System.Drawing.Point(80, 8);
        this.dtpBaslangic.Name     = "dtpBaslangic";
        this.dtpBaslangic.Size     = new System.Drawing.Size(120, 23);
        this.dtpBaslangic.TabIndex = 0;

        // Bitiş tarihi
        this.lblBitis.AutoSize = true;
        this.lblBitis.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblBitis.Location = new System.Drawing.Point(215, 12);
        this.lblBitis.Name     = "lblBitis";
        this.lblBitis.Text     = "Bitiş:";

        this.dtpBitis.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpBitis.Location = new System.Drawing.Point(260, 8);
        this.dtpBitis.Name     = "dtpBitis";
        this.dtpBitis.Size     = new System.Drawing.Size(120, 23);
        this.dtpBitis.TabIndex = 1;

        // btnFiltrele
        this.btnFiltrele.BackColor              = System.Drawing.Color.FromArgb(41, 128, 185);
        this.btnFiltrele.FlatAppearance.BorderSize = 0;
        this.btnFiltrele.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnFiltrele.Font                   = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnFiltrele.ForeColor              = System.Drawing.Color.White;
        this.btnFiltrele.Location               = new System.Drawing.Point(395, 6);
        this.btnFiltrele.Name                   = "btnFiltrele";
        this.btnFiltrele.Size                   = new System.Drawing.Size(100, 28);
        this.btnFiltrele.TabIndex               = 2;
        this.btnFiltrele.Text                   = "Filtrele";
        this.btnFiltrele.UseVisualStyleBackColor = false;
        this.btnFiltrele.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnFiltrele.Click                  += new System.EventHandler(this.btnFiltrele_Click);

        // btnTumunuGoster
        this.btnTumunuGoster.BackColor              = System.Drawing.Color.FromArgb(127, 140, 141);
        this.btnTumunuGoster.FlatAppearance.BorderSize = 0;
        this.btnTumunuGoster.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnTumunuGoster.Font                   = new System.Drawing.Font("Segoe UI", 9F);
        this.btnTumunuGoster.ForeColor              = System.Drawing.Color.White;
        this.btnTumunuGoster.Location               = new System.Drawing.Point(505, 6);
        this.btnTumunuGoster.Name                   = "btnTumunuGoster";
        this.btnTumunuGoster.Size                   = new System.Drawing.Size(110, 28);
        this.btnTumunuGoster.TabIndex               = 3;
        this.btnTumunuGoster.Text                   = "Tümünü Göster";
        this.btnTumunuGoster.UseVisualStyleBackColor = false;
        this.btnTumunuGoster.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnTumunuGoster.Click                  += new System.EventHandler(this.btnTumunuGoster_Click);

        // lblToplamSatis (ikinci satır)
        this.lblToplamSatis.AutoSize  = false;
        this.lblToplamSatis.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblToplamSatis.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
        this.lblToplamSatis.Location  = new System.Drawing.Point(8, 45);
        this.lblToplamSatis.Name      = "lblToplamSatis";
        this.lblToplamSatis.Size      = new System.Drawing.Size(700, 22);
        this.lblToplamSatis.Text      = "Toplam İşlem: 0  |  Toplam Adet: 0  |  Ciro: 0,00 ₺";

        // ── dgvSatislar ───────────────────────────────────────────────
        this.dgvSatislar.AllowUserToAddRows    = false;
        this.dgvSatislar.AllowUserToDeleteRows = false;
        this.dgvSatislar.AutoSizeColumnsMode   = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvSatislar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvSatislar.Dock                  = System.Windows.Forms.DockStyle.Fill;
        this.dgvSatislar.Name                  = "dgvSatislar";
        this.dgvSatislar.ReadOnly              = true;
        this.dgvSatislar.RowTemplate.Height    = 26;
        this.dgvSatislar.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvSatislar.TabIndex              = 4;

        // ── RaporForm ─────────────────────────────────────────────────
        this.AcceptButton       = this.btnFiltrele;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode      = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor          = System.Drawing.Color.FromArgb(240, 242, 248);
        this.ClientSize         = new System.Drawing.Size(900, 550);
        this.Controls.Add(this.dgvSatislar);
        this.Controls.Add(this.pnlFiltre);
        this.MinimumSize        = new System.Drawing.Size(700, 400);
        this.Name               = "RaporForm";
        this.Text               = "Satış Raporları";
        this.Load              += new System.EventHandler(this.RaporForm_Load);

        this.pnlFiltre.ResumeLayout(false);
        this.pnlFiltre.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).EndInit();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Panel          pnlFiltre;
    private System.Windows.Forms.Label          lblBaslangic;
    private System.Windows.Forms.DateTimePicker dtpBaslangic;
    private System.Windows.Forms.Label          lblBitis;
    private System.Windows.Forms.DateTimePicker dtpBitis;
    private System.Windows.Forms.Button         btnFiltrele;
    private System.Windows.Forms.Button         btnTumunuGoster;
    private System.Windows.Forms.Label          lblToplamSatis;
    private System.Windows.Forms.DataGridView   dgvSatislar;
}
