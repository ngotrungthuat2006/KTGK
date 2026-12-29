namespace Covid19.UI
{
    partial class frmThongKe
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
            grpThongKe = new GroupBox();
            btnTimKiem = new Button();
            cboTinhTrang = new ComboBox();
            lblTinhTrang = new Label();
            pnlReport = new Panel();
            grpThongKe.SuspendLayout();
            SuspendLayout();
            // 
            // grpThongKe
            // 
            grpThongKe.Controls.Add(btnTimKiem);
            grpThongKe.Controls.Add(cboTinhTrang);
            grpThongKe.Controls.Add(lblTinhTrang);
            grpThongKe.Dock = DockStyle.Top;
            grpThongKe.Location = new Point(0, 0);
            grpThongKe.Name = "grpThongKe";
            grpThongKe.Size = new Size(800, 105);
            grpThongKe.TabIndex = 0;
            grpThongKe.TabStop = false;
            grpThongKe.Text = "Thống kê theo tình trạng";
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(360, 66);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(100, 30);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(310, 29);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(240, 28);
            cboTinhTrang.TabIndex = 1;
            cboTinhTrang.SelectedIndexChanged += cboTinhTrang_SelectedIndexChanged;
            // 
            // lblTinhTrang
            // 
            lblTinhTrang.AutoSize = true;
            lblTinhTrang.Location = new Point(220, 32);
            lblTinhTrang.Name = "lblTinhTrang";
            lblTinhTrang.Size = new Size(78, 20);
            lblTinhTrang.TabIndex = 0;
            lblTinhTrang.Text = "Tình Trạng";
            // 
            // pnlReport
            // 
            pnlReport.Dock = DockStyle.Fill;
            pnlReport.Location = new Point(0, 105);
            pnlReport.Name = "pnlReport";
            pnlReport.Size = new Size(800, 445);
            pnlReport.TabIndex = 1;
            // 
            // frmThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            Controls.Add(pnlReport);
            Controls.Add(grpThongKe);
            Name = "frmThongKe";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thống kê";
            Load += frmThongKe_Load;
            grpThongKe.ResumeLayout(false);
            grpThongKe.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox grpThongKe;
        private Label lblTinhTrang;
        private ComboBox cboTinhTrang;
        private Button btnTimKiem;
        private Panel pnlReport;
    }
}
