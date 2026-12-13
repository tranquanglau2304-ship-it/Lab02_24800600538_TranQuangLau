namespace Lab02_01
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtSo1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSo2 = new System.Windows.Forms.TextBox();
            this.btnCong = new System.Windows.Forms.Button();
            this.btnTru = new System.Windows.Forms.Button();
            this.btnNhan = new System.Windows.Forms.Button();
            this.btnChia = new System.Windows.Forms.Button();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.lblLichSu = new System.Windows.Forms.Label();
            this.lstLichSu = new System.Windows.Forms.ListBox();
            this.btnXoaLichSu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 24);
            this.label1.Text = "Số thứ 1:";
            this.label1.Name = "label1";
            // 
            // txtSo1
            // 
            this.txtSo1.Location = new System.Drawing.Point(110, 20);
            this.txtSo1.Size = new System.Drawing.Size(370, 23);
            this.txtSo1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtSo1.Name = "txtSo1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 64);
            this.label2.Text = "Số thứ 2:";
            this.label2.Name = "label2";
            // 
            // txtSo2
            // 
            this.txtSo2.Location = new System.Drawing.Point(110, 60);
            this.txtSo2.Size = new System.Drawing.Size(370, 23);
            this.txtSo2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtSo2.Name = "txtSo2";
            // 
            // btnCong
            // 
            this.btnCong.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCong.Location = new System.Drawing.Point(20, 105);
            this.btnCong.Size = new System.Drawing.Size(80, 42);
            this.btnCong.Text = "+";
            this.btnCong.UseVisualStyleBackColor = true;
            this.btnCong.Name = "btnCong";
            this.btnCong.Click += new System.EventHandler(this.btnPhepTinh_Click);
            // 
            // btnTru
            // 
            this.btnTru.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnTru.Location = new System.Drawing.Point(110, 105);
            this.btnTru.Size = new System.Drawing.Size(80, 42);
            this.btnTru.Text = "−";
            this.btnTru.UseVisualStyleBackColor = true;
            this.btnTru.Name = "btnTru";
            this.btnTru.Click += new System.EventHandler(this.btnPhepTinh_Click);
            // 
            // btnNhan
            // 
            this.btnNhan.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnNhan.Location = new System.Drawing.Point(200, 105);
            this.btnNhan.Size = new System.Drawing.Size(80, 42);
            this.btnNhan.Text = "×";
            this.btnNhan.UseVisualStyleBackColor = true;
            this.btnNhan.Name = "btnNhan";
            this.btnNhan.Click += new System.EventHandler(this.btnPhepTinh_Click);
            // 
            // btnChia
            // 
            this.btnChia.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnChia.Location = new System.Drawing.Point(290, 105);
            this.btnChia.Size = new System.Drawing.Size(80, 42);
            this.btnChia.Text = "÷";
            this.btnChia.UseVisualStyleBackColor = true;
            this.btnChia.Name = "btnChia";
            this.btnChia.Click += new System.EventHandler(this.btnPhepTinh_Click);
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Location = new System.Drawing.Point(20, 165);
            this.lblKetQua.Text = "Kết quả:";
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKetQua.ForeColor = System.Drawing.Color.Blue;
            this.lblKetQua.Name = "lblKetQua";
            // 
            // lblLichSu
            // 
            this.lblLichSu.AutoSize = true;
            this.lblLichSu.Location = new System.Drawing.Point(20, 205);
            this.lblLichSu.Text = "Lịch sử tính toán:";
            this.lblLichSu.Name = "lblLichSu";
            // 
            // lstLichSu
            // 
            this.lstLichSu.FormattingEnabled = true;
            this.lstLichSu.ItemHeight = 15;
            this.lstLichSu.Location = new System.Drawing.Point(20, 228);
            this.lstLichSu.Size = new System.Drawing.Size(460, 184);
            this.lstLichSu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lstLichSu.Name = "lstLichSu";
            // 
            // btnXoaLichSu
            // 
            this.btnXoaLichSu.Location = new System.Drawing.Point(20, 425);
            this.btnXoaLichSu.Size = new System.Drawing.Size(120, 35);
            this.btnXoaLichSu.Text = "Xóa lịch sử";
            this.btnXoaLichSu.UseVisualStyleBackColor = true;
            this.btnXoaLichSu.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnXoaLichSu.Name = "btnXoaLichSu";
            this.btnXoaLichSu.Click += new System.EventHandler(this.btnXoaLichSu_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 480);
            this.Text = "Máy tính 4 phép tính có lịch sử";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSo1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtSo2);
            this.Controls.Add(this.btnCong);
            this.Controls.Add(this.btnTru);
            this.Controls.Add(this.btnNhan);
            this.Controls.Add(this.btnChia);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.lblLichSu);
            this.Controls.Add(this.lstLichSu);
            this.Controls.Add(this.btnXoaLichSu);
            this.Name = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSo1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSo2;
        private System.Windows.Forms.Button btnCong;
        private System.Windows.Forms.Button btnTru;
        private System.Windows.Forms.Button btnNhan;
        private System.Windows.Forms.Button btnChia;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Label lblLichSu;
        private System.Windows.Forms.ListBox lstLichSu;
        private System.Windows.Forms.Button btnXoaLichSu;
    }
}
