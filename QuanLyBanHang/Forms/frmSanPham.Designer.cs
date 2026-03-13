namespace QuanLyBanHang.Forms
{
    partial class frmSanPham
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSanPham));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lbTenDangNhap = new Label();
            gbSanPham = new GroupBox();
            btnDoiAnh = new Button();
            numDonGia = new NumericUpDown();
            numSoLuong = new NumericUpDown();
            picHinhAnh = new PictureBox();
            cboLoaiSanPham = new ComboBox();
            cboHangSanXuat = new ComboBox();
            txtMoTa = new TextBox();
            lbMoTaSP = new Label();
            lbMatKhau = new Label();
            txtTenSanPham = new TextBox();
            lbTenSanPham = new Label();
            lbHangSanXuat = new Label();
            btnTimKiem = new Button();
            btnNhap = new Button();
            btnXuat = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            lbPhanLoaiSP = new Label();
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            TenHangSanXuat = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            HinhAnh = new DataGridViewImageColumn();
            gbSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // lbTenDangNhap
            // 
            lbTenDangNhap.AutoSize = true;
            lbTenDangNhap.Font = new Font("Segoe UI", 8F);
            lbTenDangNhap.Location = new Point(384, 35);
            lbTenDangNhap.Margin = new Padding(4, 0, 4, 0);
            lbTenDangNhap.Name = "lbTenDangNhap";
            lbTenDangNhap.Size = new Size(97, 21);
            lbTenDangNhap.TabIndex = 17;
            lbTenDangNhap.Text = "Số lượng (*):";
            // 
            // gbSanPham
            // 
            gbSanPham.Controls.Add(btnDoiAnh);
            gbSanPham.Controls.Add(numDonGia);
            gbSanPham.Controls.Add(numSoLuong);
            gbSanPham.Controls.Add(picHinhAnh);
            gbSanPham.Controls.Add(cboLoaiSanPham);
            gbSanPham.Controls.Add(cboHangSanXuat);
            gbSanPham.Controls.Add(txtMoTa);
            gbSanPham.Controls.Add(lbMoTaSP);
            gbSanPham.Controls.Add(lbTenDangNhap);
            gbSanPham.Controls.Add(lbMatKhau);
            gbSanPham.Controls.Add(txtTenSanPham);
            gbSanPham.Controls.Add(lbTenSanPham);
            gbSanPham.Controls.Add(lbHangSanXuat);
            gbSanPham.Controls.Add(btnTimKiem);
            gbSanPham.Controls.Add(btnNhap);
            gbSanPham.Controls.Add(btnXuat);
            gbSanPham.Controls.Add(btnThoat);
            gbSanPham.Controls.Add(btnHuyBo);
            gbSanPham.Controls.Add(btnLuu);
            gbSanPham.Controls.Add(btnSua);
            gbSanPham.Controls.Add(btnXoa);
            gbSanPham.Controls.Add(btnThem);
            gbSanPham.Controls.Add(lbPhanLoaiSP);
            gbSanPham.Location = new Point(37, 15);
            gbSanPham.Margin = new Padding(4, 5, 4, 5);
            gbSanPham.Name = "gbSanPham";
            gbSanPham.Padding = new Padding(4, 5, 4, 5);
            gbSanPham.Size = new Size(1062, 243);
            gbSanPham.TabIndex = 6;
            gbSanPham.TabStop = false;
            gbSanPham.Text = "Thông tin sản phẩm";
            // 
            // btnDoiAnh
            // 
            btnDoiAnh.FlatAppearance.BorderColor = Color.Black;
            btnDoiAnh.FlatStyle = FlatStyle.Flat;
            btnDoiAnh.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnDoiAnh.Location = new Point(862, 35);
            btnDoiAnh.Margin = new Padding(4, 5, 4, 5);
            btnDoiAnh.Name = "btnDoiAnh";
            btnDoiAnh.Size = new Size(90, 35);
            btnDoiAnh.TabIndex = 32;
            btnDoiAnh.Text = "Đổi ảnh";
            btnDoiAnh.UseVisualStyleBackColor = true;
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(488, 72);
            numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(170, 31);
            numDonGia.TabIndex = 31;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(488, 36);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(170, 31);
            numSoLuong.TabIndex = 30;
            numSoLuong.ValueChanged += numSoLuong_ValueChanged;
            // 
            // picHinhAnh
            // 
            picHinhAnh.Image = (Image)resources.GetObject("picHinhAnh.Image");
            picHinhAnh.Location = new Point(722, 32);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(115, 137);
            picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhAnh.TabIndex = 29;
            picHinhAnh.TabStop = false;
            // 
            // cboLoaiSanPham
            // 
            cboLoaiSanPham.Font = new Font("Segoe UI", 9F);
            cboLoaiSanPham.FormattingEnabled = true;
            cboLoaiSanPham.Items.AddRange(new object[] { "Nhân viên", "Quản lý" });
            cboLoaiSanPham.Location = new Point(167, 35);
            cboLoaiSanPham.Name = "cboLoaiSanPham";
            cboLoaiSanPham.Size = new Size(210, 33);
            cboLoaiSanPham.Sorted = true;
            cboLoaiSanPham.TabIndex = 26;
            // 
            // cboHangSanXuat
            // 
            cboHangSanXuat.Font = new Font("Segoe UI", 9F);
            cboHangSanXuat.FormattingEnabled = true;
            cboHangSanXuat.Items.AddRange(new object[] { "Nhân viên", "Quản lý" });
            cboHangSanXuat.Location = new Point(167, 72);
            cboHangSanXuat.Name = "cboHangSanXuat";
            cboHangSanXuat.Size = new Size(210, 33);
            cboHangSanXuat.Sorted = true;
            cboHangSanXuat.TabIndex = 25;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(167, 142);
            txtMoTa.Margin = new Padding(4, 5, 4, 5);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(491, 30);
            txtMoTa.TabIndex = 24;
            // 
            // lbMoTaSP
            // 
            lbMoTaSP.AutoSize = true;
            lbMoTaSP.Font = new Font("Segoe UI", 8F);
            lbMoTaSP.Location = new Point(21, 142);
            lbMoTaSP.Margin = new Padding(4, 0, 4, 0);
            lbMoTaSP.Name = "lbMoTaSP";
            lbMoTaSP.Size = new Size(146, 21);
            lbMoTaSP.TabIndex = 23;
            lbMoTaSP.Text = "Mô tả sản phẩm (*):";
            // 
            // lbMatKhau
            // 
            lbMatKhau.AutoSize = true;
            lbMatKhau.Font = new Font("Segoe UI", 8F);
            lbMatKhau.Location = new Point(384, 72);
            lbMatKhau.Margin = new Padding(4, 0, 4, 0);
            lbMatKhau.Name = "lbMatKhau";
            lbMatKhau.Size = new Size(89, 21);
            lbMatKhau.TabIndex = 16;
            lbMatKhau.Text = "Đơn giá (*):";
            // 
            // txtTenSanPham
            // 
            txtTenSanPham.Location = new Point(167, 107);
            txtTenSanPham.Margin = new Padding(4, 5, 4, 5);
            txtTenSanPham.Multiline = true;
            txtTenSanPham.Name = "txtTenSanPham";
            txtTenSanPham.Size = new Size(491, 30);
            txtTenSanPham.TabIndex = 13;
            // 
            // lbTenSanPham
            // 
            lbTenSanPham.AutoSize = true;
            lbTenSanPham.Font = new Font("Segoe UI", 8F);
            lbTenSanPham.Location = new Point(21, 102);
            lbTenSanPham.Margin = new Padding(4, 0, 4, 0);
            lbTenSanPham.Name = "lbTenSanPham";
            lbTenSanPham.Size = new Size(129, 21);
            lbTenSanPham.TabIndex = 12;
            lbTenSanPham.Text = "Tên sản phẩm (*):";
            // 
            // lbHangSanXuat
            // 
            lbHangSanXuat.AutoSize = true;
            lbHangSanXuat.Font = new Font("Segoe UI", 8F);
            lbHangSanXuat.Location = new Point(21, 72);
            lbHangSanXuat.Margin = new Padding(4, 0, 4, 0);
            lbHangSanXuat.Name = "lbHangSanXuat";
            lbHangSanXuat.Size = new Size(132, 21);
            lbHangSanXuat.TabIndex = 11;
            lbHangSanXuat.Text = "Hãng sản xuất (*):";
            // 
            // btnTimKiem
            // 
            btnTimKiem.FlatAppearance.BorderColor = Color.Black;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnTimKiem.Location = new Point(764, 185);
            btnTimKiem.Margin = new Padding(4, 5, 4, 5);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(90, 35);
            btnTimKiem.TabIndex = 10;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnNhap
            // 
            btnNhap.FlatAppearance.BorderColor = Color.Black;
            btnNhap.FlatStyle = FlatStyle.Flat;
            btnNhap.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnNhap.Location = new Point(862, 185);
            btnNhap.Margin = new Padding(4, 5, 4, 5);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(90, 35);
            btnNhap.TabIndex = 9;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            // 
            // btnXuat
            // 
            btnXuat.FlatAppearance.BorderColor = Color.Black;
            btnXuat.FlatStyle = FlatStyle.Flat;
            btnXuat.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnXuat.Location = new Point(964, 185);
            btnXuat.Margin = new Padding(4, 5, 4, 5);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(90, 35);
            btnXuat.TabIndex = 8;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.FlatAppearance.BorderColor = Color.Black;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnThoat.Location = new Point(666, 185);
            btnThoat.Margin = new Padding(4, 5, 4, 5);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(90, 35);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnHuyBo
            // 
            btnHuyBo.FlatAppearance.BorderColor = Color.Black;
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnHuyBo.Location = new Point(568, 185);
            btnHuyBo.Margin = new Padding(4, 5, 4, 5);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(90, 35);
            btnHuyBo.TabIndex = 6;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.FlatAppearance.BorderColor = Color.Black;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnLuu.ForeColor = Color.FromArgb(0, 0, 192);
            btnLuu.Location = new Point(461, 185);
            btnLuu.Margin = new Padding(4, 5, 4, 5);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(90, 35);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.FlatAppearance.BorderColor = Color.Black;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnSua.Location = new Point(265, 185);
            btnSua.Margin = new Padding(4, 5, 4, 5);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 35);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.FlatAppearance.BorderColor = Color.Black;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(363, 185);
            btnXoa.Margin = new Padding(4, 5, 4, 5);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 35);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.FlatAppearance.BorderColor = Color.Black;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnThem.Location = new Point(167, 185);
            btnThem.Margin = new Padding(4, 5, 4, 5);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 35);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // lbPhanLoaiSP
            // 
            lbPhanLoaiSP.AutoSize = true;
            lbPhanLoaiSP.Font = new Font("Segoe UI", 8F);
            lbPhanLoaiSP.Location = new Point(20, 35);
            lbPhanLoaiSP.Margin = new Padding(4, 0, 4, 0);
            lbPhanLoaiSP.Name = "lbPhanLoaiSP";
            lbPhanLoaiSP.Size = new Size(98, 21);
            lbPhanLoaiSP.TabIndex = 0;
            lbPhanLoaiSP.Text = "Phân loại (*):";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Location = new Point(33, 268);
            groupBox2.Margin = new Padding(4, 5, 4, 5);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 5, 4, 5);
            groupBox2.Size = new Size(1066, 468);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách loại sản phẩm";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, TenLoai, TenHangSanXuat, TenSanPham, SoLuong, DonGia, HinhAnh });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(4, 29);
            dataGridView.Margin = new Padding(4, 5, 4, 5);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(1058, 434);
            dataGridView.TabIndex = 0;
            dataGridView.CellFormatting += dataGridView_CellFormatting;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // TenLoai
            // 
            TenLoai.HeaderText = "Phân loại";
            TenLoai.MinimumWidth = 8;
            TenLoai.Name = "TenLoai";
            TenLoai.ReadOnly = true;
            // 
            // TenHangSanXuat
            // 
            TenHangSanXuat.HeaderText = "Hãng sản xuất";
            TenHangSanXuat.MinimumWidth = 8;
            TenHangSanXuat.Name = "TenHangSanXuat";
            TenHangSanXuat.ReadOnly = true;
            // 
            // TenSanPham
            // 
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 8;
            TenSanPham.Name = "TenSanPham";
            TenSanPham.ReadOnly = true;
            // 
            // SoLuong
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.Format = "C0";
            dataGridViewCellStyle1.NullValue = null;
            SoLuong.DefaultCellStyle = dataGridViewCellStyle1;
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 8;
            SoLuong.Name = "SoLuong";
            SoLuong.ReadOnly = true;
            // 
            // DonGia
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.Format = "C0";
            DonGia.DefaultCellStyle = dataGridViewCellStyle2;
            DonGia.HeaderText = "Đơn giá";
            DonGia.MinimumWidth = 8;
            DonGia.Name = "DonGia";
            DonGia.ReadOnly = true;
            // 
            // HinhAnh
            // 
            HinhAnh.HeaderText = "Hình ảnh";
            HinhAnh.MinimumWidth = 8;
            HinhAnh.Name = "HinhAnh";
            HinhAnh.ReadOnly = true;
            // 
            // frmSanPham
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 750);
            Controls.Add(gbSanPham);
            Controls.Add(groupBox2);
            Name = "frmSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sản Phẩm";
            Load += frmSanPham_Load;
            gbSanPham.ResumeLayout(false);
            gbSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label lbTenDangNhap;
        private GroupBox gbSanPham;
        private Label lbMatKhau;
        private TextBox txtTenSanPham;
        private Label lbTenSanPham;
        private Label lbHangSanXuat;
        private Button btnTimKiem;
        private Button btnNhap;
        private Button btnXuat;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
        private Label lbPhanLoaiSP;
        private GroupBox groupBox2;
        private DataGridView dataGridView;
        private ComboBox cboHangSanXuat;
        private TextBox txtMoTa;
        private Label lbMoTaSP;
        private PictureBox picHinhAnh;
        private NumericUpDown numDonGia;
        private NumericUpDown numSoLuong;
        private ComboBox cboLoaiSanPham;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenLoai;
        private DataGridViewTextBoxColumn TenHangSanXuat;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewImageColumn HinhAnh;
        private Button btnDoiAnh;
    }
}