namespace QuanLyDiemSinhVien.Models
{
    // Điểm kèm thông tin môn học để hiển thị trên lưới.
    // Kế thừa Diem nên dùng lại DiemTongKet và XepLoai.
    public class DiemMonHoc : Diem
    {
        public string TenMH { get; set; } = "";
        public int SoTinChi { get; set; }
    }
}
