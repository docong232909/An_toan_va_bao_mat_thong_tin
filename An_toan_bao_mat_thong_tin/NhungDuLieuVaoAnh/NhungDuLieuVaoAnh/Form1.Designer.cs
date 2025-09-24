namespace NhungDuLieuVaoAnh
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
            this.radMaHoa = new System.Windows.Forms.RadioButton();
            this.radGiaiMa = new System.Windows.Forms.RadioButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnThucHien = new System.Windows.Forms.Button();
            this.txtDuongDan = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDuLieu = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDuLieuMaHoa = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // radMaHoa
            // 
            this.radMaHoa.AutoSize = true;
            this.radMaHoa.Location = new System.Drawing.Point(64, 324);
            this.radMaHoa.Name = "radMaHoa";
            this.radMaHoa.Size = new System.Drawing.Size(73, 20);
            this.radMaHoa.TabIndex = 0;
            this.radMaHoa.TabStop = true;
            this.radMaHoa.Text = "Mã hóa";
            this.radMaHoa.UseVisualStyleBackColor = true;
            this.radMaHoa.Click += new System.EventHandler(this.radMaHoa_CheckedChanged);
            // 
            // radGiaiMa
            // 
            this.radGiaiMa.AutoSize = true;
            this.radGiaiMa.Location = new System.Drawing.Point(190, 324);
            this.radGiaiMa.Name = "radGiaiMa";
            this.radGiaiMa.Size = new System.Drawing.Size(74, 20);
            this.radGiaiMa.TabIndex = 1;
            this.radGiaiMa.TabStop = true;
            this.radGiaiMa.Text = "Giải mã";
            this.radGiaiMa.UseVisualStyleBackColor = true;
            this.radGiaiMa.Click += new System.EventHandler(this.radGiaiMa_CheckedChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(64, 21);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(355, 198);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(179, 254);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(112, 23);
            this.btnTim.TabIndex = 3;
            this.btnTim.Text = "Tìm kiếm ảnh";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // btnThucHien
            // 
            this.btnThucHien.Location = new System.Drawing.Point(190, 551);
            this.btnThucHien.Name = "btnThucHien";
            this.btnThucHien.Size = new System.Drawing.Size(101, 23);
            this.btnThucHien.TabIndex = 4;
            this.btnThucHien.Text = "Thực hiện";
            this.btnThucHien.UseVisualStyleBackColor = true;
            this.btnThucHien.Click += new System.EventHandler(this.btnThucHien_Click);
            // 
            // txtDuongDan
            // 
            this.txtDuongDan.Location = new System.Drawing.Point(64, 226);
            this.txtDuongDan.Name = "txtDuongDan";
            this.txtDuongDan.Size = new System.Drawing.Size(355, 22);
            this.txtDuongDan.TabIndex = 5;
            this.txtDuongDan.Text = "Đường dẫn tới ảnh";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 291);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Lựa chọn";
            // 
            // txtDuLieu
            // 
            this.txtDuLieu.Location = new System.Drawing.Point(64, 439);
            this.txtDuLieu.Name = "txtDuLieu";
            this.txtDuLieu.Size = new System.Drawing.Size(355, 22);
            this.txtDuLieu.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(64, 373);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(189, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Số ký tự có thể nhúng vào ảnh :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(276, 373);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(14, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(64, 420);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(193, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "Nội dung dữ liệu nhúng vào ảnh";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(64, 484);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 16);
            this.label5.TabIndex = 12;
            this.label5.Text = "Mật khẩu giải mã hóa";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new System.Drawing.Point(64, 503);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(355, 22);
            this.txtMatKhau.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(64, 608);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(213, 16);
            this.label6.TabIndex = 14;
            this.label6.Text = "Dữ liệu nhúng sau khi được mã hóa";
            // 
            // txtDuLieuMaHoa
            // 
            this.txtDuLieuMaHoa.Location = new System.Drawing.Point(64, 627);
            this.txtDuLieuMaHoa.Name = "txtDuLieuMaHoa";
            this.txtDuLieuMaHoa.Size = new System.Drawing.Size(352, 22);
            this.txtDuLieuMaHoa.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(483, 685);
            this.Controls.Add(this.txtDuLieuMaHoa);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtDuLieu);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDuongDan);
            this.Controls.Add(this.btnThucHien);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.radGiaiMa);
            this.Controls.Add(this.radMaHoa);
            this.Name = "Form1";
            this.Text = "Nhúng dữ liệu vào ảnh";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radMaHoa;
        private System.Windows.Forms.RadioButton radGiaiMa;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnThucHien;
        private System.Windows.Forms.TextBox txtDuongDan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDuLieu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDuLieuMaHoa;
    }
}

