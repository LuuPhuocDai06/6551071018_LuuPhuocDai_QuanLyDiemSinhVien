using Microsoft.Data.Sqlite;
using QuanLyDiemSinhVien.Models;

namespace QuanLyDiemSinhVien.DAL
{
    public class SinhVienDAL
    {
        private const string SelectColumns =
            "SELECT MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, MaLop FROM SinhVien";

        // Đọc 1 dòng kết quả thành đối tượng SinhVien
        private static SinhVien MapRow(SqliteDataReader r)
        {
            return new SinhVien
            {
                MaSV = r.GetString(0),
                HoTen = r.GetString(1),
                NgaySinh = r.IsDBNull(2) ? "" : r.GetString(2),
                GioiTinh = r.IsDBNull(3) ? "" : r.GetString(3),
                DiaChi = r.IsDBNull(4) ? "" : r.GetString(4),
                MaLop = r.GetString(5)
            };
        }

        public List<SinhVien> GetAll()
        {
            var list = new List<SinhVien>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = SelectColumns + " ORDER BY MaSV";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapRow(reader));
            return list;
        }

        // Tìm theo mã hoặc họ tên
        public List<SinhVien> Search(string tuKhoa)
        {
            var list = new List<SinhVien>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = SelectColumns +
                " WHERE MaSV LIKE @kw OR HoTen LIKE @kw ORDER BY MaSV";
            cmd.Parameters.AddWithValue("@kw", "%" + tuKhoa + "%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapRow(reader));
            return list;
        }

        public bool Exists(string maSV)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(1) FROM SinhVien WHERE MaSV = @ma";
            cmd.Parameters.AddWithValue("@ma", maSV);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        public bool Insert(SinhVien sv)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, MaLop)
                                VALUES (@ma, @ten, @ns, @gt, @dc, @lop)";
            cmd.Parameters.AddWithValue("@ma", sv.MaSV);
            cmd.Parameters.AddWithValue("@ten", sv.HoTen);
            cmd.Parameters.AddWithValue("@ns", sv.NgaySinh);
            cmd.Parameters.AddWithValue("@gt", sv.GioiTinh);
            cmd.Parameters.AddWithValue("@dc", sv.DiaChi);
            cmd.Parameters.AddWithValue("@lop", sv.MaLop);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Update(SinhVien sv)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE SinhVien
                                SET HoTen = @ten, NgaySinh = @ns, GioiTinh = @gt,
                                    DiaChi = @dc, MaLop = @lop
                                WHERE MaSV = @ma";
            cmd.Parameters.AddWithValue("@ma", sv.MaSV);
            cmd.Parameters.AddWithValue("@ten", sv.HoTen);
            cmd.Parameters.AddWithValue("@ns", sv.NgaySinh);
            cmd.Parameters.AddWithValue("@gt", sv.GioiTinh);
            cmd.Parameters.AddWithValue("@dc", sv.DiaChi);
            cmd.Parameters.AddWithValue("@lop", sv.MaLop);
            return cmd.ExecuteNonQuery() > 0;
        }

        // Xóa sinh viên, điểm của sinh viên đó tự bị xóa theo (ON DELETE CASCADE)
        public bool Delete(string maSV)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM SinhVien WHERE MaSV = @ma";
            cmd.Parameters.AddWithValue("@ma", maSV);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
