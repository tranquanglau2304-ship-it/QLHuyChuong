namespace QLHuyChuong;

partial class MainForm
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
        menuStrip1 = new MenuStrip();
        mnuChucNang = new ToolStripMenuItem();
        mnuNoiDung = new ToolStripMenuItem();
        mnuVDV = new ToolStripMenuItem();
        mnuHuyChuong = new ToolStripMenuItem();
        lblTitle = new Label();
        dgv = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        menuStrip1.SuspendLayout();
        SuspendLayout();
        // menuStrip1
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Size = new Size(760, 24);
        menuStrip1.Items.Add(mnuChucNang);
        // mnuChucNang
        mnuChucNang.Name = "mnuChucNang";
        mnuChucNang.Text = "Chức năng";
        mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuNoiDung, mnuVDV, mnuHuyChuong });
        // mnuNoiDung
        mnuNoiDung.Name = "mnuNoiDung";
        mnuNoiDung.Text = "Thêm nội dung thi đấu";
        mnuNoiDung.ShortcutKeys = Keys.F1;
        mnuNoiDung.Click += mnuNoiDung_Click;
        // mnuVDV
        mnuVDV.Name = "mnuVDV";
        mnuVDV.Text = "Quản lý vận động viên";
        mnuVDV.ShortcutKeys = Keys.F2;
        mnuVDV.Click += mnuVDV_Click;
        // mnuHuyChuong
        mnuHuyChuong.Name = "mnuHuyChuong";
        mnuHuyChuong.Text = "Ghi nhận huy chương";
        mnuHuyChuong.ShortcutKeys = Keys.F3;
        mnuHuyChuong.Click += mnuHuyChuong_Click;
        // lblTitle
        lblTitle.Name = "lblTitle";
        lblTitle.Location = new Point(0, 30);
        lblTitle.Size = new Size(760, 40);
        lblTitle.Text = "Bảng tổng sắp Huy Chương";
        lblTitle.ForeColor = Color.Red;
        lblTitle.Font = new Font("Segoe UI", 16F);
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // dgv
        dgv.Name = "dgv";
        dgv.Location = new Point(25, 90);
        dgv.Size = new Size(710, 325);
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 440);
        Controls.Add(menuStrip1);
        Controls.Add(lblTitle);
        Controls.Add(dgv);
        MainMenuStrip = menuStrip1;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bảng xếp hạng";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip1;
    private ToolStripMenuItem mnuChucNang;
    private ToolStripMenuItem mnuNoiDung;
    private ToolStripMenuItem mnuVDV;
    private ToolStripMenuItem mnuHuyChuong;
    private Label lblTitle;
    private DataGridView dgv;
}
