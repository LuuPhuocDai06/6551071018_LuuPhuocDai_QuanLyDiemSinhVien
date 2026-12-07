using System.Globalization;
using Microsoft.Data.Sqlite;
using QuanLyDiemSinhVien.DAL;
using QuanLyDiemSinhVien.Models;

namespace QuanLyDiemSinhVien.BLL
{
    public class SinhVienBLL
    {
        private readonly SinhVienDAL _svDal = new();
        private readonly LopDAL _lopDal = new();

        public List<SinhVien> LayTatCa() => _svDal.GetAll();

        public List<SinhVien> TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return _svDal.GetAll();
            return _svDal.Search(tuKhoa.Trim());
        }

        public List<Lop> LayDanhSachLop() => _lopDal.GetAll();

        public (bool ThanhCong, string ThongBao) Them(SinhVien sv)
        {
            ChuanHoa(sv);
            string? loi = KiemTra(sv);
            if (loi != null) return (false, loi);

            if (_svDal.Exists(sv.MaSV))
                return (false, "Mã sinh viên đã tồn tại.");

            try
            {
                _svDal.Insert(sv);
                return (true, "Thêm sinh viên thành công.");
            }
            catch (SqliteException ex)
            {
                return (false, "Lỗi cơ sở dữ liệu: " + ex.Message);
            }
        }

        public (bool ThanhCong, string ThongBao) Sua(SinhVien sv)
        {
            ChuanHoa(sv);
            string? loi = KiemTra(sv);
            if (loi != null) return (false, loi);

            if (!_svDal.Exists(sv.MaSV))
                return (false, "Không tìm thấy sinh viên cần sửa.");

            try
            {
                _svDal.Update(sv);
                return (true, "Cập nhật sinh viên thành công.");
            }
            catch (SqliteException ex)
            {
                return (false, "Lỗi cơ sở dữ liệu: " + ex.Message);
            }
        }

        public (bool ThanhCong, string ThongBao) Xoa(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                return (false, "Chưa chọn sinh viên cần xóa.");

            try
            {
                if (_svDal.Delete(maSV.Trim()))
                    return (true, "Xóa sinh viên thành công.");
                return (false, "Không tìm thấy sinh viên cần xóa.");
            }
            catch (SqliteException ex)
            {
                return (false, "Lỗi cơ sở dữ liệu: " + ex.Message);
            }
        }

        // Cắt khoảng trắng thừa ở các ô nhập
        private static void ChuanHoa(SinhVien sv)
        {
            sv.MaSV = sv.MaSV.Trim();
            sv.HoTen = sv.HoTen.Trim();
            sv.NgaySinh = sv.NgaySinh.Trim();
            sv.GioiTinh = sv.GioiTinh.Trim();
            sv.DiaChi = sv.DiaChi.Trim();
            sv.MaLop = sv.MaLop.Trim();
        }

        // Trả về thông báo lỗi, hoặc null nếu dữ liệu hợp lệ
        private static string? KiemTra(SinhVien sv)
        {
            if (sv.MaSV == "") return "Mã sinh viên không được để trống.";
            if (sv.HoTen == "") return "Họ tên không được để trống.";
            if (sv.MaLop == "") return "Vui lòng chọn lớp.";

            if (sv.NgaySinh != "")
            {
                if (!DateTime.TryParseExact(sv.NgaySinh, "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ngay))
                    return "Ngày sinh không hợp lệ (định dạng yyyy-MM-dd).";
                if (ngay > DateTime.Today)
                    return "Ngày sinh không được lớn hơn ngày hiện tại.";
            }
            return null;
        }
    }
}
