using System.Data;

namespace QLHuyChuong;

public partial class HuyChuongForm : Form
{
    public HuyChuongForm()
    {
        InitializeComponent();
    }

    static string Value(ComboBox c, string col) => (c.SelectedItem as DataRowView)?[col].ToString() ?? "";

    private void HuyChuongForm_Load(object? sender, EventArgs e)
    {
            cboVDV.DisplayMember = "TenVDV";
            cboVDV.ValueMember = "MaVDV";
            cboVDV.DataSource = Db.Query("SELECT MaVDV, TenVDV, QuocGia FROM VanDongVien");
            cboNoiDung.DisplayMember = "TenNoiDung";
            cboNoiDung.ValueMember = "MaNoiDung";
            cboNoiDung.DataSource = Db.Query("SELECT MaNoiDung, TenNoiDung, MonThi FROM NoiDungThiDau");
            cboLoai.SelectedIndex = 0;
    }

    private void cboVDV_SelectedIndexChanged(object? sender, EventArgs e) => txtQuocTich.Text = Value(cboVDV, "QuocGia");
    private void cboNoiDung_SelectedIndexChanged(object? sender, EventArgs e) => txtMonThi.Text = Value(cboNoiDung, "MonThi");

    private void btnThem_Click(object? sender, EventArgs e)
    {
            if (cboVDV.SelectedValue == null || cboNoiDung.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn vận động viên và nội dung thi đấu");
                return;
            }
            var ps = new (string, object?)[] { ("@v", cboVDV.SelectedValue), ("@n", cboNoiDung.SelectedValue) };
            if (Db.Query("SELECT 1 FROM HuyChuong WHERE MaVDV=@v AND MaNoiDung=@n", ps).Rows.Count > 0)
            {
                MessageBox.Show("Vận động viên đã có huy chương ở nội dung này");
                return;
            }
            Db.Exec("INSERT INTO HuyChuong(MaVDV, MaNoiDung, LoaiHuyChuong) VALUES(@v, @n, @l)",
                [.. ps, ("@l", cboLoai.SelectedItem)]);
            MessageBox.Show("Thêm mới thành công!");
    }
}
