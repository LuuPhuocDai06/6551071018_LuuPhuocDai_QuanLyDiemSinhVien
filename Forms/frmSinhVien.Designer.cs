#nullable disable
namespace QuanLyDiemSinhVien.Forms
{
    partial class frmSinhVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            grpThongTin = new GroupBox();
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            cboGioiTinh = new ComboBox();
            lblLop = new Label();
            cboLop = new ComboBox();
            lblDiaChi = new Label();
            txtDiaChi = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvSinhVien = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();

            // lblTimKiem
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(12, 17);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm kiếm:";

            // txtTimKiem
            txtTimKiem.Location = new Point(85, 13);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(250, 27);
            txtTimKiem.PlaceholderText = "Nhập mã hoặc họ tên";

            // btnTimKiem
            btnTimKiem.Location = new Point(345, 11);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(90, 30);
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;

            // grpThongTin
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(cboGioiTinh);
            grpThongTin.Controls.Add(lblLop);
            grpThongTin.Controls.Add(cboLop);
            grpThongTin.Controls.Add(lblDiaChi);
            grpThongTin.Controls.Add(txtDiaChi);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Location = new Point(12, 52);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(876, 190);
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sinh viên";

            // lblMaSV
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(15, 34);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Text = "Mã SV:";

            // txtMaSV
            txtMaSV.Location = new Point(100, 30);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(200, 27);

            // lblHoTen
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(15, 69);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên:";

            // txtHoTen
            txtHoTen.Location = new Point(100, 65);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(200, 27);

            // lblNgaySinh
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(15, 104);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Text = "Ngày sinh:";

            // dtpNgaySinh
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Location = new Point(100, 100);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(200, 27);

            // lblGioiTinh
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(15, 139);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Text = "Giới tính:";

            // cboGioiTinh
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGioiTinh.Location = new Point(100, 135);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(200, 28);

            // lblLop
            lblLop.AutoSize = true;
            lblLop.Location = new Point(330, 34);
            lblLop.Name = "lblLop";
            lblLop.Text = "Lớp:";

            // cboLop
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.Location = new Point(400, 30);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(250, 28);

            // lblDiaChi
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(330, 69);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Text = "Địa chỉ:";

            // txtDiaChi
            txtDiaChi.Location = new Point(400, 65);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(250, 27);

            // btnThem
            btnThem.Location = new Point(690, 25);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(170, 30);
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;

            // btnSua
            btnSua.Location = new Point(690, 65);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(170, 30);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;

            // btnXoa
            btnXoa.Location = new Point(690, 105);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(170, 30);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;

            // btnLamMoi
            btnLamMoi.Location = new Point(690, 145);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(170, 30);
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;

            // dgvSinhVien
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(12, 252);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(876, 336);
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;

            // frmSinhVien
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTimKiem);
            Controls.Add(grpThongTin);
            Controls.Add(dgvSinhVien);
            Name = "frmSinhVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sinh viên";
            Load += frmSinhVien_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private GroupBox grpThongTin;
        private Label lblMaSV;
        private TextBox txtMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private ComboBox cboGioiTinh;
        private Label lblLop;
        private ComboBox cboLop;
        private Label lblDiaChi;
        private TextBox txtDiaChi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvSinhVien;
    }
}
