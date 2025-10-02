namespace BTVN
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.oVanBan = new System.Windows.Forms.RichTextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnThemTrang = new System.Windows.Forms.ToolStripButton();
            this.btnLuu = new System.Windows.Forms.ToolStripButton();
            this.cboFont = new System.Windows.Forms.ToolStripComboBox();
            this.cboSize = new System.Windows.Forms.ToolStripComboBox();
            this.btnDam = new System.Windows.Forms.ToolStripButton();
            this.btnGachChan = new System.Windows.Forms.ToolStripButton();
            this.btnNghieng = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTaoMoi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMoTep = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLuu = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDinhDangFont = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // oVanBan
            // 
            this.oVanBan.Location = new System.Drawing.Point(2, 55);
            this.oVanBan.Name = "oVanBan";
            this.oVanBan.Size = new System.Drawing.Size(797, 399);
            this.oVanBan.TabIndex = 7;
            this.oVanBan.Text = "";
            this.oVanBan.TextChanged += new System.EventHandler(this.oVanBan_TextChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnThemTrang,
            this.btnLuu,
            this.cboFont,
            this.cboSize,
            this.btnDam,
            this.btnGachChan,
            this.btnNghieng});
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 28);
            this.toolStrip1.TabIndex = 6;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnThemTrang
            // 
            this.btnThemTrang.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnThemTrang.Image = ((System.Drawing.Image)(resources.GetObject("btnThemTrang.Image")));
            this.btnThemTrang.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnThemTrang.Name = "btnThemTrang";
            this.btnThemTrang.Size = new System.Drawing.Size(29, 25);
            this.btnThemTrang.Text = "toolStripButton1";
            this.btnThemTrang.Click += new System.EventHandler(this.btnThemTrang_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnLuu.Image = ((System.Drawing.Image)(resources.GetObject("btnLuu.Image")));
            this.btnLuu.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(29, 25);
            this.btnLuu.Text = "toolStripButton2";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // cboFont
            // 
            this.cboFont.Name = "cboFont";
            this.cboFont.Size = new System.Drawing.Size(121, 28);
            // 
            // cboSize
            // 
            this.cboSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cboSize.Name = "cboSize";
            this.cboSize.Size = new System.Drawing.Size(121, 28);
            // 
            // btnDam
            // 
            this.btnDam.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnDam.Image = ((System.Drawing.Image)(resources.GetObject("btnDam.Image")));
            this.btnDam.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnDam.Name = "btnDam";
            this.btnDam.Size = new System.Drawing.Size(29, 25);
            this.btnDam.Text = "B";
            this.btnDam.Click += new System.EventHandler(this.btnDam_Click);
            // 
            // btnGachChan
            // 
            this.btnGachChan.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnGachChan.Image = ((System.Drawing.Image)(resources.GetObject("btnGachChan.Image")));
            this.btnGachChan.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnGachChan.Name = "btnGachChan";
            this.btnGachChan.Size = new System.Drawing.Size(29, 25);
            this.btnGachChan.Text = "toolStripButton4";
            this.btnGachChan.Click += new System.EventHandler(this.btnGachChan_Click);
            // 
            // btnNghieng
            // 
            this.btnNghieng.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnNghieng.Image = ((System.Drawing.Image)(resources.GetObject("btnNghieng.Image")));
            this.btnNghieng.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnNghieng.Name = "btnNghieng";
            this.btnNghieng.Size = new System.Drawing.Size(29, 25);
            this.btnNghieng.Text = "toolStripButton5";
            this.btnNghieng.Click += new System.EventHandler(this.btnNghieng_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hệThốngToolStripMenuItem,
            this.mnuDinhDangFont});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTaoMoi,
            this.mnuMoTep,
            this.mnuLuu,
            this.thoátToolStripMenuItem});
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(88, 24);
            this.hệThốngToolStripMenuItem.Text = "Hệ Thống";
            // 
            // mnuTaoMoi
            // 
            this.mnuTaoMoi.Name = "mnuTaoMoi";
            this.mnuTaoMoi.Size = new System.Drawing.Size(173, 26);
            this.mnuTaoMoi.Text = "Tạo tệp mới";
            this.mnuTaoMoi.Click += new System.EventHandler(this.mnuTaoMoi_Click);
            // 
            // mnuMoTep
            // 
            this.mnuMoTep.Name = "mnuMoTep";
            this.mnuMoTep.Size = new System.Drawing.Size(173, 26);
            this.mnuMoTep.Text = "Mở tệp tin";
            this.mnuMoTep.Click += new System.EventHandler(this.mnuMoTep_Click);
            // 
            // mnuLuu
            // 
            this.mnuLuu.Name = "mnuLuu";
            this.mnuLuu.Size = new System.Drawing.Size(173, 26);
            this.mnuLuu.Text = "Lưu";
            this.mnuLuu.Click += new System.EventHandler(this.mnuLuu_Click);
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(173, 26);
            this.thoátToolStripMenuItem.Text = "Thoát";
            // 
            // mnuDinhDangFont
            // 
            this.mnuDinhDangFont.Name = "mnuDinhDangFont";
            this.mnuDinhDangFont.Size = new System.Drawing.Size(94, 24);
            this.mnuDinhDangFont.Text = "Định Dạng";
            this.mnuDinhDangFont.Click += new System.EventHandler(this.mnuDinhDangFont_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.oVanBan);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.RichTextBox oVanBan;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnThemTrang;
        private System.Windows.Forms.ToolStripButton btnLuu;
        private System.Windows.Forms.ToolStripComboBox cboFont;
        private System.Windows.Forms.ToolStripComboBox cboSize;
        private System.Windows.Forms.ToolStripButton btnDam;
        private System.Windows.Forms.ToolStripButton btnGachChan;
        private System.Windows.Forms.ToolStripButton btnNghieng;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuTaoMoi;
        private System.Windows.Forms.ToolStripMenuItem mnuMoTep;
        private System.Windows.Forms.ToolStripMenuItem mnuLuu;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuDinhDangFont;
    }
}

