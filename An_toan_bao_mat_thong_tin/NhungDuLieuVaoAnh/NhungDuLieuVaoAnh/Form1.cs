using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NhungDuLieuVaoAnh
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radGiaiMa_CheckedChanged(object sender, EventArgs e)
        {
            if (radGiaiMa.Checked)
            {
                radMaHoa.Checked = false;
                txtDuLieu.ReadOnly = true;
                txtDuLieuMaHoa.Text = ""; // Clear dữ liệu nhúng mã hóa khi chọn giải mã
            }
        }

        private void radMaHoa_CheckedChanged(object sender, EventArgs e)
        {
            if (radMaHoa.Checked)
            {
                radGiaiMa.Checked = false;
                txtDuLieu.ReadOnly = false;
                txtDuLieu.Text = ""; // Clear dữ liệu nhập
                txtDuLieuMaHoa.Text = ""; // Clear dữ liệu mã hóa
                txtDuongDan.Text = ""; // Clear đường dẫn
                txtMatKhau.Text = ""; // Clear mật khẩu
                pictureBox1.Image = null; // Clear ảnh trong PictureBox
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            OpenFileDialog od = new OpenFileDialog();
            od.Filter = "Ảnh định dạng bmp (*.bmp) | *.bmp";
            od.Multiselect = false;
            if (od.ShowDialog() == DialogResult.OK)
            {
                txtDuongDan.Text = od.FileName;
                // Hiển thị ảnh trong PictureBox
                pictureBox1.Image = new Bitmap(od.FileName);
                // Tính toán số ký tự tối đa (xấp xỉ, giả sử 1 byte/ký tự)
                using (Bitmap bmp = new Bitmap(od.FileName))
                {
                    int maxBits = bmp.Width * bmp.Height - 1;
                    int maxBytes = maxBits / 8;
                    label3.Text = maxBytes.ToString();
                }
            }
        }

        private void btnThucHien_Click(object sender, EventArgs e)
        {
            if (radMaHoa.Checked)
            {
                // Mã hóa
                if (!File.Exists(txtDuongDan.Text))
                {
                    MessageBox.Show("Bạn phải chọn tệp tin ảnh");
                    btnTim.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtDuLieu.Text))
                {
                    MessageBox.Show("Bạn phải nhập dữ liệu cần nhúng vào ảnh");
                    txtDuLieu.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtMatKhau.Text))
                {
                    MessageBox.Show("Bạn phải nhập mật khẩu");
                    txtMatKhau.Focus();
                    return;
                }

                Bitmap bmp = new Bitmap(txtDuongDan.Text);
                string original = txtDuLieu.Text;
                string encrypted = EncryptCaesar(original);
                byte[] bytes = Encoding.UTF8.GetBytes(encrypted);
                int maxBits = bmp.Width * bmp.Height - 1; // Total bits available (excluding the last pixel)
                int maxBytes = maxBits / 8; // Convert to bytes
                if (bytes.Length > maxBytes)
                {
                    MessageBox.Show($"Dữ liệu quá dài so với kích thước ảnh (tối đa {maxBytes} bytes)");
                    bmp.Dispose();
                    return;
                }
                string bits = StringToBinary(encrypted);
                if (bits.Length > maxBits)
                {
                    MessageBox.Show("Dữ liệu quá lớn so với ảnh đã chọn.");
                    bmp.Dispose();
                    return;
                }
                for (int i = 0; i < bits.Length; i++)
                {
                    int x = i % bmp.Width;
                    int y = i / bmp.Width;
                    Color px = bmp.GetPixel(x, y);
                    int rEncrypted = EncryptPixel(px.R, bits[i].ToString());
                    Color encryptedPixel = Color.FromArgb(px.A, rEncrypted, px.G, px.B);
                    bmp.SetPixel(x, y, encryptedPixel);
                }
                // Ghi độ dài dữ liệu (tính theo bytes) vào kênh R và hash mật khẩu vào G của pixel cuối cùng
                int x1 = bmp.Width - 1;
                int y1 = bmp.Height - 1;
                int length = bytes.Length;
                int hash = ComputeHash(txtMatKhau.Text);
                Color lastPx = bmp.GetPixel(x1, y1);
                Color modifiedLastPx = Color.FromArgb(lastPx.A, length, hash, lastPx.B);
                bmp.SetPixel(x1, y1, modifiedLastPx);
                // Lưu ảnh mới
                SaveFileDialog sd = new SaveFileDialog();
                sd.Filter = "Ảnh định dạng bmp (*.bmp) | *.bmp";
                if (sd.ShowDialog() == DialogResult.OK)
                {
                    bmp.Save(sd.FileName);
                    MessageBox.Show("Nhúng dữ liệu thành công!");
                    txtDuLieuMaHoa.Text = encrypted; // Hiển thị dữ liệu sau khi mã hóa
                    txtDuLieu.Text = "";
                    txtDuongDan.Text = "";
                    txtMatKhau.Text = "";
                }
                bmp.Dispose();
            }
            else if (radGiaiMa.Checked)
            {
                // Giải mã
                if (!File.Exists(txtDuongDan.Text))
                {
                    MessageBox.Show("Bạn phải chọn tệp tin ảnh");
                    btnTim.Focus();
                    return;
                }
                Bitmap bmp = new Bitmap(txtDuongDan.Text);
                int x1 = bmp.Width - 1;
                int y1 = bmp.Height - 1;
                Color lastPx = bmp.GetPixel(x1, y1);
                int dataByteLength = lastPx.R; // Số bytes
                int hash = lastPx.G;
                int totalBits = dataByteLength * 8;
                StringBuilder bitsSB = new StringBuilder();
                for (int i = 0; i < totalBits; i++)
                {
                    int x = i % bmp.Width;
                    int y = i / bmp.Width;
                    Color px = bmp.GetPixel(x, y);
                    bitsSB.Append(DecryptPixel(px.R));
                }
                string encrypted = BinaryToString(bitsSB.ToString());
                if (string.IsNullOrEmpty(txtMatKhau.Text))
                {
                    // Hiển thị dữ liệu mã hóa
                    txtDuLieu.Text = encrypted;
                    MessageBox.Show("Giải mã dữ liệu mã hóa thành công! Nhập mật khẩu để giải mã đầy đủ.");
                }
                else
                {
                    // Kiểm tra mật khẩu và giải mã
                    int inputHash = ComputeHash(txtMatKhau.Text);
                    if (inputHash == hash)
                    {
                        string decrypted = DecryptCaesar(encrypted);
                        txtDuLieu.Text = decrypted;
                        MessageBox.Show("Giải mã thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Mật khẩu không đúng!");
                    }
                }
                bmp.Dispose();
            }
        }

        private int EncryptPixel(byte r, string bit)
        {
            if (bit == "0")
            {
                return (r % 2 == 0) ? r : (r - 1 + 256) % 256;
            }
            else
            {
                return (r % 2 == 1) ? r : (r + 1) % 256;
            }
        }

        private string DecryptPixel(byte r)
        {
            return (r % 2 == 0) ? "0" : "1";
        }

        private string StringToBinary(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                sb.Append(Convert.ToString(b, 2).PadLeft(8, '0'));
            }
            return sb.ToString();
        }

        private string BinaryToString(string bits)
        {
            List<byte> byteList = new List<byte>();
            for (int i = 0; i < bits.Length; i += 8)
            {
                byteList.Add(Convert.ToByte(bits.Substring(i, 8), 2));
            }
            return Encoding.UTF8.GetString(byteList.ToArray());
        }

        private int ComputeHash(string password)
        {
            int hash = 0;
            foreach (char c in password)
            {
                hash = (hash + (int)c) % 256;
            }
            return hash;
        }

        private string EncryptCaesar(string text)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                if (char.IsLower(c) && c >= 'a' && c <= 'z')
                {
                    sb.Append((char)((c - 'a' - 1 + 26) % 26 + 'a'));
                }
                else if (char.IsUpper(c) && c >= 'A' && c <= 'Z')
                {
                    sb.Append((char)((c - 'A' - 1 + 26) % 26 + 'A'));
                }
                else if (char.IsDigit(c))
                {
                    sb.Append((char)((c - '0' - 1 + 10) % 10 + '0'));
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private string DecryptCaesar(string text)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                if (char.IsLower(c) && c >= 'a' && c <= 'z')
                {
                    sb.Append((char)((c - 'a' + 1) % 26 + 'a'));
                }
                else if (char.IsUpper(c) && c >= 'A' && c <= 'Z')
                {
                    sb.Append((char)((c - 'A' + 1) % 26 + 'A'));
                }
                else if (char.IsDigit(c))
                {
                    sb.Append((char)((c - '0' + 1) % 10 + '0'));
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
    }
}