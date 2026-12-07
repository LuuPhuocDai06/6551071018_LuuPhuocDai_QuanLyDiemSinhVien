#nullable disable
namespace QuanLyDiemSinhVien
{
    partial class frmMain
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
            lblTieuDe = new Label();
            btnSinhVien = new Button();
            btnThoat = new Button();
            SuspendLayout();

            // lblTieuDe
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.Location = new Point(40, 30);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(400, 50);
            lblTieuDe.Text = "QUẢN LÝ ĐIỂM SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            // btnSinhVien
            btnSinhVien.Location = new Point(120, 110);
            btnSinhVien.Name = "btnSinhVien";
            btnSinhVien.Size = new Size(240, 50);
            btnSinhVien.Text = "Quản lý sinh viên";
            btnSinhVien.UseVisualStyleBackColor = true;
            btnSinhVien.Click += btnSinhVien_Click;

            // btnThoat
            btnThoat.Location = new Point(120, 180);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(240, 50);
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;

            // frmMain
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 270);
            Controls.Add(lblTieuDe);
            Controls.Add(btnSinhVien);
            Controls.Add(btnThoat);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý điểm sinh viên";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Button btnSinhVien;
        private Button btnThoat;
    }
}