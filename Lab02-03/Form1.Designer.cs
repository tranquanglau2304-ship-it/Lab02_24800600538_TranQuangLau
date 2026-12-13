namespace Lab02_03
{
    partial class Form1
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblPhim = new System.Windows.Forms.Label();
            this.cboPhim = new System.Windows.Forms.ComboBox();
            this.lblManHinh = new System.Windows.Forms.Label();
            this.panelSoDoGhe = new System.Windows.Forms.Panel();
            this.lblChuTrong = new System.Windows.Forms.Label();
            this.lblChuChon = new System.Windows.Forms.Label();
            this.lblChuBan = new System.Windows.Forms.Label();
            this.lblGheDaChon = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuyChon = new System.Windows.Forms.Button();
            this.panelSoDoGhe.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPhim
            // 
            this.lblPhim.AutoSize = true;
            this.lblPhim.Location = new System.Drawing.Point(20, 22);
            this.lblPhim.Text = "Phim:";
            this.lblPhim.Name = "lblPhim";
            // 
            // cboPhim
            // 
            this.cboPhim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhim.FormattingEnabled = true;
            this.cboPhim.Items.AddRange(new object[] { "Avengers: Hồi kết", "Mai", "Inside Out 2", "Đào, phở và piano" });
            this.cboPhim.Location = new System.Drawing.Point(80, 18);
            this.cboPhim.Size = new System.Drawing.Size(320, 23);
            this.cboPhim.Name = "cboPhim";
            this.cboPhim.SelectedIndexChanged += new System.EventHandler(this.cboPhim_SelectedIndexChanged);
            // 
            // lblManHinh
            // 
            this.lblManHinh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblManHinh.BackColor = System.Drawing.Color.Silver;
            this.lblManHinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblManHinh.Location = new System.Drawing.Point(20, 58);
            this.lblManHinh.Size = new System.Drawing.Size(680, 28);
            this.lblManHinh.Text = "MÀN HÌNH";
            this.lblManHinh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblManHinh.Name = "lblManHinh";
            // 
            // panelSoDoGhe
            // 
            this.panelSoDoGhe.Location = new System.Drawing.Point(40, 100);
            this.panelSoDoGhe.Size = new System.Drawing.Size(640, 350);
            this.panelSoDoGhe.Name = "panelSoDoGhe";
            // 
            // lblChuTrong
            // 
            this.lblChuTrong.BackColor = System.Drawing.Color.White;
            this.lblChuTrong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblChuTrong.Location = new System.Drawing.Point(20, 468);
            this.lblChuTrong.Size = new System.Drawing.Size(90, 24);
            this.lblChuTrong.Text = "Trống";
            this.lblChuTrong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblChuTrong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblChuTrong.Name = "lblChuTrong";
            // 
            // lblChuChon
            // 
            this.lblChuChon.BackColor = System.Drawing.Color.Gold;
            this.lblChuChon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblChuChon.Location = new System.Drawing.Point(120, 468);
            this.lblChuChon.Size = new System.Drawing.Size(90, 24);
            this.lblChuChon.Text = "Đang chọn";
            this.lblChuChon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblChuChon.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblChuChon.Name = "lblChuChon";
            // 
            // lblChuBan
            // 
            this.lblChuBan.BackColor = System.Drawing.Color.Red;
            this.lblChuBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblChuBan.ForeColor = System.Drawing.Color.White;
            this.lblChuBan.Location = new System.Drawing.Point(220, 468);
            this.lblChuBan.Size = new System.Drawing.Size(90, 24);
            this.lblChuBan.Text = "Đã bán";
            this.lblChuBan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblChuBan.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblChuBan.Name = "lblChuBan";
            // 
            // lblGheDaChon
            // 
            this.lblGheDaChon.AutoSize = true;
            this.lblGheDaChon.Location = new System.Drawing.Point(20, 508);
            this.lblGheDaChon.Text = "Ghế đã chọn: (chưa chọn)";
            this.lblGheDaChon.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblGheDaChon.Name = "lblGheDaChon";
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Location = new System.Drawing.Point(20, 538);
            this.lblTongTien.Text = "Tổng tiền: 0đ";
            this.lblTongTien.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTongTien.Name = "lblTongTien";
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnXacNhan.BackColor = System.Drawing.Color.SeaGreen;
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(470, 510);
            this.btnXacNhan.Size = new System.Drawing.Size(110, 40);
            this.btnXacNhan.Text = "Xác nhận";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // btnHuyChon
            // 
            this.btnHuyChon.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnHuyChon.Location = new System.Drawing.Point(590, 510);
            this.btnHuyChon.Size = new System.Drawing.Size(110, 40);
            this.btnHuyChon.Text = "Hủy chọn ghế";
            this.btnHuyChon.UseVisualStyleBackColor = true;
            this.btnHuyChon.Name = "btnHuyChon";
            this.btnHuyChon.Click += new System.EventHandler(this.btnHuyChon_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 580);
            this.Text = "Đặt vé xem phim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.lblPhim);
            this.Controls.Add(this.cboPhim);
            this.Controls.Add(this.lblManHinh);
            this.Controls.Add(this.panelSoDoGhe);
            this.Controls.Add(this.lblChuTrong);
            this.Controls.Add(this.lblChuChon);
            this.Controls.Add(this.lblChuBan);
            this.Controls.Add(this.lblGheDaChon);
            this.Controls.Add(this.lblTongTien);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.btnHuyChon);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelSoDoGhe.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPhim;
        private System.Windows.Forms.ComboBox cboPhim;
        private System.Windows.Forms.Label lblManHinh;
        private System.Windows.Forms.Panel panelSoDoGhe;
        private System.Windows.Forms.Label lblChuTrong;
        private System.Windows.Forms.Label lblChuChon;
        private System.Windows.Forms.Label lblChuBan;
        private System.Windows.Forms.Label lblGheDaChon;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuyChon;
    }
}
