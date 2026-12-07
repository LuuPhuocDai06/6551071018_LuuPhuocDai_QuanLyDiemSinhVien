using QuanLyDiemSinhVien.Models;

namespace QuanLyDiemSinhVien.DAL
{
    public class LopDAL
    {
        // Lấy danh sách lớp để đổ vào ComboBox
        public List<Lop> GetAll()
        {
            var list = new List<Lop>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT MaLop, TenLop, MaKhoa FROM Lop ORDER BY MaLop";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Lop
                {
                    MaLop = reader.GetString(0),
                    TenLop = reader.GetString(1),
                    MaKhoa = reader.GetString(2)
                });
            }
            return list;
        }
    }
}
