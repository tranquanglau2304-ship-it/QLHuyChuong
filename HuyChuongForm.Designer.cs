namespace QLHuyChuong;

partial class HuyChuongForm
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
        grpHC = new GroupBox();
        lblVDV = new Label();
        cboVDV = new ComboBox();
        lblQT = new Label();
        txtQuocTich = new TextBox();
        lblND = new Label();
        cboNoiDung = new ComboBox();
        lblMT = new Label();
        txtMonThi = new TextBox();
        lblHC = new Label();
        cboLoai = new ComboBox();
        btnThem = new Button();
        grpHC.SuspendLayout();
        SuspendLayout();
        // lblTitle
        lblTitle.Name = "lblTitle";
        lblTitle.Location = new Point(0, 30);
        lblTitle.Size = new Size(720, 40);
        lblTitle.Text = "Thành tích Huy Chương";
        lblTitle.ForeColor = Color.Red;
        lblTitle.Font = new Font("Segoe UI", 16F);
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // grpHC
        grpHC.Name = "grpHC";
        grpHC.Location = new Point(15, 85);
        grpHC.Size = new Size(690, 200);
        grpHC.Text = "Ghi nhận huy chương";
        grpHC.TabStop = false;
        // lblVDV
        lblVDV.Name = "lblVDV";
        lblVDV.Location = new Point(15, 44);
        lblVDV.Size = new Size(125, 23);
        lblVDV.Text = "Vận động viên";
        // cboVDV
        cboVDV.Name = "cboVDV";
        cboVDV.Location = new Point(145, 40);
        cboVDV.Size = new Size(230, 23);
        cboVDV.DropDownStyle = ComboBoxStyle.DropDownList;
        cboVDV.SelectedIndexChanged += cboVDV_SelectedIndexChanged;
        // lblQT
        lblQT.Name = "lblQT";
        lblQT.Location = new Point(390, 44);
        lblQT.Size = new Size(125, 23);
        lblQT.Text = "Quốc tịch";
        // txtQuocTich
        txtQuocTich.Name = "txtQuocTich";
        txtQuocTich.Location = new Point(520, 40);
        txtQuocTich.Size = new Size(155, 23);
        txtQuocTich.ReadOnly = true;
        // lblND
        lblND.Name = "lblND";
        lblND.Location = new Point(15, 94);
        lblND.Size = new Size(125, 23);
        lblND.Text = "Nội dung";
        // cboNoiDung
        cboNoiDung.Name = "cboNoiDung";
        cboNoiDung.Location = new Point(145, 90);
        cboNoiDung.Size = new Size(230, 23);
        cboNoiDung.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNoiDung.SelectedIndexChanged += cboNoiDung_SelectedIndexChanged;
        // lblMT
        lblMT.Name = "lblMT";
        lblMT.Location = new Point(390, 94);
        lblMT.Size = new Size(125, 23);
        lblMT.Text = "Môn thi";
        // txtMonThi
        txtMonThi.Name = "txtMonThi";
        txtMonThi.Location = new Point(520, 90);
        txtMonThi.Size = new Size(155, 23);
        txtMonThi.ReadOnly = true;
        // lblHC
        lblHC.Name = "lblHC";
        lblHC.Location = new Point(15, 144);
        lblHC.Size = new Size(125, 23);
        lblHC.Text = "Huy chương";
        // cboLoai
        cboLoai.Name = "cboLoai";
        cboLoai.Location = new Point(145, 140);
        cboLoai.Size = new Size(230, 23);
        cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLoai.Items.AddRange(new object[] { "Vàng", "Bạc", "Đồng" });
        // btnThem
        btnThem.Name = "btnThem";
        btnThem.Location = new Point(300, 305);
        btnThem.Size = new Size(120, 40);
        btnThem.Text = "Thêm mới";
        btnThem.UseVisualStyleBackColor = true;
        btnThem.Click += btnThem_Click;
        // HuyChuongForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 370);
        Controls.Add(lblTitle);
        Controls.Add(grpHC);
        Controls.Add(btnThem);
        grpHC.Controls.Add(lblVDV);
        grpHC.Controls.Add(cboVDV);
        grpHC.Controls.Add(lblQT);
        grpHC.Controls.Add(txtQuocTich);
        grpHC.Controls.Add(lblND);
        grpHC.Controls.Add(cboNoiDung);
        grpHC.Controls.Add(lblMT);
        grpHC.Controls.Add(txtMonThi);
        grpHC.Controls.Add(lblHC);
        grpHC.Controls.Add(cboLoai);
        Name = "HuyChuongForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ghi nhận huy chương";
        Load += HuyChuongForm_Load;
        grpHC.ResumeLayout(false);
        grpHC.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private GroupBox grpHC;
    private Label lblVDV;
    private ComboBox cboVDV;
    private Label lblQT;
    private TextBox txtQuocTich;
    private Label lblND;
    private ComboBox cboNoiDung;
    private Label lblMT;
    private TextBox txtMonThi;
    private Label lblHC;
    private ComboBox cboLoai;
    private Button btnThem;
}
