#nullable disable
namespace QuanLyDiemSinhVien.Forms
{
    partial class frmNhapDiem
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
            lblSinhVien = new Label();
            cboSinhVien = new ComboBox();
            grpNhap = new GroupBox();
            lblMonHoc = new Label();
            cboMonHoc = new ComboBox();
            lblDiemQT = new Label();
            nudDiemQT = new NumericUpDown();
            lblDiemThi = new Label();
            nudDiemThi = new NumericUpDown();
            btnLuu = new Button();
            btnXoa = new Button();
            dgvDiem = new DataGridView();
            lblTongKet = new Label();
            grpNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiemQT).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDiemThi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDiem).BeginInit();
            SuspendLayout();

            // lblSinhVien
            lblSinhVien.AutoSize = true;
            lblSinhVien.Location = new Point(12, 17);
            lblSinhVien.Name = "lblSinhVien";
            lblSinhVien.Text = "Sinh viên:";

            // cboSinhVien
            cboSinhVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSinhVien.FormattingEnabled = true;
            cboSinhVien.Location = new Point(100, 13);
            cboSinhVien.Name = "cboSinhVien";
            cboSinhVien.Size = new Size(360, 28);
            cboSinhVien.Format += cboSinhVien_Format;
            cboSinhVien.SelectedIndexChanged += cboSinhVien_SelectedIndexChanged;

            // grpNhap
            grpNhap.Controls.Add(lblMonHoc);
            grpNhap.Controls.Add(cboMonHoc);
            grpNhap.Controls.Add(lblDiemQT);
            grpNhap.Controls.Add(nudDiemQT);
            grpNhap.Controls.Add(lblDiemThi);
            grpNhap.Controls.Add(nudDiemThi);
            grpNhap.Controls.Add(btnLuu);
            grpNhap.Controls.Add(btnXoa);
            grpNhap.Location = new Point(12, 52);
            grpNhap.Name = "grpNhap";
            grpNhap.Size = new Size(776, 115);
            grpNhap.TabStop = false;
            grpNhap.Text = "Nhập điểm";

            // lblMonHoc
            lblMonHoc.AutoSize = true;
            lblMonHoc.Location = new Point(15, 34);
            lblMonHoc.Name = "lblMonHoc";
            lblMonHoc.Text = "Môn học:";

            // cboMonHoc
            cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonHoc.Location = new Point(140, 30);
            cboMonHoc.Name = "cboMonHoc";
            cboMonHoc.Size = new Size(290, 28);
            cboMonHoc.SelectedIndexChanged += cboMonHoc_SelectedIndexChanged;

            // lblDiemQT
            lblDiemQT.AutoSize = true;
            lblDiemQT.Location = new Point(15, 72);
            lblDiemQT.Name = "lblDiemQT";
            lblDiemQT.Text = "Điểm quá trình:";

            // nudDiemQT
            nudDiemQT.DecimalPlaces = 2;
            nudDiemQT.Increment = 0.25M;
            nudDiemQT.Location = new Point(140, 68);
            nudDiemQT.Maximum = 10M;
            nudDiemQT.Minimum = 0M;
            nudDiemQT.Name = "nudDiemQT";
            nudDiemQT.Size = new Size(90, 27);

            // lblDiemThi
            lblDiemThi.AutoSize = true;
            lblDiemThi.Location = new Point(260, 72);
            lblDiemThi.Name = "lblDiemThi";
            lblDiemThi.Text = "Điểm thi:";

            // nudDiemThi
            nudDiemThi.DecimalPlaces = 2;
            nudDiemThi.Increment = 0.25M;
            nudDiemThi.Location = new Point(340, 68);
            nudDiemThi.Maximum = 10M;
            nudDiemThi.Minimum = 0M;
            nudDiemThi.Name = "nudDiemThi";
            nudDiemThi.Size = new Size(90, 27);

            // btnLuu
            btnLuu.Location = new Point(560, 28);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(190, 30);
            btnLuu.Text = "Lưu điểm";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;

            // btnXoa
            btnXoa.Location = new Point(560, 68);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(190, 30);
            btnXoa.Text = "Xóa điểm";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;

            // dgvDiem
            dgvDiem.AllowUserToAddRows = false;
            dgvDiem.AllowUserToDeleteRows = false;
            dgvDiem.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDiem.Location = new Point(12, 177);
            dgvDiem.MultiSelect = false;
            dgvDiem.Name = "dgvDiem";
            dgvDiem.ReadOnly = true;
            dgvDiem.RowHeadersVisible = false;
            dgvDiem.RowHeadersWidth = 51;
            dgvDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiem.Size = new Size(776, 290);
            dgvDiem.CellClick += dgvDiem_CellClick;

            // lblTongKet
            lblTongKet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongKet.AutoSize = true;
            lblTongKet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTongKet.Location = new Point(12, 478);
            lblTongKet.Name = "lblTongKet";
            lblTongKet.Text = "";

            // frmNhapDiem
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 515);
            Controls.Add(lblSinhVien);
            Controls.Add(cboSinhVien);
            Controls.Add(grpNhap);
            Controls.Add(dgvDiem);
            Controls.Add(lblTongKet);
            Name = "frmNhapDiem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhập điểm";
            Load += frmNhapDiem_Load;
            grpNhap.ResumeLayout(false);
            grpNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiemQT).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDiemThi).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDiem).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSinhVien;
        private ComboBox cboSinhVien;
        private GroupBox grpNhap;
        private Label lblMonHoc;
        private ComboBox cboMonHoc;
        private Label lblDiemQT;
        private NumericUpDown nudDiemQT;
        private Label lblDiemThi;
        private NumericUpDown nudDiemThi;
        private Button btnLuu;
        private Button btnXoa;
        private DataGridView dgvDiem;
        private Label lblTongKet;
    }
}
