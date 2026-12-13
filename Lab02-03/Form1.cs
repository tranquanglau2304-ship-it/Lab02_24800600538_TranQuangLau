using System.Globalization;

namespace Lab02_03
{
    public partial class Form1 : Form
    {
        // ===== Hằng số cấu hình =====
        private const int SO_HANG = 5;
        private const int SO_COT = 8;
        private const int GIA_VE = 80000;
        private const int TOI_DA_GHE = 8;

        private const int kichThuocGhe = 70;
        private const int khoangCach = 8;

        private static readonly Color MAU_TRONG = Color.White;
        private static readonly Color MAU_CHON = Color.Gold;
        private static readonly Color MAU_DABAN = Color.Red;

        private static readonly CultureInfo viVN = new CultureInfo("vi-VN");

        // Danh sách ghế đang chọn (chưa xác nhận)
        private List<Button> gheDangChon = new List<Button>();

        // Dùng khi người dùng bấm "No" để quay lại phim cũ mà không kích hoạt lại sự kiện
        private int chiSoPhimCu = 0;
        private bool dangHoanTac = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Sinh 40 button ghế bằng vòng lặp lồng nhau, dùng chung 1 hàm Click
            for (int hang = 0; hang < SO_HANG; hang++)
            {
                for (int cot = 0; cot < SO_COT; cot++)
                {
                    Button btnGhe = new Button();
                    btnGhe.Name = $"btnGhe{(char)('A' + hang)}{cot + 1}";
                    btnGhe.Text = $"{(char)('A' + hang)}{cot + 1}";      // A1 ... E8
                    btnGhe.Size = new Size(kichThuocGhe, kichThuocGhe - 8);
                    btnGhe.Location = new Point(
                        cot * (kichThuocGhe + khoangCach),
                        hang * (kichThuocGhe - 8 + khoangCach));
                    btnGhe.FlatStyle = FlatStyle.Flat;
                    btnGhe.BackColor = MAU_TRONG;
                    btnGhe.ForeColor = Color.Black;
                    btnGhe.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                    btnGhe.Tag = "Trong";                                // Trong / DangChon / DaBan
                    btnGhe.Click += btnGhe_Click;
                    panelSoDoGhe.Controls.Add(btnGhe);
                }
            }

            cboPhim.SelectedIndex = 0;
            chiSoPhimCu = 0;
            CapNhatThongTin();
        }

        // ===== Click chung cho 40 ghế =====
        private void btnGhe_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string trangThai = (string)btn.Tag;

            switch (trangThai)
            {
                case "DaBan":
                    MessageBox.Show("Ghế đã được đặt!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;

                case "DangChon":                      // bỏ chọn
                    btn.BackColor = MAU_TRONG;
                    btn.Tag = "Trong";
                    gheDangChon.Remove(btn);
                    break;

                default:                              // "Trong" -> chọn
                    if (gheDangChon.Count >= TOI_DA_GHE)
                    {
                        MessageBox.Show($"Chỉ được chọn tối đa {TOI_DA_GHE} ghế mỗi lượt đặt!",
                            "Giới hạn số ghế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    btn.BackColor = MAU_CHON;
                    btn.Tag = "DangChon";
                    gheDangChon.Add(btn);
                    break;
            }

            CapNhatThongTin();
        }

        // ===== Cập nhật lblGheDaChon + lblTongTien (gọi mỗi khi danh sách chọn đổi) =====
        private void CapNhatThongTin()
        {
            if (gheDangChon.Count == 0)
            {
                lblGheDaChon.Text = "Ghế đã chọn: (chưa chọn)";
            }
            else
            {
                lblGheDaChon.Text = "Ghế đã chọn: " + LayDanhSachTenGhe();
            }
            lblTongTien.Text = $"Tổng tiền: {DinhDangTien(gheDangChon.Count * GIA_VE)}đ";
        }

        // Tên ghế đang chọn, sắp xếp A1, A2, ..., E8 và cách nhau dấu phẩy
        private string LayDanhSachTenGhe()
        {
            return string.Join(", ", gheDangChon
                .OrderBy(b => b.Text[0])
                .ThenBy(b => int.Parse(b.Text.Substring(1)))
                .Select(b => b.Text));
        }

        private static string DinhDangTien(int tien)
        {
            return tien.ToString("N0", viVN);    // 160.000
        }

        // ===== Xác nhận đặt vé =====
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (gheDangChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!", "Chưa chọn ghế",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int n = gheDangChon.Count;
            string dsGhe = LayDanhSachTenGhe();
            string tien = DinhDangTien(n * GIA_VE);

            var traLoi = MessageBox.Show(
                $"Xác nhận đặt {n} ghế: {dsGhe}, tổng {tien}đ?",
                "Xác nhận đặt vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (traLoi != DialogResult.Yes) return;

            foreach (Button btn in gheDangChon)
            {
                btn.BackColor = MAU_DABAN;
                btn.ForeColor = Color.White;
                btn.Tag = "DaBan";
            }
            gheDangChon.Clear();
            CapNhatThongTin();
        }

        // ===== Hủy chọn toàn bộ (không ảnh hưởng ghế đã bán) =====
        private void btnHuyChon_Click(object sender, EventArgs e)
        {
            HuyChonGhe();
            CapNhatThongTin();
        }

        private void HuyChonGhe()
        {
            foreach (Control c in panelSoDoGhe.Controls)
            {
                if (c is Button btn && (string)btn.Tag == "DangChon")
                {
                    btn.BackColor = MAU_TRONG;
                    btn.Tag = "Trong";
                }
            }
            gheDangChon.Clear();
        }

        // ===== Đổi phim -> reset sơ đồ ghế =====
        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangHoanTac) return;

            if (gheDangChon.Count > 0)
            {
                var traLoi = MessageBox.Show(
                    "Bạn đang chọn ghế dở dang. Đổi phim sẽ mất lựa chọn hiện tại. Tiếp tục?",
                    "Đổi phim", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (traLoi != DialogResult.Yes)
                {
                    dangHoanTac = true;
                    cboPhim.SelectedIndex = chiSoPhimCu;   // quay lại phim cũ
                    dangHoanTac = false;
                    return;
                }
            }

            ResetSoDoGhe();
            chiSoPhimCu = cboPhim.SelectedIndex;
        }

        // Đưa toàn bộ 40 ghế về trạng thái ban đầu (coi như suất chiếu mới)
        private void ResetSoDoGhe()
        {
            foreach (Control c in panelSoDoGhe.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = MAU_TRONG;
                    btn.ForeColor = Color.Black;
                    btn.Tag = "Trong";
                }
            }
            gheDangChon.Clear();
            CapNhatThongTin();
        }
    }
}
