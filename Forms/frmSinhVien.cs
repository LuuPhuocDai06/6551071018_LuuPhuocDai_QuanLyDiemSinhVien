using System.Globalization;
using QuanLyDiemSinhVien.BLL;
using QuanLyDiemSinhVien.Models;

namespace QuanLyDiemSinhVien.Forms
{
    public partial class frmSinhVien : Form
    {
        private readonly SinhVienBLL _bll = new();

        public frmSinhVien()
        {
            InitializeComponent();
        }

        private void frmSinhVien_Load(object? sender, EventArgs e)
        {
            // Đổ danh sách lớp vào ComboBox: hiển thị TenLop, giá trị thật là MaLop
            cboLop.DisplayMember = "TenLop";
            cboLop.ValueMember = "MaLop";
            cboLop.DataSource = _bll.LayDanhSachLop();

            LoadData();
            CauHinhLuoi();
            LamMoi();
        }

        // Nạp dữ liệu lên lưới (không truyền gì thì lấy tất cả)
        private void LoadData(List<SinhVien>? ds = null)
        {
            dgvSinhVien.DataSource = ds ?? _bll.LayTatCa();
        }

        private void CauHinhLuoi()
        {
            dgvSinhVien.Columns["MaSV"]!.HeaderText = "Mã SV";
            dgvSinhVien.Columns["HoTen"]!.HeaderText = "Họ tên";
            dgvSinhVien.Columns["NgaySinh"]!.HeaderText = "Ngày sinh";
            dgvSinhVien.Columns["GioiTinh"]!.HeaderText = "Giới tính";
            dgvSinhVien.Columns["DiaChi"]!.HeaderText = "Địa chỉ";
            dgvSinhVien.Columns["MaLop"]!.HeaderText = "Mã lớp";
        }

        // Đọc dữ liệu từ các ô nhập thành đối tượng SinhVien
        private SinhVien LayDuLieuTuForm()
        {
            return new SinhVien
            {
                MaSV = txtMaSV.Text,
                HoTen = txtHoTen.Text,
                NgaySinh = dtpNgaySinh.Value.ToString("yyyy-MM-dd"),
                GioiTinh = cboGioiTinh.Text,
                DiaChi = txtDiaChi.Text,
                MaLop = cboLop.SelectedValue?.ToString() ?? ""
            };
        }

        // Xóa trắng ô nhập, về trạng thái thêm mới
        private void LamMoi()
        {
            txtMaSV.Clear();
            txtMaSV.ReadOnly = false;
            txtHoTen.Clear();
            txtDiaChi.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            if (cboGioiTinh.Items.Count > 0) cboGioiTinh.SelectedIndex = 0;
            if (cboLop.Items.Count > 0) cboLop.SelectedIndex = 0;
            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        private void HienThongBao(bool thanhCong, string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK,
                thanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        // Bấm vào 1 dòng trên lưới thì đổ dữ liệu lên các ô nhập
        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv) return;

            txtMaSV.Text = sv.MaSV;
            txtMaSV.ReadOnly = true;   // không cho sửa khóa chính
            txtHoTen.Text = sv.HoTen;
            txtDiaChi.Text = sv.DiaChi;
            cboGioiTinh.SelectedItem = sv.GioiTinh;
            cboLop.SelectedValue = sv.MaLop;

            if (DateTime.TryParseExact(sv.NgaySinh, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ngay))
                dtpNgaySinh.Value = ngay;
            else
                dtpNgaySinh.Value = DateTime.Today;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            var kq = _bll.Them(LayDuLieuTuForm());
            HienThongBao(kq.ThanhCong, kq.ThongBao);
            if (kq.ThanhCong)
            {
                LoadData();
                LamMoi();
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            var kq = _bll.Sua(LayDuLieuTuForm());
            HienThongBao(kq.ThanhCong, kq.ThongBao);
            if (kq.ThanhCong)
            {
                LoadData();
                LamMoi();
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                HienThongBao(false, "Hãy chọn sinh viên cần xóa trên danh sách.");
                return;
            }

            var hoi = MessageBox.Show(
                $"Xóa sinh viên {txtMaSV.Text}? Điểm của sinh viên này cũng sẽ bị xóa.",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            var kq = _bll.Xoa(txtMaSV.Text);
            HienThongBao(kq.ThanhCong, kq.ThongBao);
            if (kq.ThanhCong)
            {
                LoadData();
                LamMoi();
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadData();
            LamMoi();
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            LoadData(_bll.TimKiem(txtTimKiem.Text));
        }
    }
}
