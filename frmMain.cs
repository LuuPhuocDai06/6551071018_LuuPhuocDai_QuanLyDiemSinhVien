using QuanLyDiemSinhVien.Forms;

namespace QuanLyDiemSinhVien
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnSinhVien_Click(object? sender, EventArgs e)
        {
            using var f = new frmSinhVien();
            f.ShowDialog();
        }

        private void btnNhapDiem_Click(object? sender, EventArgs e)
        {
            using var f = new frmNhapDiem();
            f.ShowDialog();
        }

        private void btnThoat_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}