namespace QuanLyDiemSinhVien.Models
{
    public class Diem
    {
        public string MaSV { get; set; } = "";
        public string MaMH { get; set; } = "";
        public double DiemQT { get; set; }
        public double DiemThi { get; set; }

        // Tính từ 2 điểm trên, không lưu trong CSDL
        public double DiemTongKet => Math.Round(DiemQT * 0.3 + DiemThi * 0.7, 2);

        public string XepLoai
        {
            get
            {
                if (DiemTongKet >= 8) return "Giỏi";
                if (DiemTongKet >= 6.5) return "Khá";
                if (DiemTongKet >= 5) return "Trung bình";
                return "Yếu";
            }
        }
    }
}
