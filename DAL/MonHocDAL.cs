using QuanLyDiemSinhVien.Models;

namespace QuanLyDiemSinhVien.DAL
{
    public class MonHocDAL
    {
        public List<MonHoc> GetAll()
        {
            var list = new List<MonHoc>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT MaMH, TenMH, SoTinChi, TrongSoQT FROM MonHoc ORDER BY MaMH";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MonHoc
                {
                    MaMH = reader.GetString(0),
                    TenMH = reader.GetString(1),
                    SoTinChi = reader.GetInt32(2),
                    TrongSoQT = reader.GetDouble(3)
                });
            }
            return list;
        }
    }
}
