# Quản Lý Điểm Sinh Viên

Ứng dụng desktop quản lý điểm sinh viên, xây dựng bằng **C# WinForms (.NET 10)** và **SQL Server**.
Bài thực hành môn Lập trình hướng đối tượng.

## Thông tin sinh viên

| | |
|---|---|
| Họ và tên | Lưu Phước Đại |
| MSSV | 6551071018 |
| Môn học | Lập trình hướng đối tượng |

## Công nghệ sử dụng

- Ngôn ngữ: C#
- Framework: .NET 10, Windows Forms
- Cơ sở dữ liệu: SQL Server
- IDE: Visual Studio 2026
- Quản lý mã nguồn: Git, GitHub

## Chức năng

- [ ] Quản lý sinh viên (thêm, sửa, xóa, tìm kiếm)
- [ ] Quản lý môn học
- [ ] Nhập và cập nhật điểm
- [ ] Thống kê điểm trung bình, xếp loại theo lớp

> Các mục sẽ được đánh dấu `[x]` khi hoàn thành.

## Cấu trúc thư mục

```
6551071018_LuuPhuocDai_QuanLyDiemSinhVien/
├── SQL/                       # Script tạo cơ sở dữ liệu
│   └── QuanLyDiemSinhVien.sql
├── Models/                    # Các lớp thực thể (SinhVien, MonHoc, Diem...)
├── DAL/                       # Lớp truy cập dữ liệu
├── BLL/                       # Lớp xử lý nghiệp vụ
├── Forms/                     # Các form giao diện
├── Program.cs
├── QuanLyDiemSinhVien.csproj
└── QuanLyDiemSinhVien.slnx
```

Mô hình tổ chức: **Models → DAL → BLL → Forms**. Form không truy vấn CSDL trực tiếp mà gọi qua BLL, BLL gọi DAL.

## Hướng dẫn chạy

1. Clone repository:
   ```bash
   git clone https://github.com/LuuPhuocDai06/6551071018_LuuPhuocDai_QuanLyDiemSinhVien.git
   ```
2. Mở **SQL Server Management Studio**, chạy file `SQL/QuanLyDiemSinhVien.sql` để tạo cơ sở dữ liệu và dữ liệu mẫu.
3. Mở file `QuanLyDiemSinhVien.slnx` bằng Visual Studio.
4. Chỉnh chuỗi kết nối trong `DAL/DatabaseHelper.cs` cho đúng tên server SQL Server trên máy bạn.
5. Nhấn **F5** để chạy.

## Cơ sở dữ liệu

Gồm 5 bảng: `Khoa`, `Lop`, `SinhVien`, `MonHoc`, `Diem`.

- Một khoa có nhiều lớp, một lớp có nhiều sinh viên.
- Bảng `Diem` liên kết sinh viên với môn học (khóa chính gồm `MaSV` và `MaMH`).
- Điểm tổng kết được tính trong code, không lưu cứng trong CSDL.
