# Quản Lý Điểm Sinh Viên

Ứng dụng desktop quản lý sinh viên và điểm số, viết bằng **C# WinForms (.NET 10)**, lưu dữ liệu bằng **SQLite**.
Bài thực hành môn Lập trình trực quan.

## Thông tin sinh viên

| | |
|---|---|
| Họ và tên | Lưu Phước Đại |
| MSSV | 6551071018 |
| Môn học | Lập trình trực quan |

## Công nghệ sử dụng

- Ngôn ngữ: C#
- Framework: .NET 10, Windows Forms
- Cơ sở dữ liệu: SQLite (thư viện `Microsoft.Data.Sqlite`)
- Quản lý mã nguồn: Git, GitHub

## Chức năng

-  Quản lý sinh viên (thêm, sửa, xóa)
-  Tìm kiếm sinh viên theo mã hoặc họ tên
-  Nhập, sửa, xóa điểm thành phần theo môn học, hiển thị bảng điểm
-  Điểm tổng kết theo trọng số, quy đổi thang 4 và điểm chữ


## Quy tắc tính điểm

- Mỗi môn học có **trọng số điểm quá trình** riêng, điểm thi chiếm phần còn lại.
- Điểm tổng kết = điểm quá trình × trọng số + điểm thi × (1 − trọng số), làm tròn 1 chữ số thập phân.
- Điểm trung bình (thang 10 và thang 4) tính có trọng số theo số tín chỉ.

Bảng quy đổi (thang 10 sang điểm chữ và thang 4):

| Thang 10 | Điểm chữ | Thang 4 |
|---|---|---|
| 8.5 – 10 | A | 4.0 |
| 8.0 – 8.4 | B+ | 3.5 |
| 7.0 – 7.9 | B | 3.0 |
| 6.5 – 6.9 | C+ | 2.5 |
| 5.5 – 6.4 | C | 2.0 |
| 5.0 – 5.4 | D+ | 1.5 |
| 4.0 – 4.9 | D | 1.0 |
| dưới 4.0 | F | 0 |

Xếp loại môn học (thang 10): từ 8.0 là Giỏi, từ 6.5 là Khá, từ 5.0 là Trung bình, dưới 5.0 là Yếu.

## Cấu trúc thư mục

```
6551071018_LuuPhuocDai_QuanLyDiemSinhVien/
├── Models/                  # Lớp thực thể
│   ├── Khoa.cs, Lop.cs, SinhVien.cs, MonHoc.cs
│   ├── Diem.cs              # Tự tính điểm tổng kết, thang 4, điểm chữ, xếp loại
│   ├── QuyDoiDiem.cs        # Bảng quy đổi điểm (một chỗ duy nhất để chỉnh)
│   └── DiemMonHoc.cs        # Kế thừa Diem, thêm tên môn và số tín chỉ
├── DAL/                     # Truy cập cơ sở dữ liệu
│   ├── DatabaseHelper.cs    # Kết nối, tự tạo bảng và dữ liệu mẫu
│   ├── SinhVienDAL.cs, LopDAL.cs, MonHocDAL.cs, DiemDAL.cs
├── BLL/                     # Xử lý nghiệp vụ, kiểm tra dữ liệu
│   ├── SinhVienBLL.cs, MonHocBLL.cs, DiemBLL.cs
├── Forms/                   # Giao diện
│   ├── frmSinhVien.cs       # Quản lý và tìm kiếm sinh viên
│   └── frmNhapDiem.cs       # Nhập điểm
├── frmMain.cs               # Form chính, điều hướng
├── Program.cs
├── QuanLyDiemSinhVien.csproj
└── QuanLyDiemSinhVien.slnx
```

Mô hình ba lớp: **Forms → BLL → DAL → SQLite**. Form không truy vấn cơ sở dữ liệu trực tiếp mà gọi qua BLL, BLL kiểm tra dữ liệu rồi gọi DAL.

## Cơ sở dữ liệu

Gồm 5 bảng: `Khoa`, `Lop`, `SinhVien`, `MonHoc`, `Diem`.

- Một khoa có nhiều lớp, một lớp có nhiều sinh viên.
- Bảng `Diem` liên kết sinh viên với môn học (khóa chính gồm `MaSV` và `MaMH`).
- Xóa sinh viên thì điểm của sinh viên đó bị xóa theo (`ON DELETE CASCADE`).
- Điểm tổng kết không lưu trong cơ sở dữ liệu mà được tính trong code.

Không cần cài SQL Server. File `QuanLyDiem.db` được ứng dụng tự tạo (kèm dữ liệu mẫu về khoa, lớp, môn học) trong thư mục chạy ở lần mở đầu tiên.

## Hướng dẫn chạy

Yêu cầu: Windows, đã cài [.NET 10 SDK](https://dotnet.microsoft.com/download).

1. Clone repository:
   ```bash
   git clone https://github.com/LuuPhuocDai06/6551071018_LuuPhuocDai_QuanLyDiemSinhVien.git
   cd 6551071018_LuuPhuocDai_QuanLyDiemSinhVien
   ```
2. Chạy bằng dòng lệnh:
   ```bash
   dotnet run
   ```
   hoặc mở file `QuanLyDiemSinhVien.slnx` bằng Visual Studio 2025 trở lên và nhấn **F5**.
3. Lần đầu mở, thêm sinh viên ở mục **Quản lý sinh viên**, sau đó vào **Nhập điểm** để nhập điểm.