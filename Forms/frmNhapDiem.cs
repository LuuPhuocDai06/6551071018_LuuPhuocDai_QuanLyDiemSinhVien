using QuanLyDiemSinhVien.BLL;
using QuanLyDiemSinhVien.Models;

namespace QuanLyDiemSinhVien.Forms
{
    public partial class frmNhapDiem : Form
    {
        private readonly SinhVienBLL _svBll = new();
        private readonly MonHocBLL _mhBll = new();
        private readonly DiemBLL _diemBll = new();

        private List<DiemMonHoc> _bangDiem = new();
        private bool _dangNap = false;   // true khi đang nạp ComboBox, tránh chạy sự kiện sớm

        public frmNhapDiem()
        {
            InitializeComponent();
        }

        private void frmNhapDiem_Load(object? sender, EventArgs e)
        {
            CauHinhLuoi();

            _dangNap = true;
            cboSinhVien.DisplayMember = "HoTen";
            cboSinhVien.ValueMember = "MaSV";
            cboSinhVien.DataSource = _svBll.LayTatCa();

            cboMonHoc.DisplayMember = "TenMH";
            cboMonHoc.ValueMember = "MaMH";
            cboMonHoc.DataSource = _mhBll.LayTatCa();
            _dangNap = false;

            if (cboSinhVien.Items.Count == 0)
            {
                MessageBox.Show("Chưa có sinh viên nào. Hãy thêm sinh viên ở form Quản lý sinh viên trước.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnLuu.Enabled = false;
                btnXoa.Enabled = false;
                return;
            }

            LoadBangDiem();
        }

        private void CauHinhLuoi()
        {
            dgvDiem.AutoGenerateColumns = false;
            dgvDiem.Columns.Add(TaoCot("MaMH", "Mã MH"));
            dgvDiem.Columns.Add(TaoCot("TenMH", "Tên môn học"));
            dgvDiem.Columns.Add(TaoCot("SoTinChi", "TC"));

            var cotTrongSo = TaoCot("TrongSoQT", "Trọng số QT");
            cotTrongSo.DefaultCellStyle.Format = "P0";   // 0.3 hiển thị thành 30%
            dgvDiem.Columns.Add(cotTrongSo);

            dgvDiem.Columns.Add(TaoCot("DiemQT", "Điểm QT"));
            dgvDiem.Columns.Add(TaoCot("DiemThi", "Điểm thi"));
            dgvDiem.Columns.Add(TaoCot("DiemTongKet", "Tổng kết"));
            dgvDiem.Columns.Add(TaoCot("DiemThang4", "Thang 4"));
            dgvDiem.Columns.Add(TaoCot("DiemChu", "Điểm chữ"));
            dgvDiem.Columns.Add(TaoCot("XepLoai", "Xếp loại"));
        }

        private static DataGridViewTextBoxColumn TaoCot(string tenThuocTinh, string tieuDe)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = tenThuocTinh,
                HeaderText = tieuDe,
                Name = tenThuocTinh
            };
        }

        // Nạp bảng điểm của sinh viên đang chọn và cập nhật dòng điểm trung bình
        private void LoadBangDiem()
        {
            string maSV = cboSinhVien.SelectedValue?.ToString() ?? "";
            _bangDiem = _diemBll.LayBangDiem(maSV);
            dgvDiem.DataSource = _bangDiem;

            double? tb = _diemBll.TinhDiemTrungBinh(_bangDiem);
            double? gpa = _diemBll.TinhGPA(_bangDiem);
            lblTongKet.Text = (tb == null || gpa == null)
                ? "Sinh viên này chưa có điểm."
                : $"Điểm TB (thang 10): {tb.Value:0.00}   |   Thang 4: {gpa.Value:0.00}   |   Xếp loại: {DiemBLL.XepLoaiTheoDiem(tb.Value)}";

            HienDiemMonDangChon();
        }

        // Đổ điểm đã có của môn đang chọn vào 2 ô nhập (chưa có thì về 0)
        private void HienDiemMonDangChon()
        {
            string maMH = cboMonHoc.SelectedValue?.ToString() ?? "";
            var d = _bangDiem.FirstOrDefault(x => x.MaMH == maMH);
            nudDiemQT.Value = d == null ? 0 : (decimal)d.DiemQT;
            nudDiemThi.Value = d == null ? 0 : (decimal)d.DiemThi;

            // Hiện trọng số của môn đang chọn ngay trên tiêu đề khung nhập
            if (cboMonHoc.SelectedItem is MonHoc mon)
                grpNhap.Text = $"Nhập điểm - trọng số: quá trình {mon.TrongSoQT:P0}, thi {1 - mon.TrongSoQT:P0}";
        }

        private void cboSinhVien_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is SinhVien sv)
                e.Value = $"{sv.MaSV} - {sv.HoTen}";
        }

        private void cboSinhVien_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNap) return;
            LoadBangDiem();
        }

        private void cboMonHoc_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNap) return;
            HienDiemMonDangChon();
        }

        private void dgvDiem_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvDiem.Rows[e.RowIndex].DataBoundItem is not DiemMonHoc d) return;
            cboMonHoc.SelectedValue = d.MaMH;   // sẽ tự đổ điểm lên 2 ô nhập
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            var kq = _diemBll.LuuDiem(
                cboSinhVien.SelectedValue?.ToString() ?? "",
                cboMonHoc.SelectedValue?.ToString() ?? "",
                (double)nudDiemQT.Value,
                (double)nudDiemThi.Value);

            MessageBox.Show(kq.ThongBao, "Thông báo", MessageBoxButtons.OK,
                kq.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (kq.ThanhCong) LoadBangDiem();
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            string maSV = cboSinhVien.SelectedValue?.ToString() ?? "";
            string maMH = cboMonHoc.SelectedValue?.ToString() ?? "";

            var hoi = MessageBox.Show($"Xóa điểm môn {cboMonHoc.Text} của sinh viên {maSV}?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            var kq = _diemBll.XoaDiem(maSV, maMH);
            MessageBox.Show(kq.ThongBao, "Thông báo", MessageBoxButtons.OK,
                kq.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (kq.ThanhCong) LoadBangDiem();
        }
    }
}
