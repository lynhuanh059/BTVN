using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVN
{
    public partial class Form1 : Form
    {

        private string tepHienTai = "";
        public Form1()
        {
            InitializeComponent();
            TaiFontHeThong();
            TaiKichThuocChu();
            CaiDatMacDinh();
        }
        private void TaiFontHeThong()
        {
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                cboFont.Items.Add(font.Name);
            }
        }

        // Tải kích thước chữ vào combobox
        private void TaiKichThuocChu()
        {
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                cboSize.Items.Add(size);
            }
        }

        // Đặt font mặc định (Tahoma 14)
        private void CaiDatMacDinh()
        {
            cboFont.Text = "Tahoma";
            cboSize.Text = "14";
            oVanBan.Font = new Font("Tahoma", 14);
        }

        private void mnuTaoMoi_Click(object sender, EventArgs e)
        {
            oVanBan.Clear();
            tepHienTai = "";
            cboFont.Text = "Tahoma";
            cboSize.Text = "14";
            oVanBan.Font = new Font("Tahoma", 14);
        }

        private void mnuMoTep_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tepHienTai))
            {
                SaveFileDialog hopThoaiLuu = new SaveFileDialog();
                hopThoaiLuu.Filter = "Rich Text Format|*.rtf|Tập tin văn bản|*.txt";

                if (hopThoaiLuu.ShowDialog() == DialogResult.OK)
                {
                    tepHienTai = hopThoaiLuu.FileName;
                    if (Path.GetExtension(tepHienTai).ToLower() == ".rtf")
                        oVanBan.SaveFile(tepHienTai, RichTextBoxStreamType.RichText);
                    else
                        oVanBan.SaveFile(tepHienTai, RichTextBoxStreamType.PlainText);
                }
            }
            else
            {
                if (Path.GetExtension(tepHienTai).ToLower() == ".rtf")
                    oVanBan.SaveFile(tepHienTai, RichTextBoxStreamType.RichText);
                else
                    oVanBan.SaveFile(tepHienTai, RichTextBoxStreamType.PlainText);

                MessageBox.Show("Đã lưu thành công!", "Thông báo");
            }
        }

        private void mnuLuu_Click(object sender, EventArgs e)
        {
            OpenFileDialog hopThoaiMo = new OpenFileDialog();
            hopThoaiMo.Filter = "Tập tin văn bản|*.txt|Rich Text Format|*.rtf|Tất cả|*.*";

            if (hopThoaiMo.ShowDialog() == DialogResult.OK)
            {
                if (Path.GetExtension(hopThoaiMo.FileName).ToLower() == ".rtf")
                    oVanBan.LoadFile(hopThoaiMo.FileName, RichTextBoxStreamType.RichText);
                else
                    oVanBan.LoadFile(hopThoaiMo.FileName, RichTextBoxStreamType.PlainText);

                tepHienTai = hopThoaiMo.FileName;
            }
        }

        private void btnDam_Click(object sender, EventArgs e)
        {
            if (oVanBan.SelectionFont != null)
            {
                FontStyle kieu = oVanBan.SelectionFont.Style;
                if (oVanBan.SelectionFont.Bold)
                    kieu &= ~FontStyle.Bold; // bỏ in đậm
                else
                    kieu |= FontStyle.Bold;  // thêm in đậm

                oVanBan.SelectionFont = new Font(oVanBan.SelectionFont, kieu);
            }
        }

        private void btnNghieng_Click(object sender, EventArgs e)
        {
            if (oVanBan.SelectionFont != null)
            {
                FontStyle kieu = oVanBan.SelectionFont.Style;
                if (oVanBan.SelectionFont.Italic)
                    kieu &= ~FontStyle.Italic;
                else
                    kieu |= FontStyle.Italic;

                oVanBan.SelectionFont = new Font(oVanBan.SelectionFont, kieu);
            }
        }

        private void btnGachChan_Click(object sender, EventArgs e)
        {
            if (oVanBan.SelectionFont != null)
            {
                FontStyle kieu = oVanBan.SelectionFont.Style;
                if (oVanBan.SelectionFont.Underline)
                    kieu &= ~FontStyle.Underline;
                else
                    kieu |= FontStyle.Underline;

                oVanBan.SelectionFont = new Font(oVanBan.SelectionFont, kieu);
            }
        }

        private void cboFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFont.SelectedItem != null)
            {
                oVanBan.SelectionFont = new Font(cboFont.SelectedItem.ToString(),
                                                 oVanBan.SelectionFont.Size,
                                                 oVanBan.SelectionFont.Style);
            }
        }

        private void cboSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSize.SelectedItem != null)
            {
                float kichThuoc = float.Parse(cboSize.SelectedItem.ToString());
                oVanBan.SelectionFont = new Font(oVanBan.SelectionFont.FontFamily,
                                                 kichThuoc,
                                                 oVanBan.SelectionFont.Style);
            }
        }

        private void oVanBan_TextChanged(object sender, EventArgs e)
        {
            string chuoi = oVanBan.Text;
            int soTu = string.IsNullOrWhiteSpace(chuoi) ? 0 :
                        chuoi.Split(new[] { ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }


        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tepHienTai))
            {
                SaveFileDialog hopThoaiLuu = new SaveFileDialog();
                hopThoaiLuu.Filter = "Rich Text Format|*.rtf|Tập tin văn bản|*.txt";

                if (hopThoaiLuu.ShowDialog() == DialogResult.OK)
                {
                    tepHienTai = hopThoaiLuu.FileName;
                    if (Path.GetExtension(tepHienTai).ToLower() == ".rtf")
                        oVanBan.SaveFile(tepHienTai, RichTextBoxStreamType.RichText);
                    else
                        oVanBan.SaveFile(tepHienTai, RichTextBoxStreamType.PlainText);
                }
            }
            else
            {
                if (Path.GetExtension(tepHienTai).ToLower() == ".rtf")
                    oVanBan.SaveFile(tepHienTai, RichTextBoxStreamType.RichText);
                else
                    oVanBan.SaveFile(tepHienTai, RichTextBoxStreamType.PlainText);

                MessageBox.Show("Đã lưu thành công!", "Thông báo");
            }
        }

        private void btnThemTrang_Click(object sender, EventArgs e)
        {
            oVanBan.AppendText("\n----------------- Trang mới -----------------\n\n");
        }

        private void mnuDinhDangFont_Click(object sender, EventArgs e)
        {
            FontDialog hopThoaiFont = new FontDialog();
            hopThoaiFont.ShowColor = true;
            hopThoaiFont.ShowApply = true;
            hopThoaiFont.ShowEffects = true;

            if (hopThoaiFont.ShowDialog() == DialogResult.OK)
            {
                oVanBan.SelectionColor = hopThoaiFont.Color;
                oVanBan.SelectionFont = hopThoaiFont.Font;
            }
        }
    }
}
