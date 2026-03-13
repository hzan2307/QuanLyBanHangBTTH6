namespace QuanLyBanHang.Forms
{
    partial class frmNhanVien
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
            DiaChi = new DataGridViewTextBoxColumn();
            txtDienThoai = new TextBox();
            txtDiaChi = new TextBox();
            lbDiaChi = new Label();
            lbSoDienThoai = new Label();
            btnTimKiem = new Button();
            btnNhap = new Button();
            btnXuat = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            HoVaTen = new DataGridViewTextBoxColumn();
            ID = new DataGridViewTextBoxColumn();
            dataGridView = new DataGridView();
            DienThoai = new DataGridViewTextBoxColumn();
            TenDangNhap = new DataGridViewTextBoxColumn();
            QuyenHan = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            btnLuu = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            lbHoVaTen = new Label();
            txtHoVaTen = new TextBox();
            gbKhachHang = new GroupBox();
            cboQuyenHan = new ComboBox();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            lbTenDangNhap = new Label();
            lbMatKhau = new Label();
            lbQuyenHan = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBox2.SuspendLayout();
            gbKhachHang.SuspendLayout();
            SuspendLayout();
            // 
            // DiaChi
            // 
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 8;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(162, 64);
            txtDienThoai.Margin = new Padding(4, 5, 4, 5);
            txtDienThoai.Multiline = true;
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(170, 30);
            txtDienThoai.TabIndex = 14;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(161, 99);
            txtDiaChi.Margin = new Padding(4, 5, 4, 5);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(170, 30);
            txtDiaChi.TabIndex = 13;
            // 
            // lbDiaChi
            // 
            lbDiaChi.AutoSize = true;
            lbDiaChi.Font = new Font("Segoe UI", 8F);
            lbDiaChi.Location = new Point(39, 96);
            lbDiaChi.Margin = new Padding(4, 0, 4, 0);
            lbDiaChi.Name = "lbDiaChi";
            lbDiaChi.Size = new Size(45, 13);
            lbDiaChi.TabIndex = 12;
            lbDiaChi.Text = "Địa chỉ:";
            // 
            // lbSoDienThoai
            // 
            lbSoDienThoai.AutoSize = true;
            lbSoDienThoai.Font = new Font("Segoe UI", 8F);
            lbSoDienThoai.Location = new Point(39, 63);
            lbSoDienThoai.Margin = new Padding(4, 0, 4, 0);
            lbSoDienThoai.Name = "lbSoDienThoai";
            lbSoDienThoai.Size = new Size(79, 13);
            lbSoDienThoai.TabIndex = 11;
            lbSoDienThoai.Text = "Số điện thoại:";
            // 
            // btnTimKiem
            // 
            btnTimKiem.FlatAppearance.BorderColor = Color.Black;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnTimKiem.Location = new Point(934, 18);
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
            btnNhap.Location = new Point(934, 54);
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
            btnXuat.Location = new Point(934, 94);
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
            btnThoat.Location = new Point(836, 98);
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
            btnHuyBo.Location = new Point(836, 58);
            btnHuyBo.Margin = new Padding(4, 5, 4, 5);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(90, 35);
            btnHuyBo.TabIndex = 6;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            // 
            // HoVaTen
            // 
            HoVaTen.HeaderText = "Họ và tên";
            HoVaTen.MinimumWidth = 8;
            HoVaTen.Name = "HoVaTen";
            HoVaTen.ReadOnly = true;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, HoVaTen, DienThoai, DiaChi, TenDangNhap, QuyenHan });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(4, 21);
            dataGridView.Margin = new Padding(4, 5, 4, 5);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(1048, 546);
            dataGridView.TabIndex = 0;
            dataGridView.CellContentClick += dataGridView_CellContentClick;
            dataGridView.CellFormatting += dataGridView_CellFormatting_1;
            // 
            // DienThoai
            // 
            DienThoai.HeaderText = "Điện thoại";
            DienThoai.MinimumWidth = 8;
            DienThoai.Name = "DienThoai";
            DienThoai.ReadOnly = true;
            // 
            // TenDangNhap
            // 
            TenDangNhap.HeaderText = "Tên đăng nhập";
            TenDangNhap.MinimumWidth = 8;
            TenDangNhap.Name = "TenDangNhap";
            TenDangNhap.ReadOnly = true;
            // 
            // QuyenHan
            // 
            QuyenHan.HeaderText = "Quyền hạn";
            QuyenHan.MinimumWidth = 8;
            QuyenHan.Name = "QuyenHan";
            QuyenHan.ReadOnly = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Location = new Point(43, 164);
            groupBox2.Margin = new Padding(4, 5, 4, 5);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 5, 4, 5);
            groupBox2.Size = new Size(1056, 572);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách loại sản phẩm";
            // 
            // btnLuu
            // 
            btnLuu.FlatAppearance.BorderColor = Color.Black;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            btnLuu.ForeColor = Color.FromArgb(0, 0, 192);
            btnLuu.Location = new Point(836, 18);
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
            btnSua.Location = new Point(738, 58);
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
            btnXoa.Location = new Point(738, 98);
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
            btnThem.Location = new Point(738, 18);
            btnThem.Margin = new Padding(4, 5, 4, 5);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 35);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // lbHoVaTen
            // 
            lbHoVaTen.AutoSize = true;
            lbHoVaTen.Font = new Font("Segoe UI", 8F);
            lbHoVaTen.Location = new Point(39, 29);
            lbHoVaTen.Margin = new Padding(4, 0, 4, 0);
            lbHoVaTen.Name = "lbHoVaTen";
            lbHoVaTen.Size = new Size(73, 13);
            lbHoVaTen.TabIndex = 0;
            lbHoVaTen.Text = "Họ và tên (*):";
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(163, 29);
            txtHoVaTen.Margin = new Padding(4, 5, 4, 5);
            txtHoVaTen.Multiline = true;
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(170, 30);
            txtHoVaTen.TabIndex = 1;
            // 
            // gbKhachHang
            // 
            gbKhachHang.Controls.Add(cboQuyenHan);
            gbKhachHang.Controls.Add(txtTenDangNhap);
            gbKhachHang.Controls.Add(txtMatKhau);
            gbKhachHang.Controls.Add(lbTenDangNhap);
            gbKhachHang.Controls.Add(lbMatKhau);
            gbKhachHang.Controls.Add(lbQuyenHan);
            gbKhachHang.Controls.Add(txtDienThoai);
            gbKhachHang.Controls.Add(txtDiaChi);
            gbKhachHang.Controls.Add(lbDiaChi);
            gbKhachHang.Controls.Add(lbSoDienThoai);
            gbKhachHang.Controls.Add(btnTimKiem);
            gbKhachHang.Controls.Add(btnNhap);
            gbKhachHang.Controls.Add(btnXuat);
            gbKhachHang.Controls.Add(btnThoat);
            gbKhachHang.Controls.Add(btnHuyBo);
            gbKhachHang.Controls.Add(btnLuu);
            gbKhachHang.Controls.Add(btnSua);
            gbKhachHang.Controls.Add(btnXoa);
            gbKhachHang.Controls.Add(btnThem);
            gbKhachHang.Controls.Add(txtHoVaTen);
            gbKhachHang.Controls.Add(lbHoVaTen);
            gbKhachHang.Location = new Point(43, 15);
            gbKhachHang.Margin = new Padding(4, 5, 4, 5);
            gbKhachHang.Name = "gbKhachHang";
            gbKhachHang.Padding = new Padding(4, 5, 4, 5);
            gbKhachHang.Size = new Size(1056, 138);
            gbKhachHang.TabIndex = 4;
            gbKhachHang.TabStop = false;
            gbKhachHang.Text = "Thông tin khách hàng";
            // 
            // cboQuyenHan
            // 
            cboQuyenHan.Font = new Font("Segoe UI", 9F);
            cboQuyenHan.FormattingEnabled = true;
            cboQuyenHan.Items.AddRange(new object[] { "Nhân viên", "Quản lý" });
            cboQuyenHan.Location = new Point(539, 99);
            cboQuyenHan.Name = "cboQuyenHan";
            cboQuyenHan.Size = new Size(170, 23);
            cboQuyenHan.Sorted = true;
            cboQuyenHan.TabIndex = 22;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(539, 30);
            txtTenDangNhap.Margin = new Padding(4, 5, 4, 5);
            txtTenDangNhap.Multiline = true;
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(170, 30);
            txtTenDangNhap.TabIndex = 21;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(539, 65);
            txtMatKhau.Margin = new Padding(4, 5, 4, 5);
            txtMatKhau.Multiline = true;
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(170, 30);
            txtMatKhau.TabIndex = 18;
            // 
            // lbTenDangNhap
            // 
            lbTenDangNhap.AutoSize = true;
            lbTenDangNhap.Font = new Font("Segoe UI", 8F);
            lbTenDangNhap.Location = new Point(396, 29);
            lbTenDangNhap.Margin = new Padding(4, 0, 4, 0);
            lbTenDangNhap.Name = "lbTenDangNhap";
            lbTenDangNhap.Size = new Size(102, 13);
            lbTenDangNhap.TabIndex = 17;
            lbTenDangNhap.Text = "Tên đăng nhập (*):";
            // 
            // lbMatKhau
            // 
            lbMatKhau.AutoSize = true;
            lbMatKhau.Font = new Font("Segoe UI", 8F);
            lbMatKhau.Location = new Point(396, 63);
            lbMatKhau.Margin = new Padding(4, 0, 4, 0);
            lbMatKhau.Name = "lbMatKhau";
            lbMatKhau.Size = new Size(73, 13);
            lbMatKhau.TabIndex = 16;
            lbMatKhau.Text = "Mật khẩu (*):";
            // 
            // lbQuyenHan
            // 
            lbQuyenHan.AutoSize = true;
            lbQuyenHan.Font = new Font("Segoe UI", 8F);
            lbQuyenHan.Location = new Point(396, 100);
            lbQuyenHan.Margin = new Padding(4, 0, 4, 0);
            lbQuyenHan.Name = "lbQuyenHan";
            lbQuyenHan.Size = new Size(77, 13);
            lbQuyenHan.TabIndex = 15;
            lbQuyenHan.Text = "Quyền hạn(*):";
            // 
            // frmNhanVien
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1143, 750);
            Controls.Add(groupBox2);
            Controls.Add(gbKhachHang);
            Name = "frmNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhân viên";
            Load += frmNhanVien_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBox2.ResumeLayout(false);
            gbKhachHang.ResumeLayout(false);
            gbKhachHang.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn DiaChi;
        private TextBox txtDienThoai;
        private TextBox txtDiaChi;
        private Label lbDiaChi;
        private Label lbSoDienThoai;
        private Button btnTimKiem;
        private Button btnNhap;
        private Button btnXuat;
        private Button btnThoat;
        private Button btnHuyBo;
        private DataGridViewTextBoxColumn HoVaTen;
        private DataGridViewTextBoxColumn ID;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn DienThoai;
        private GroupBox groupBox2;
        private Button btnLuu;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
        private Label lbHoVaTen;
        private TextBox txtHoVaTen;
        private GroupBox gbKhachHang;
        private ComboBox cboQuyenHan;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Label lbTenDangNhap;
        private Label lbMatKhau;
        private Label lbQuyenHan;
        private DataGridViewTextBoxColumn TenDangNhap;
        private DataGridViewTextBoxColumn QuyenHan;
    }
}