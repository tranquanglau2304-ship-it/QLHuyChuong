namespace QLHuyChuong;

public partial class NoiDungForm : Form
{
    public NoiDungForm()
    {
        InitializeComponent();
    }

    private void NoiDungForm_Load(object? sender, EventArgs e) => AcceptButton = btnThem;

    private void btnThem_Click(object? sender, EventArgs e)
    {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Tên nội dung không được để trống");
                txtTen.Focus();
                return;
            }
            Db.Exec("INSERT INTO NoiDungThiDau(TenNoiDung, MonThi) VALUES(@t, @m)",
                ("@t", txtTen.Text.Trim()),
                ("@m", string.IsNullOrWhiteSpace(txtMon.Text) ? null : txtMon.Text.Trim()));
            MessageBox.Show("Thêm môn thi đấu thành công!");
            Close();
    }
}
