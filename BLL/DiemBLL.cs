using Microsoft.Data.Sqlite;
using QuanLyDiemSinhVien.DAL;
using QuanLyDiemSinhVien.Models;

namespace QuanLyDiemSinhVien.BLL
{
    public class DiemBLL
    {
        private readonly DiemDAL _dal = new();

        public List<DiemMonHoc> LayBangDiem(string maSV) => _dal.GetBangDiem(maSV);

        public (bool ThanhCong, string ThongBao) LuuDiem(
            string maSV, string maMH, double diemQT, double diemThi)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                return (false, "Chưa chọn sinh viên.");
            if (string.IsNullOrWhiteSpace(maMH))
                return (false, "Chưa chọn môn học.");
            if (diemQT < 0 || diemQT > 10 || diemThi < 0 || diemThi > 10)
                return (false, "Điểm phải nằm trong khoảng từ 0 đến 10.");

            try
            {
                _dal.Upsert(new Diem
                {
                    MaSV = maSV.Trim(),
                    MaMH = maMH.Trim(),
                    DiemQT = diemQT,
                    DiemThi = diemThi
                });
                return (true, "Lưu điểm thành công.");
            }
            catch (SqliteException ex)
            {
                return (false, "Lỗi cơ sở dữ liệu: " + ex.Message);
            }
        }

        public (bool ThanhCong, string ThongBao) XoaDiem(string maSV, string maMH)
        {
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(maMH))
                return (false, "Chưa chọn sinh viên hoặc môn học.");

            try
            {
                if (_dal.Delete(maSV.Trim(), maMH.Trim()))
                    return (true, "Xóa điểm thành công.");
                return (false, "Sinh viên chưa có điểm môn này.");
            }
            catch (SqliteException ex)
            {
                return (false, "Lỗi cơ sở dữ liệu: " + ex.Message);
            }
        }

        // Điểm trung bình thang 10, trọng số theo số tín chỉ, null nếu chưa có môn nào
        public double? TinhDiemTrungBinh(List<DiemMonHoc> bangDiem)
        {
            int tongTinChi = bangDiem.Sum(d => d.SoTinChi);
            if (tongTinChi == 0) return null;

            double tong = bangDiem.Sum(d => d.DiemTongKet * d.SoTinChi);
            return Math.Round(tong / tongTinChi, 2);
        }

        // Điểm trung bình thang 4 (GPA), trọng số theo số tín chỉ
        public double? TinhGPA(List<DiemMonHoc> bangDiem)
        {
            int tongTinChi = bangDiem.Sum(d => d.SoTinChi);
            if (tongTinChi == 0) return null;

            double tong = bangDiem.Sum(d => d.DiemThang4 * d.SoTinChi);
            return Math.Round(tong / tongTinChi, 2);
        }

        public static string XepLoaiTheoDiem(double diem10) => QuyDoiDiem.XepLoai(diem10);
    }
}
