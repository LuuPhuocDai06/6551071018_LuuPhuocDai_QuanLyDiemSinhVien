using QuanLyDiemSinhVien.DAL;
using QuanLyDiemSinhVien.Models;

namespace QuanLyDiemSinhVien.BLL
{
    public class MonHocBLL
    {
        private readonly MonHocDAL _dal = new();

        public List<MonHoc> LayTatCa() => _dal.GetAll();
    }
}
