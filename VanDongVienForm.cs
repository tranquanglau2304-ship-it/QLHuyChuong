namespace QLHuyChuong;

public partial class VanDongVienForm : Form
{
    public VanDongVienForm()
    {
        InitializeComponent();
    }

    private void VanDongVienForm_Load(object? sender, EventArgs e) => LoadData();
    private void btnCapNhat_Click(object? sender, EventArgs e) => Save();
    private void btnXoa_Click(object? sender, EventArgs e) => Delete();

    private void dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
            if (e.RowIndex < 0) return;
            var cells = dgv.Rows[e.RowIndex].Cells;
            txtMa.Text = (string)cells[0].Value!;
            txtTen.Text = (string)cells[1].Value!;
            if ((string)cells[2].Value! == "Nam") radNam.Checked = true; else radNu.Checked = true;
            cboQuocGia.SelectedItem = (string)cells[3].Value!;
    }

    void LoadData() => dgv.DataSource = Db.Query("""
        SELECT MaVDV AS [Mã VĐV], TenVDV AS [Họ tên],
               CASE GioiTinh WHEN 1 THEN N'Nam' ELSE N'Nữ' END AS [Giới tính],
               QuocGia AS [Quốc gia]
        FROM VanDongVien
        """);

    bool Exists(string id) =>
        Db.Query("SELECT 1 FROM VanDongVien WHERE MaVDV = @ma", ("@ma", id)).Rows.Count > 0;

    void Save()
    {
        string id = txtMa.Text.Trim(), name = txtTen.Text.Trim();
        string? error = id == "" ? "Mã VĐV không được để trống"
            : name == "" ? "Tên VĐV không được để trống"
            : cboQuocGia.SelectedItem == null ? "Vui lòng chọn quốc gia" : null;
        if (error != null) { MessageBox.Show(error); return; }

        bool exists = Exists(id);
        Db.Exec(exists
                ? "UPDATE VanDongVien SET TenVDV=@ten, GioiTinh=@gt, QuocGia=@qg WHERE MaVDV=@ma"
                : "INSERT INTO VanDongVien(MaVDV, TenVDV, GioiTinh, QuocGia) VALUES(@ma, @ten, @gt, @qg)",
            ("@ma", id), ("@ten", name), ("@gt", radNam.Checked), ("@qg", cboQuocGia.SelectedItem));
        LoadData();
        MessageBox.Show(exists ? "Cập nhật vận động viên thành công!" : "Thêm mới vận động viên thành công!");
    }

    void Delete()
    {
        string id = txtMa.Text.Trim();
        if (!Exists(id)) { MessageBox.Show("Không tìm thấy vận động viên cần xóa"); return; }

        bool hasMedal = Db.Query("SELECT 1 FROM HuyChuong WHERE MaVDV = @ma", ("@ma", id)).Rows.Count > 0;
        if (hasMedal && MessageBox.Show("Vận động viên này đã có huy chương. Xóa cả dữ liệu huy chương?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        Db.Exec("""
            SET XACT_ABORT ON;
            BEGIN TRAN;
            DELETE FROM HuyChuong WHERE MaVDV = @ma;
            DELETE FROM VanDongVien WHERE MaVDV = @ma;
            COMMIT;
            """, ("@ma", id));
        txtMa.Clear();
        txtTen.Clear();
        radNu.Checked = true;
        cboQuocGia.SelectedIndex = -1;
        LoadData();
        MessageBox.Show("Xóa vận động viên thành công!");
    }
}
