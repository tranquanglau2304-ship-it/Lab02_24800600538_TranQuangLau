namespace Lab02_01
{
    public partial class Form1 : Form
    {
        // Lưu lịch sử các phép tính trong phiên làm việc
        private List<string> lichSu = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        // 1 hàm dùng chung cho cả 4 nút: btnCong, btnTru, btnNhan, btnChia
        private void btnPhepTinh_Click(object sender, EventArgs e)
        {
            // Kiểm tra 1: có nhập đủ 2 ô không (focus vào ô còn thiếu)
            if (string.IsNullOrWhiteSpace(txtSo1.Text) || string.IsNullOrWhiteSpace(txtSo2.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 2 số!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (string.IsNullOrWhiteSpace(txtSo1.Text)) txtSo1.Focus();
                else txtSo2.Focus();
                return;
            }

            // Kiểm tra 2: đúng định dạng số (focus vào ô sai)
            if (!double.TryParse(txtSo1.Text, out double so1))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo1.Focus();
                txtSo1.SelectAll();
                return;
            }
            if (!double.TryParse(txtSo2.Text, out double so2))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo2.Focus();
                txtSo2.SelectAll();
                return;
            }

            // Xác định nút vừa bấm thông qua sender
            Button btnDuocBam = (Button)sender;
            string kyHieu = btnDuocBam.Text;
            double ketQua = 0;

            switch (kyHieu)
            {
                case "+":
                    ketQua = so1 + so2;
                    break;
                case "−":
                    ketQua = so1 - so2;
                    break;
                case "×":
                    ketQua = so1 * so2;
                    break;
                case "÷":
                    if (so2 == 0)
                    {
                        MessageBox.Show("Không thể chia cho 0!", "Lỗi tính toán",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtSo2.Focus();
                        txtSo2.SelectAll();
                        return;
                    }
                    ketQua = so1 / so2;
                    break;
            }

            // Làm tròn để tránh lỗi số thực kiểu 0.1 + 0.2 = 0.30000000000000004
            ketQua = Math.Round(ketQua, 10);

            // Hiển thị kết quả
            lblKetQua.Text = $"Kết quả: {so1} {kyHieu} {so2} = {ketQua}";

            // Lưu lịch sử (phép tính mới nhất nằm đầu danh sách)
            string dong = $"{so1} {kyHieu} {so2} = {ketQua}";
            lichSu.Add(dong);
            lstLichSu.Items.Insert(0, dong);
        }

        private void btnXoaLichSu_Click(object sender, EventArgs e)
        {
            if (lichSu.Count == 0)
            {
                MessageBox.Show("Chưa có lịch sử để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ketQuaXacNhan = MessageBox.Show(
                "Bạn có chắc muốn xóa toàn bộ lịch sử tính toán?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQuaXacNhan == DialogResult.Yes)
            {
                lichSu.Clear();
                lstLichSu.Items.Clear();
            }
        }
    }
}
