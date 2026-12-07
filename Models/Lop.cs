namespace QuanLyDiemSinhVien.Models
{
    public class Lop
    {
        public string MaLop { get; set; } = "";
        public string TenLop { get; set; } = "";
        public string MaKhoa { get; set; } = "";

        // Để ComboBox hiển thị tên lớp
        public override string ToString() => TenLop;
    }
}
