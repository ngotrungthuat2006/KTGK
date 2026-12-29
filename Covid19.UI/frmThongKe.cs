using Covid19.BLL;
using Microsoft.Reporting.WinForms;

namespace Covid19.UI
{
    public partial class frmThongKe : Form
    {
        private readonly TinhTrangBLL _tinhTrangBLL = new TinhTrangBLL();
        private readonly BenhNhanBLL _benhNhanBLL = new BenhNhanBLL();
        private readonly ReportViewer _reportViewer = new ReportViewer();

        public frmThongKe()
        {
            InitializeComponent();
            _reportViewer.Dock = DockStyle.Fill;
            pnlReport.Controls.Add(_reportViewer);
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                var dsTinhTrang = _tinhTrangBLL.LayTatCa();
                cboTinhTrang.DataSource = dsTinhTrang;
                cboTinhTrang.DisplayMember = "TenTT";
                cboTinhTrang.ValueMember = "MaTT";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách tình trạng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (cboTinhTrang.SelectedValue is not int maTT)
            {
                MessageBox.Show("Vui lòng chọn tình trạng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tenTinhTrang = cboTinhTrang.Text;
                var duLieu = _benhNhanBLL.LayDuLieuThongKeTheoTinhTrang(maTT);

                string reportPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Reports",
                    "rptThongKeBenhNhan.rdlc"
                );

                _reportViewer.LocalReport.ReportPath = reportPath;
                _reportViewer.LocalReport.DataSources.Clear();
                _reportViewer.LocalReport.DataSources.Add(new ReportDataSource("dsBenhNhan", duLieu));
                _reportViewer.LocalReport.SetParameters(new ReportParameter("pTinhTrang", tenTinhTrang));
                _reportViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất báo cáo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboTinhTrang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
