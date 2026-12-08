using QuanLyDiemSinhVien.Models;

namespace QuanLyDiemSinhVien.DAL
{
    public class DiemDAL
    {
        // Bảng điểm của 1 sinh viên, ghép với bảng MonHoc để lấy tên môn, số tín chỉ và trọng số
        public List<DiemMonHoc> GetBangDiem(string maSV)
        {
            var list = new List<DiemMonHoc>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT d.MaSV, d.MaMH, m.TenMH, m.SoTinChi, m.TrongSoQT,
                                       d.DiemQT, d.DiemThi
                                FROM Diem d
                                JOIN MonHoc m ON m.MaMH = d.MaMH
                                WHERE d.MaSV = @ma
                                ORDER BY d.MaMH";
            cmd.Parameters.AddWithValue("@ma", maSV);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DiemMonHoc
                {
                    MaSV = reader.GetString(0),
                    MaMH = reader.GetString(1),
                    TenMH = reader.GetString(2),
                    SoTinChi = reader.GetInt32(3),
                    TrongSoQT = reader.GetDouble(4),
                    DiemQT = reader.IsDBNull(5) ? 0 : reader.GetDouble(5),
                    DiemThi = reader.IsDBNull(6) ? 0 : reader.GetDouble(6)
                });
            }
            return list;
        }

        // Chưa có điểm thì thêm mới, đã có rồi thì cập nhật
        public bool Upsert(Diem d)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Diem (MaSV, MaMH, DiemQT, DiemThi)
                                VALUES (@sv, @mh, @qt, @thi)
                                ON CONFLICT(MaSV, MaMH) DO UPDATE SET
                                    DiemQT = excluded.DiemQT,
                                    DiemThi = excluded.DiemThi";
            cmd.Parameters.AddWithValue("@sv", d.MaSV);
            cmd.Parameters.AddWithValue("@mh", d.MaMH);
            cmd.Parameters.AddWithValue("@qt", d.DiemQT);
            cmd.Parameters.AddWithValue("@thi", d.DiemThi);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(string maSV, string maMH)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Diem WHERE MaSV = @sv AND MaMH = @mh";
            cmd.Parameters.AddWithValue("@sv", maSV);
            cmd.Parameters.AddWithValue("@mh", maMH);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
