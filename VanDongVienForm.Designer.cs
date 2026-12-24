namespace QLHuyChuong;

partial class VanDongVienForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitle = new Label();
        grpInfo = new GroupBox();
        lblMa = new Label();
        txtMa = new TextBox();
        lblTen = new Label();
        txtTen = new TextBox();
        lblGT = new Label();
        radNam = new RadioButton();
        radNu = new RadioButton();
        lblQG = new Label();
        cboQuocGia = new ComboBox();
        btnCapNhat = new Button();
        btnXoa = new Button();
        dgv = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        grpInfo.SuspendLayout();
        SuspendLayout();
        // lblTitle
        lblTitle.Name = "lblTitle";
        lblTitle.Location = new Point(0, 30);
        lblTitle.Size = new Size(920, 40);
        lblTitle.Text = "Danh Sách Vận Động Viên";
        lblTitle.ForeColor = Color.Red;
        lblTitle.Font = new Font("Segoe UI", 16F);
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // grpInfo
        grpInfo.Name = "grpInfo";
        grpInfo.Location = new Point(15, 80);
        grpInfo.Size = new Size(375, 340);
        grpInfo.Text = "Thông tin";
        grpInfo.TabStop = false;
        // lblMa
        lblMa.Name = "lblMa";
        lblMa.Location = new Point(15, 44);
        lblMa.Size = new Size(125, 23);
        lblMa.Text = "Mã VĐV";
        // txtMa
        txtMa.Name = "txtMa";
        txtMa.Location = new Point(140, 40);
        txtMa.Size = new Size(130, 23);
        txtMa.MaxLength = 10;
        // lblTen
        lblTen.Name = "lblTen";
        lblTen.Location = new Point(15, 94);
        lblTen.Size = new Size(125, 23);
        lblTen.Text = "Tên VĐV";
        // txtTen
        txtTen.Name = "txtTen";
        txtTen.Location = new Point(140, 90);
        txtTen.Size = new Size(215, 23);
        txtTen.MaxLength = 100;
        // lblGT
        lblGT.Name = "lblGT";
        lblGT.Location = new Point(15, 144);
        lblGT.Size = new Size(125, 23);
        lblGT.Text = "Giới tính";
        // radNam
        radNam.Name = "radNam";
        radNam.Location = new Point(140, 142);
        radNam.Size = new Size(80, 24);
        radNam.Text = "Nam";
        // radNu
        radNu.Name = "radNu";
        radNu.Location = new Point(230, 142);
        radNu.Size = new Size(80, 24);
        radNu.Text = "Nữ";
        radNu.Checked = true;
        radNu.TabStop = true;
        // lblQG
        lblQG.Name = "lblQG";
        lblQG.Location = new Point(15, 194);
        lblQG.Size = new Size(125, 23);
        lblQG.Text = "Quốc gia";
        // cboQuocGia
        cboQuocGia.Name = "cboQuocGia";
        cboQuocGia.Location = new Point(140, 190);
        cboQuocGia.Size = new Size(215, 23);
        cboQuocGia.DropDownStyle = ComboBoxStyle.DropDownList;
        cboQuocGia.Items.AddRange(new object[] { "Thái Lan", "Indonesia", "Việt Nam", "Philippines", "Singapore", "Malaysia", "Myanmar", "Lào", "Brunei", "Đông Timor", "Campuchia" });
        // btnCapNhat
        btnCapNhat.Name = "btnCapNhat";
        btnCapNhat.Location = new Point(50, 255);
        btnCapNhat.Size = new Size(110, 34);
        btnCapNhat.Text = "Cập nhật";
        btnCapNhat.UseVisualStyleBackColor = true;
        btnCapNhat.Click += btnCapNhat_Click;
        // btnXoa
        btnXoa.Name = "btnXoa";
        btnXoa.Location = new Point(200, 255);
        btnXoa.Size = new Size(110, 34);
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = true;
        btnXoa.Click += btnXoa_Click;
        // dgv
        dgv.Name = "dgv";
        dgv.Location = new Point(405, 90);
        dgv.Size = new Size(500, 330);
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.CellClick += dgv_CellClick;
        // VanDongVienForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(920, 440);
        Controls.Add(lblTitle);
        Controls.Add(grpInfo);
        Controls.Add(dgv);
        grpInfo.Controls.Add(lblMa);
        grpInfo.Controls.Add(txtMa);
        grpInfo.Controls.Add(lblTen);
        grpInfo.Controls.Add(txtTen);
        grpInfo.Controls.Add(lblGT);
        grpInfo.Controls.Add(radNam);
        grpInfo.Controls.Add(radNu);
        grpInfo.Controls.Add(lblQG);
        grpInfo.Controls.Add(cboQuocGia);
        grpInfo.Controls.Add(btnCapNhat);
        grpInfo.Controls.Add(btnXoa);
        Name = "VanDongVienForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý vận động viên";
        Load += VanDongVienForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        grpInfo.ResumeLayout(false);
        grpInfo.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private GroupBox grpInfo;
    private Label lblMa;
    private TextBox txtMa;
    private Label lblTen;
    private TextBox txtTen;
    private Label lblGT;
    private RadioButton radNam;
    private RadioButton radNu;
    private Label lblQG;
    private ComboBox cboQuocGia;
    private Button btnCapNhat;
    private Button btnXoa;
    private DataGridView dgv;
}
