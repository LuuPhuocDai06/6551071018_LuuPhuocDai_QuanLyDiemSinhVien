namespace QuanLyDiemSinhVien.Models
{
    public class MonHoc
    {
        public string MaMH { get; set; } = "";
        public string TenMH { get; set; } = "";
        public int SoTinChi { get; set; }

        // Để ComboBox hiển thị tên môn
        public override string ToString() => TenMH;
    }
}
