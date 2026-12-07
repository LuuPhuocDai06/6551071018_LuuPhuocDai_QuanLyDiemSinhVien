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
            using var cmd = conn.CreateCommand();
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
                    MaMH     TEXT PRIMARY KEY,
                    TenMH    TEXT NOT NULL,
                    SoTinChi INTEGER NOT NULL CHECK (SoTinChi > 0)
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
                INSERT OR IGNORE INTO Lop  VALUES ('CNTT02', 'CNTT K2', 'CNTT');
                INSERT OR IGNORE INTO MonHoc VALUES ('MH01', 'Lập trình hướng đối tượng', 3);
                INSERT OR IGNORE INTO MonHoc VALUES ('MH02', 'Cơ sở dữ liệu', 3);
                INSERT OR IGNORE INTO MonHoc VALUES ('MH03', 'Cấu trúc dữ liệu', 3);";
            cmd.ExecuteNonQuery();
        }
    }
}
