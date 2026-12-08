using Microsoft.Data.Sqlite;

namespace QuanLyDiemSinhVien.DAL
{
    public static class DatabaseHelper
    {
        private static readonly string DbPath =
            Path.Combine(AppContext.BaseDirectory, "QuanLyDiem.db");

        private static readonly string ConnectionString = $"Data Source={DbPath}";

        // Mở kết nối và bật kiểm tra khóa ngoại (SQLite mặc định tắt)
        public static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
            return conn;
        }

        // Tạo bảng nếu chưa có và nạp dữ liệu mẫu, gọi mỗi lần mở app
        public static void Initialize()
        {
            using var conn = GetConnection();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Khoa (
                        MaKhoa  TEXT PRIMARY KEY,
                        TenKhoa TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Lop (
                        MaLop  TEXT PRIMARY KEY,
                        TenLop TEXT NOT NULL,
                        MaKhoa TEXT NOT NULL,
                        FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa)
                    );

                    CREATE TABLE IF NOT EXISTS SinhVien (
                        MaSV     TEXT PRIMARY KEY,
                        HoTen    TEXT NOT NULL,
                        NgaySinh TEXT,
                        GioiTinh TEXT,
                        DiaChi   TEXT,
                        MaLop    TEXT NOT NULL,
                        FOREIGN KEY (MaLop) REFERENCES Lop(MaLop)
                    );

                    CREATE TABLE IF NOT EXISTS MonHoc (
                        MaMH      TEXT PRIMARY KEY,
                        TenMH     TEXT NOT NULL,
                        SoTinChi  INTEGER NOT NULL CHECK (SoTinChi > 0),
                        TrongSoQT REAL NOT NULL DEFAULT 0.3
                                  CHECK (TrongSoQT >= 0 AND TrongSoQT <= 1)
                    );

                    CREATE TABLE IF NOT EXISTS Diem (
                        MaSV    TEXT NOT NULL,
                        MaMH    TEXT NOT NULL,
                        DiemQT  REAL CHECK (DiemQT BETWEEN 0 AND 10),
                        DiemThi REAL CHECK (DiemThi BETWEEN 0 AND 10),
                        PRIMARY KEY (MaSV, MaMH),
                        FOREIGN KEY (MaSV) REFERENCES SinhVien(MaSV) ON DELETE CASCADE,
                        FOREIGN KEY (MaMH) REFERENCES MonHoc(MaMH)
                    );

                    INSERT OR IGNORE INTO Khoa VALUES ('CNTT', 'Công nghệ thông tin');
                    INSERT OR IGNORE INTO Lop  VALUES ('CNTT01', 'CNTT K1', 'CNTT');
                    INSERT OR IGNORE INTO Lop  VALUES ('CNTT02', 'CNTT K2', 'CNTT');";
                cmd.ExecuteNonQuery();
            }

            // File .db tạo từ bản cũ chưa có cột trọng số thì thêm vào, không cần xóa dữ liệu
            ThemCotTrongSoNeuThieu(conn);

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT OR IGNORE INTO MonHoc (MaMH, TenMH, SoTinChi, TrongSoQT)
                        VALUES ('MH01', 'Lập trình hướng đối tượng', 3, 0.3);
                    INSERT OR IGNORE INTO MonHoc (MaMH, TenMH, SoTinChi, TrongSoQT)
                        VALUES ('MH02', 'Cơ sở dữ liệu', 3, 0.4);
                    INSERT OR IGNORE INTO MonHoc (MaMH, TenMH, SoTinChi, TrongSoQT)
                        VALUES ('MH03', 'Cấu trúc dữ liệu', 3, 0.3);";
                cmd.ExecuteNonQuery();
            }
        }

        private static void ThemCotTrongSoNeuThieu(SqliteConnection conn)
        {
            using var kiemTra = conn.CreateCommand();
            kiemTra.CommandText =
                "SELECT COUNT(1) FROM pragma_table_info('MonHoc') WHERE name = 'TrongSoQT'";
            bool daCoCot = Convert.ToInt64(kiemTra.ExecuteScalar()) > 0;
            if (daCoCot) return;

            using var them = conn.CreateCommand();
            them.CommandText =
                "ALTER TABLE MonHoc ADD COLUMN TrongSoQT REAL NOT NULL DEFAULT 0.3";
            them.ExecuteNonQuery();
        }
    }
}
