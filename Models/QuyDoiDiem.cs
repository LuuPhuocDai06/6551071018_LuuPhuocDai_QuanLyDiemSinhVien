namespace QuanLyDiemSinhVien.Models
{
    // Bảng quy đổi điểm thang 10 sang thang 4 và điểm chữ.
    // Toàn bộ ngưỡng nằm ở một chỗ này, muốn đổi theo quy chế thì chỉ sửa ở đây.
    public static class QuyDoiDiem
    {
        private static readonly (double Tu, string Chu, double Thang4)[] Bang =
        {
            (8.5, "A",  4.0),
            (8.0, "B+", 3.5),
            (7.0, "B",  3.0),
            (6.5, "C+", 2.5),
            (5.5, "C",  2.0),
            (5.0, "D+", 1.5),
            (4.0, "D",  1.0),
            (0.0, "F",  0.0)
        };

        // Tìm dòng đầu tiên mà điểm đạt ngưỡng (bảng xếp từ cao xuống thấp)
        private static (double Tu, string Chu, double Thang4) Tim(double diem10)
        {
            foreach (var muc in Bang)
            {
                if (diem10 >= muc.Tu) return muc;
            }
            return Bang[^1];
        }

        public static string SangDiemChu(double diem10) => Tim(diem10).Chu;

        public static double SangThang4(double diem10) => Tim(diem10).Thang4;

        // Xếp loại theo thang 10
        public static string XepLoai(double diem10)
        {
            if (diem10 >= 8) return "Giỏi";
            if (diem10 >= 6.5) return "Khá";
            if (diem10 >= 5) return "Trung bình";
            return "Yếu";
        }
    }
}
