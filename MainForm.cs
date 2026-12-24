using System.Data;

namespace QLHuyChuong;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    static readonly string[] DanhSachQuocGia = ["Thái Lan", "Indonesia", "Việt Nam", "Philippines", "Singapore", "Malaysia", "Myanmar", "Lào", "Brunei", "Đông Timor", "Campuchia"];

    private void MainForm_Load(object? sender, EventArgs e) => LoadRanking();
    private void mnuNoiDung_Click(object? sender, EventArgs e) => MoForm(new NoiDungForm());
    private void mnuVDV_Click(object? sender, EventArgs e) => MoForm(new VanDongVienForm());
    private void mnuHuyChuong_Click(object? sender, EventArgs e) => MoForm(new HuyChuongForm());

    void MoForm(Form form)
    {
        using (form) form.ShowDialog(this);
        LoadRanking();
    }

    void LoadRanking()
    {
        var medals = Db.Query("""
            SELECT v.QuocGia, h.LoaiHuyChuong
            FROM HuyChuong h JOIN VanDongVien v ON v.MaVDV = h.MaVDV
            """).AsEnumerable().ToList();

        int Count(string country, string type) => medals.Count(r =>
            r.Field<string>("QuocGia") == country && r.Field<string>("LoaiHuyChuong") == type);

        var rows = DanhSachQuocGia
            .Select(q => (Ten: q, V: Count(q, "Vàng"), B: Count(q, "Bạc"), D: Count(q, "Đồng")))
            .OrderByDescending(x => x.V).ThenByDescending(x => x.B).ThenByDescending(x => x.D)
            .ToList();

        var table = new DataTable();
        foreach (var name in new[] { "Hạng", "Quốc gia", "Vàng", "Bạc", "Đồng", "Tổng" })
            table.Columns.Add(name, name == "Quốc gia" ? typeof(string) : typeof(int));

        int rank = 0;
        for (int i = 0; i < rows.Count; i++)
        {
            var x = rows[i];
            // cùng Vàng - Bạc - Đồng thì đồng hạng
            if (i == 0 || (x.V, x.B, x.D) != (rows[i - 1].V, rows[i - 1].B, rows[i - 1].D)) rank = i + 1;
            table.Rows.Add(rank, x.Ten, x.V, x.B, x.D, x.V + x.B + x.D);
        }
        dgv.DataSource = table;
    }
}
