namespace KirtasiyeOtomasyonu;

partial class SatisForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.grpSatis        = new System.Windows.Forms.GroupBox();
        this.lblUrun         = new System.Windows.Forms.Label();
        this.cmbUrun         = new System.Windows.Forms.ComboBox();
        this.lblAdet         = new System.Windows.Forms.Label();
        this.nudAdet         = new System.Windows.Forms.NumericUpDown();
        this.lblStokBilgi    = new System.Windows.Forms.Label();
        this.lblToplamLabel  = new System.Windows.Forms.Label();
        this.lblToplamTutar  = new System.Windows.Forms.Label();
        this.btnSatisYap     = new System.Windows.Forms.Button();
        this.btnIptal        = new System.Windows.Forms.Button();

        this.grpSatis.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).BeginInit();
        this.SuspendLayout();

        // ── grpSatis ─────────────────────────────────────────────────
        this.grpSatis.Controls.Add(this.lblUrun);
        this.grpSatis.Controls.Add(this.cmbUrun);
        this.grpSatis.Controls.Add(this.lblAdet);
        this.grpSatis.Controls.Add(this.nudAdet);
        this.grpSatis.Controls.Add(this.lblStokBilgi);
        this.grpSatis.Controls.Add(this.lblToplamLabel);
        this.grpSatis.Controls.Add(this.lblToplamTutar);
        this.grpSatis.Controls.Add(this.btnSatisYap);
        this.grpSatis.Controls.Add(this.btnIptal);
        this.grpSatis.Font     = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.grpSatis.Location = new System.Drawing.Point(20, 20);
        this.grpSatis.Name     = "grpSatis";
        this.grpSatis.Size     = new System.Drawing.Size(440, 280);
        this.grpSatis.TabIndex = 0;
        this.grpSatis.Text     = "Satış Yap";

        // Ürün Seç
        this.lblUrun.AutoSize = true;
        this.lblUrun.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblUrun.Location = new System.Drawing.Point(12, 32);
        this.lblUrun.Name     = "lblUrun";
        this.lblUrun.Text     = "Ürün Seçin:";

        this.cmbUrun.DropDownStyle       = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbUrun.Font                = new System.Drawing.Font("Segoe UI", 9F);
        this.cmbUrun.FormattingEnabled   = true;
        this.cmbUrun.Location            = new System.Drawing.Point(110, 29);
        this.cmbUrun.Name                = "cmbUrun";
        this.cmbUrun.Size                = new System.Drawing.Size(300, 23);
        this.cmbUrun.TabIndex            = 0;
        this.cmbUrun.SelectedIndexChanged += new System.EventHandler(this.cmbUrun_SelectedIndexChanged);

        // Adet
        this.lblAdet.AutoSize = true;
        this.lblAdet.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblAdet.Location = new System.Drawing.Point(12, 70);
        this.lblAdet.Name     = "lblAdet";
        this.lblAdet.Text     = "Adet:";

        this.nudAdet.Font     = new System.Drawing.Font("Segoe UI", 10F);
        this.nudAdet.Location = new System.Drawing.Point(110, 67);
        this.nudAdet.Minimum  = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudAdet.Maximum  = new decimal(new int[] { 9999, 0, 0, 0 });
        this.nudAdet.Name     = "nudAdet";
        this.nudAdet.Size     = new System.Drawing.Size(100, 27);
        this.nudAdet.TabIndex = 1;
        this.nudAdet.Value    = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudAdet.ValueChanged += new System.EventHandler(this.nudAdet_ValueChanged);

        // Stok bilgisi
        this.lblStokBilgi.AutoSize  = true;
        this.lblStokBilgi.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
        this.lblStokBilgi.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
        this.lblStokBilgi.Location  = new System.Drawing.Point(230, 71);
        this.lblStokBilgi.Name      = "lblStokBilgi";
        this.lblStokBilgi.Text      = "Mevcut Stok: -";

        // Toplam tutar
        this.lblToplamLabel.AutoSize  = true;
        this.lblToplamLabel.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblToplamLabel.Location  = new System.Drawing.Point(12, 115);
        this.lblToplamLabel.Name      = "lblToplamLabel";
        this.lblToplamLabel.Text      = "Toplam Tutar:";

        this.lblToplamTutar.AutoSize  = false;
        this.lblToplamTutar.Font      = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblToplamTutar.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
        this.lblToplamTutar.Location  = new System.Drawing.Point(110, 105);
        this.lblToplamTutar.Name      = "lblToplamTutar";
        this.lblToplamTutar.Size      = new System.Drawing.Size(250, 40);
        this.lblToplamTutar.Text      = "0,00 ₺";

        // btnSatisYap
        this.btnSatisYap.BackColor              = System.Drawing.Color.FromArgb(41, 128, 185);
        this.btnSatisYap.FlatAppearance.BorderSize = 0;
        this.btnSatisYap.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnSatisYap.Font                   = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.btnSatisYap.ForeColor              = System.Drawing.Color.White;
        this.btnSatisYap.Location               = new System.Drawing.Point(30, 185);
        this.btnSatisYap.Name                   = "btnSatisYap";
        this.btnSatisYap.Size                   = new System.Drawing.Size(180, 45);
        this.btnSatisYap.TabIndex               = 2;
        this.btnSatisYap.Text                   = "Satış Yap";
        this.btnSatisYap.UseVisualStyleBackColor = false;
        this.btnSatisYap.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnSatisYap.Click                  += new System.EventHandler(this.btnSatisYap_Click);

        // btnIptal
        this.btnIptal.BackColor              = System.Drawing.Color.FromArgb(149, 165, 166);
        this.btnIptal.FlatAppearance.BorderSize = 0;
        this.btnIptal.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnIptal.Font                   = new System.Drawing.Font("Segoe UI", 10F);
        this.btnIptal.ForeColor              = System.Drawing.Color.White;
        this.btnIptal.Location               = new System.Drawing.Point(230, 185);
        this.btnIptal.Name                   = "btnIptal";
        this.btnIptal.Size                   = new System.Drawing.Size(150, 45);
        this.btnIptal.TabIndex               = 3;
        this.btnIptal.Text                   = "Sıfırla";
        this.btnIptal.UseVisualStyleBackColor = false;
        this.btnIptal.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnIptal.Click                  += new System.EventHandler(this.btnIptal_Click);

        // ── SatisForm ─────────────────────────────────────────────────
        this.AcceptButton       = this.btnSatisYap;
        this.CancelButton       = this.btnIptal;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode      = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor          = System.Drawing.Color.FromArgb(240, 242, 248);
        this.ClientSize         = new System.Drawing.Size(500, 340);
        this.Controls.Add(this.grpSatis);
        this.Name               = "SatisForm";
        this.Text               = "Satış İşlemi";
        this.Load              += new System.EventHandler(this.SatisForm_Load);

        this.grpSatis.ResumeLayout(false);
        this.grpSatis.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).EndInit();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.GroupBox      grpSatis;
    private System.Windows.Forms.Label         lblUrun;
    private System.Windows.Forms.ComboBox      cmbUrun;
    private System.Windows.Forms.Label         lblAdet;
    private System.Windows.Forms.NumericUpDown nudAdet;
    private System.Windows.Forms.Label         lblStokBilgi;
    private System.Windows.Forms.Label         lblToplamLabel;
    private System.Windows.Forms.Label         lblToplamTutar;
    private System.Windows.Forms.Button        btnSatisYap;
    private System.Windows.Forms.Button        btnIptal;
}
