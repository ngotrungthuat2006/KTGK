using Covid19.BLL;

namespace Covid19.UI
{
    public partial class frmBenhNhan : Form
    {
        private readonly TinhTrangBLL _tinhTrangBLL = new TinhTrangBLL();
        private readonly BenhNhanBLL _benhNhanBLL = new BenhNhanBLL();

        public frmBenhNhan()
        {
            InitializeComponent();
        }

        private void frmBenhNhan_Load(object sender, EventArgs e)
        {
            try
            {
                LoadComboBoxTinhTrang();
                LoadComboBoxLayNhiemTu();
                LoadDataGridView();
                ResetNhapLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxTinhTrang()
        {
            var dsTinhTrang = _tinhTrangBLL.LayTatCa();
            cboTinhTrang.DataSource = dsTinhTrang;
            cboTinhTrang.DisplayMember = "TenTT";
            cboTinhTrang.ValueMember = "MaTT";
        }

        private void LoadComboBoxLayNhiemTu()
        {
            var dsBenhNhan = _benhNhanBLL.LayTatCa();
            var danhSach = new List<string> { string.Empty };
            danhSach.AddRange(dsBenhNhan.Select(b => b.MaBN));
            cboLayNhiemTu.DataSource = danhSach;
        }

        private void LoadDataGridView()
        {
            var dsHienThi = _benhNhanBLL.LayDanhSachHienThi();
            dgvBenhNhan.DataSource = null;
            dgvBenhNhan.DataSource = dsHienThi;

            if (dgvBenhNhan.Columns["MaBN"] != null)
                dgvBenhNhan.Columns["MaBN"].HeaderText = "Mã BN";
            if (dgvBenhNhan.Columns["TenBN"] != null)
                dgvBenhNhan.Columns["TenBN"].HeaderText = "Tên BN";
            if (dgvBenhNhan.Columns["TinhTrang"] != null)
                dgvBenhNhan.Columns["TinhTrang"].HeaderText = "Tình Trạng";
            if (dgvBenhNhan.Columns["F"] != null)
                dgvBenhNhan.Columns["F"].HeaderText = "F";
        }

        private void ResetNhapLieu()
        {
            txtMaBN.Clear();
            txtTenBN.Clear();
            txtGhiChu.Clear();
            if (cboTinhTrang.Items.Count > 0)
                cboTinhTrang.SelectedIndex = 0;
            if (cboLayNhiemTu.Items.Count > 0)
                cboLayNhiemTu.SelectedIndex = 0;
            txtMaBN.Focus();
        }

        private void dgvBenhNhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvBenhNhan.Rows[e.RowIndex].DataBoundItem is not BenhNhanHienThiDTO item) return;

            var bn = _benhNhanBLL.TimTheoMa(item.MaBN);
            if (bn == null) return;

            txtMaBN.Text = bn.MaBN;
            txtTenBN.Text = bn.TenBN;
            cboTinhTrang.SelectedValue = bn.MaTT;
            txtGhiChu.Text = bn.GhiChu ?? string.Empty;

            if (string.IsNullOrWhiteSpace(bn.BNTXG))
            {
                cboLayNhiemTu.SelectedIndex = 0;
            }
            else
            {
                cboLayNhiemTu.SelectedItem = bn.BNTXG;
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (cboTinhTrang.SelectedValue is not int maTT)
            {
                MessageBox.Show("Vui lòng chọn tình trạng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? bntxg = cboLayNhiemTu.SelectedItem?.ToString();
            var ketQua = _benhNhanBLL.CapNhatHoacThemMoi(
                txtMaBN.Text,
                txtTenBN.Text,
                maTT,
                txtGhiChu.Text,
                bntxg
            );

            if (!ketQua.ThanhCong)
            {
                MessageBox.Show(ketQua.ThongBao, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(ketQua.ThongBao, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadComboBoxLayNhiemTu();
            LoadDataGridView();
            ResetNhapLieu();
        }

        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            using var frm = new frmThongKe();
            frm.ShowDialog();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            ThoatChuongTrinh();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            ThoatChuongTrinh();
        }

        private void ThoatChuongTrinh()
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
