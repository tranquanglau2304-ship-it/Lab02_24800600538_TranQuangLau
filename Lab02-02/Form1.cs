using System.ComponentModel;
using System.Globalization;

namespace Lab02_02
{
    public partial class Form1 : Form
    {
        // Danh sách gốc (toàn bộ sinh viên) và danh sách đang hiển thị (sau khi lọc)
        private List<SinhVien> danhSachSV = new List<SinhVien>();
        private BindingList<SinhVien> dsHienThi = new BindingList<SinhVien>();

        // Sinh viên đang được chọn để sửa (null = chưa chọn)
        private SinhVien dangSua = null;

        private readonly string[] dsKhoa =
        {
            "Công nghệ thông tin", "Kinh tế", "Ngoại ngữ", "Luật", "Cơ khí"
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Khoa: danh sách cố định, mặc định chọn mục đầu tiên
            cboKhoa.Items.AddRange(dsKhoa);
            cboKhoa.SelectedIndex = 0;

            // Dữ liệu mẫu (>= 3 sinh viên, thuộc các Khoa khác nhau)
            danhSachSV.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2004, 3, 15), GioiTinh = "Nam", Khoa = "Công nghệ thông tin", DiemTB = 8.5 });
            danhSachSV.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bích", NgaySinh = new DateTime(2004, 7, 22), GioiTinh = "Nữ", Khoa = "Kinh tế", DiemTB = 7.25 });
            danhSachSV.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Hoàng Cường", NgaySinh = new DateTime(2003, 11, 5), GioiTinh = "Nam", Khoa = "Ngoại ngữ", DiemTB = null });
            danhSachSV.Add(new SinhVien { MaSV = "SV004", HoTen = "Phạm Minh Dung", NgaySinh = new DateTime(2004, 1, 30), GioiTinh = "Nữ", Khoa = "Công nghệ thông tin", DiemTB = 9.0 });

            CauHinhDataGridView();
            dgvSinhVien.DataSource = dsHienThi;
            LamMoiONhap();
            ApplyFilter();
        }

        // ===== Cấu hình DataGridView: cột tiếng Việt, đúng thứ tự =====
        private void CauHinhDataGridView()
        {
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.Columns.Clear();

            ThemCot("MaSV", "Mã SV", 80);
            ThemCot("HoTen", "Họ và Tên", 200);
            ThemCot("NgaySinh", "Ngày sinh", 100, "dd/MM/yyyy");
            ThemCot("GioiTinh", "Giới tính", 80);
            ThemCot("Khoa", "Khoa", 180);
            ThemCot("DiemTB", "Điểm TB", 80, "0.00", "Chưa có");   // null -> "Chưa có"
        }

        private void ThemCot(string property, string tieuDe, float tiLe,
                             string dinhDang = null, string giaTriNull = null)
        {
            var cot = new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = tieuDe,
                Name = "col" + property,
                FillWeight = tiLe
            };
            if (dinhDang != null) cot.DefaultCellStyle.Format = dinhDang;
            if (giaTriNull != null) cot.DefaultCellStyle.NullValue = giaTriNull;
            dgvSinhVien.Columns.Add(cot);
        }

        // ===== Lọc theo ô tìm kiếm rồi nạp lại lưới + cập nhật thống kê =====
        private void ApplyFilter()
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            IEnumerable<SinhVien> ketQua = danhSachSV;
            if (tuKhoa.Length > 0)
            {
                ketQua = danhSachSV.Where(sv =>
                    sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.Khoa.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
            }

            dsHienThi.RaiseListChangedEvents = false;
            dsHienThi.Clear();
            foreach (var sv in ketQua) dsHienThi.Add(sv);
            dsHienThi.RaiseListChangedEvents = true;
            dsHienThi.ResetBindings();

            dgvSinhVien.ClearSelection();

            // Nếu sinh viên đang sửa bị lọc mất khỏi danh sách thì thoát chế độ sửa
            if (dangSua != null && !dsHienThi.Contains(dangSua))
                LamMoiONhap();

            CapNhatThongKe();
        }

        // ===== Tổng số + thống kê theo Khoa (LINQ GroupBy) =====
        private void CapNhatThongKe()
        {
            lblTongSo.Text = $"Tổng số: {danhSachSV.Count}";

            var thongKe = danhSachSV
                .GroupBy(sv => sv.Khoa)
                .Select(g => $"{g.Key}: {g.Count()}");
            lblThongKe.Text = "Thống kê theo Khoa:  " + string.Join("  |  ", thongKe);
        }

        // ===== Đọc điểm: cho phép nhập 8.5 hoặc 8,5 =====
        private static bool TryParseDiem(string s, out double diem)
        {
            return double.TryParse(s.Trim().Replace(',', '.'),
                NumberStyles.Float, CultureInfo.InvariantCulture, out diem);
        }

        // ===== Validate dữ liệu nhập; trả về false nếu có lỗi (đã focus về ô lỗi) =====
        private bool KiemTraDuLieu(out double? diemTB)
        {
            diemTB = null;

            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                CanhBao("Vui lòng nhập Mã SV!");
                txtMaSV.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                CanhBao("Vui lòng nhập Họ và tên!");
                txtHoTen.Focus();
                return false;
            }
            if (cboKhoa.SelectedIndex < 0)
            {
                CanhBao("Vui lòng chọn Khoa!");
                cboKhoa.Focus();
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!TryParseDiem(txtDiemTB.Text, out double d) || d < 0 || d > 10)
                {
                    CanhBao("Điểm TB phải là số hợp lệ trong khoảng 0 - 10!");
                    txtDiemTB.Focus();
                    txtDiemTB.SelectAll();
                    return false;
                }
                diemTB = d;
            }
            return true;
        }

        private void CanhBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thiếu / sai thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ===== Thêm =====
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangSua != null)
            {
                CanhBao("Đang ở chế độ sửa. Bấm \"Làm mới\" để nhập sinh viên mới!");
                return;
            }
            if (!KiemTraDuLieu(out double? diemTB)) return;

            string maSV = txtMaSV.Text.Trim();
            if (danhSachSV.Any(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
            {
                CanhBao($"Mã SV \"{maSV}\" đã tồn tại!");
                txtMaSV.Focus();
                txtMaSV.SelectAll();
                return;
            }

            danhSachSV.Add(new SinhVien
            {
                MaSV = maSV,
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                Khoa = cboKhoa.SelectedItem.ToString(),
                DiemTB = diemTB
            });

            ApplyFilter();
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiONhap();
        }

        // ===== Click dòng -> đổ dữ liệu ngược lên ô nhập =====
        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv) return;

            dangSua = sv;
            txtMaSV.Text = sv.MaSV;
            txtMaSV.ReadOnly = true;            // Mã SV là khóa, không cho sửa
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            cboKhoa.SelectedItem = sv.Khoa;
            txtDiemTB.Text = sv.DiemTB.HasValue
                ? sv.DiemTB.Value.ToString(CultureInfo.InvariantCulture) : "";
        }

        // ===== Sửa (Cập nhật) =====
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dangSua == null)
            {
                CanhBao("Vui lòng chọn sinh viên cần sửa!");
                return;
            }
            if (!KiemTraDuLieu(out double? diemTB)) return;

            dangSua.HoTen = txtHoTen.Text.Trim();
            dangSua.NgaySinh = dtpNgaySinh.Value.Date;
            dangSua.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            dangSua.Khoa = cboKhoa.SelectedItem.ToString();
            dangSua.DiemTB = diemTB;

            ApplyFilter();
            MessageBox.Show("Cập nhật thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiONhap();
        }

        // ===== Xóa =====
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dangSua == null)
            {
                CanhBao("Vui lòng chọn sinh viên cần xóa trên danh sách!");
                return;
            }

            var traLoi = MessageBox.Show(
                $"Bạn có chắc muốn xóa sinh viên \"{dangSua.HoTen}\" ({dangSua.MaSV})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traLoi != DialogResult.Yes) return;

            danhSachSV.Remove(dangSua);
            LamMoiONhap();
            ApplyFilter();       // cập nhật lưới + lblTongSo + thống kê
        }

        // ===== Làm mới =====
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiONhap();
            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        private void LamMoiONhap()
        {
            dangSua = null;
            txtMaSV.ReadOnly = false;
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2004, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
        }

        // ===== Tìm kiếm thời gian thực =====
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }
    }
}
