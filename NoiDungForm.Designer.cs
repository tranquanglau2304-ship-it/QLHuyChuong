namespace QLHuyChuong;

partial class NoiDungForm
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
        lblTen = new Label();
        txtTen = new TextBox();
        lblMon = new Label();
        txtMon = new TextBox();
        btnThem = new Button();
        SuspendLayout();
        // lblTitle
        lblTitle.Name = "lblTitle";
        lblTitle.Location = new Point(0, 30);
        lblTitle.Size = new Size(450, 40);
        lblTitle.Text = "Nội dung thi đấu";
        lblTitle.ForeColor = Color.Red;
        lblTitle.Font = new Font("Segoe UI", 16F);
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // lblTen
        lblTen.Name = "lblTen";
        lblTen.Location = new Point(20, 94);
        lblTen.Size = new Size(125, 23);
        lblTen.Text = "Tên nội dung";
        // txtTen
        txtTen.Name = "txtTen";
        txtTen.Location = new Point(150, 90);
        txtTen.Size = new Size(270, 23);
        txtTen.MaxLength = 100;
        // lblMon
        lblMon.Name = "lblMon";
        lblMon.Location = new Point(20, 139);
        lblMon.Size = new Size(125, 23);
        lblMon.Text = "Môn thi";
        // txtMon
        txtMon.Name = "txtMon";
        txtMon.Location = new Point(150, 135);
        txtMon.Size = new Size(270, 23);
        txtMon.MaxLength = 50;
        // btnThem
        btnThem.Name = "btnThem";
        btnThem.Location = new Point(150, 185);
        btnThem.Size = new Size(110, 34);
        btnThem.Text = "Thêm mới";
        btnThem.UseVisualStyleBackColor = true;
        btnThem.Click += btnThem_Click;
        // NoiDungForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(450, 250);
        Controls.Add(lblTitle);
        Controls.Add(lblTen);
        Controls.Add(txtTen);
        Controls.Add(lblMon);
        Controls.Add(txtMon);
        Controls.Add(btnThem);
        Name = "NoiDungForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Thêm mới nội dung thi đấu";
        Load += NoiDungForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblTen;
    private TextBox txtTen;
    private Label lblMon;
    private TextBox txtMon;
    private Button btnThem;
}
