namespace QuanLyDiemSinhVien.Models
{
    public class Diem
    {
        public string MaSV { get; set; } = "";
        public string MaMH { get; set; } = "";
        public double DiemQT { get; set; }
        public double DiemThi { get; set; }

        // Trọng số điểm quá trình (từ 0 đến 1) lấy từ môn học, điểm thi chiếm phần còn lại.
        // Không lưu trong bảng Diem.
        public double TrongSoQT { get; set; } = 0.3;
        public double TrongSoThi => 1 - TrongSoQT;

        // Điểm tổng kết = điểm thành phần × trọng số, làm tròn 1 chữ số thập phân.
        // Tính bằng decimal để tránh sai số số thực (ví dụ 7.65 bị tròn thành 7.6).
        public double DiemTongKet
        {
            get
            {
                decimal qt = (decimal)TrongSoQT;
                decimal tong = (decimal)DiemQT * qt + (decimal)DiemThi * (1m - qt);
                return (double)Math.Round(tong, 1, MidpointRounding.AwayFromZero);
            }
        }

        public double DiemThang4 => QuyDoiDiem.SangThang4(DiemTongKet);
        public string DiemChu => QuyDoiDiem.SangDiemChu(DiemTongKet);
        public string XepLoai => QuyDoiDiem.XepLoai(DiemTongKet);
    }
}
