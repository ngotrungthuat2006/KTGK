namespace Covid19.UI
{
    partial class frmBenhNhan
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

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            btnThoat = new Button();
            btnCapNhat = new Button();
            cboLayNhiemTu = new ComboBox();
            lblLayNhiemTu = new Label();
            txtGhiChu = new TextBox();
            lblGhiChu = new Label();
            cboTinhTrang = new ComboBox();
            lblTinhTrang = new Label();
            txtTenBN = new TextBox();
            lblTenBN = new Label();
            txtMaBN = new TextBox();
            lblMaBN = new Label();
            dgvBenhNhan = new DataGridView();
            menuStrip1.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(920, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuChucNang
            // 
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuThoat });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Size = new Size(96, 24);
            mnuChucNang.Text = "Chức năng";
            // 
            // mnuThongKe
            // 
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.ShortcutKeys = Keys.Control | Keys.R;
            mnuThongKe.Size = new Size(216, 26);
            mnuThongKe.Text = "Thống Kê";
            mnuThongKe.Click += mnuThongKe_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(216, 26);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.Firebrick;
            lblTieuDe.Location = new Point(0, 28);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(920, 42);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Thông Tin Ca Bệnh COVID-19 tại Việt Nam";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpThongTin.Controls.Add(btnThoat);
            grpThongTin.Controls.Add(btnCapNhat);
            grpThongTin.Controls.Add(cboLayNhiemTu);
            grpThongTin.Controls.Add(lblLayNhiemTu);
            grpThongTin.Controls.Add(txtGhiChu);
            grpThongTin.Controls.Add(lblGhiChu);
            grpThongTin.Controls.Add(cboTinhTrang);
            grpThongTin.Controls.Add(lblTinhTrang);
            grpThongTin.Controls.Add(txtTenBN);
            grpThongTin.Controls.Add(lblTenBN);
            grpThongTin.Controls.Add(txtMaBN);
            grpThongTin.Controls.Add(lblMaBN);
            grpThongTin.Location = new Point(12, 76);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(340, 412);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin bệnh nhân";
            // 
            // lblMaBN
            // 
            lblMaBN.AutoSize = true;
            lblMaBN.Location = new Point(14, 34);
            lblMaBN.Name = "lblMaBN";
            lblMaBN.Size = new Size(51, 20);
            lblMaBN.TabIndex = 0;
            lblMaBN.Text = "Mã BN";
            // 
            // txtMaBN
            // 
            txtMaBN.Location = new Point(112, 31);
            txtMaBN.Name = "txtMaBN";
            txtMaBN.Size = new Size(210, 27);
            txtMaBN.TabIndex = 1;
            // 
            // lblTenBN
            // 
            lblTenBN.AutoSize = true;
            lblTenBN.Location = new Point(14, 72);
            lblTenBN.Name = "lblTenBN";
            lblTenBN.Size = new Size(54, 20);
            lblTenBN.TabIndex = 2;
            lblTenBN.Text = "Tên BN";
            // 
            // txtTenBN
            // 
            txtTenBN.Location = new Point(112, 69);
            txtTenBN.Name = "txtTenBN";
            txtTenBN.Size = new Size(210, 27);
            txtTenBN.TabIndex = 3;
            // 
            // lblTinhTrang
            // 
            lblTinhTrang.AutoSize = true;
            lblTinhTrang.Location = new Point(14, 110);
            lblTinhTrang.Name = "lblTinhTrang";
            lblTinhTrang.Size = new Size(76, 20);
            lblTinhTrang.TabIndex = 4;
            lblTinhTrang.Text = "Tình Trạng";
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(112, 107);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(210, 28);
            cboTinhTrang.TabIndex = 5;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(14, 148);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(59, 20);
            lblGhiChu.TabIndex = 6;
            lblGhiChu.Text = "Ghi Chú";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtGhiChu.Location = new Point(112, 148);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(210, 150);
            txtGhiChu.TabIndex = 7;
            // 
            // lblLayNhiemTu
            // 
            lblLayNhiemTu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLayNhiemTu.AutoSize = true;
            lblLayNhiemTu.Location = new Point(14, 314);
            lblLayNhiemTu.Name = "lblLayNhiemTu";
            lblLayNhiemTu.Size = new Size(94, 20);
            lblLayNhiemTu.TabIndex = 8;
            lblLayNhiemTu.Text = "Lây Nhiễm Từ:";
            // 
            // cboLayNhiemTu
            // 
            cboLayNhiemTu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cboLayNhiemTu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLayNhiemTu.FormattingEnabled = true;
            cboLayNhiemTu.Location = new Point(112, 311);
            cboLayNhiemTu.Name = "cboLayNhiemTu";
            cboLayNhiemTu.Size = new Size(210, 28);
            cboLayNhiemTu.TabIndex = 9;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCapNhat.Location = new Point(112, 360);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(98, 32);
            btnCapNhat.TabIndex = 10;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThoat.Location = new Point(224, 360);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(98, 32);
            btnThoat.TabIndex = 11;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // dgvBenhNhan
            // 
            dgvBenhNhan.AllowUserToAddRows = false;
            dgvBenhNhan.AllowUserToDeleteRows = false;
            dgvBenhNhan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBenhNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenhNhan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBenhNhan.Location = new Point(364, 83);
            dgvBenhNhan.MultiSelect = false;
            dgvBenhNhan.Name = "dgvBenhNhan";
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.RowHeadersWidth = 40;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhan.Size = new Size(544, 405);
            dgvBenhNhan.TabIndex = 3;
            dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;
            // 
            // frmBenhNhan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 500);
            Controls.Add(dgvBenhNhan);
            Controls.Add(grpThongTin);
            Controls.Add(lblTieuDe);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmBenhNhan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thông tin bệnh nhân";
            Load += frmBenhNhan_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuThoat;
        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaBN;
        private TextBox txtMaBN;
        private Label lblTenBN;
        private TextBox txtTenBN;
        private Label lblTinhTrang;
        private ComboBox cboTinhTrang;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Label lblLayNhiemTu;
        private ComboBox cboLayNhiemTu;
        private Button btnCapNhat;
        private Button btnThoat;
        private DataGridView dgvBenhNhan;
    }
}
