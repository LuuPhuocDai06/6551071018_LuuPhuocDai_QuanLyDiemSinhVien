namespace QuanLyDiemSinhVien.Models
{
    public class MonHoc
    {
        public string MaMH { get; set; } = "";
        public string TenMH { get; set; } = "";
        public int SoTinChi { get; set; }

        // Trọng số điểm quá trình của môn (từ 0 đến 1), điểm thi chiếm phần còn lại
        public double TrongSoQT { get; set; } = 0.3;

        // Để ComboBox hiển thị tên môn
        public override string ToString() => TenMH;
    }
}
