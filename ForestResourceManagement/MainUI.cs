using ForestResourceManagement.MixForm;
using ForestResourceManagement.Models;
using ForestResourceManagement.Services;

namespace ForestResourceManagement;

public partial class MainUI : Form
{
    private readonly IHuyenService _huyenService;
    private readonly IXaService _xaService;
    private readonly IInstructionService _instructionService;
    private readonly ILogQueryService _logQueryService;

    private readonly BindingSource _huyenBinding = new();
    private readonly BindingSource _xaBinding = new();
    private readonly BindingSource _logBinding = new();

    private string _username = "(unknown)";

    public MainUI(
        IHuyenService huyenService,
        IXaService xaService,
        IInstructionService instructionService,
        ILogQueryService logQueryService)
    {
        _huyenService = huyenService;
        _xaService = xaService;
        _instructionService = instructionService;
        _logQueryService = logQueryService;

        InitializeComponent();

        DanhSachHuyenDGV.DataSource = _huyenBinding;
        DanhSachXa.DataSource = _xaBinding;
        DanhSachLog.DataSource = _logBinding;
    }

    public void SetCurrentUser(string username)
    {
        _username = username;
        Load += (_, _) =>
        {
            LoadHuyenList();
            LoadLogList();
            LoadInstructionList();
        };
    }

    private void LoadInstructionList()
    {
        var list = _instructionService.List();
        comboBox1.DataSource = null;
        comboBox1.DataSource = list;
        comboBox1.DisplayMember = nameof(InstructionTable.InstructionName);
        comboBox1.ValueMember = nameof(InstructionTable.InstructionId);
        comboBox1.SelectedIndex = -1;
    }

    private void LoadHuyenList()
    {
        var list = _huyenService.List();
        _huyenBinding.DataSource = list;

        DanhSachHuyen.DataSource = null;
        DanhSachHuyen.DataSource = list;
        DanhSachHuyen.DisplayMember = nameof(HuyenTable.TenHuyen);
        DanhSachHuyen.ValueMember = nameof(HuyenTable.HuyenId);
        DanhSachHuyen.SelectedIndex = -1;
    }

    private void LoadLogList()
    {
        _logBinding.DataSource = _logQueryService.Recent();
    }

    private void LoadXaList(int huyenId)
    {
        _xaBinding.DataSource = _xaService.ListByHuyen(huyenId);
    }

    private void ClearXaList()
    {
        _xaBinding.DataSource = Array.Empty<XaTable>();
    }

    private void DanhSachHuyen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DanhSachHuyen.SelectedValue is int selectedHuyenId)
        {
            LoadXaList(selectedHuyenId);
        }
    }

    private void ThemHuyen_Click(object sender, EventArgs e)
    {
        using var form = new HuyenForm();
        if (form.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _huyenService.Create(form.Huyen.TenHuyen, form.Huyen.Info, _username);
            LoadHuyenList();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void SuaHuyen_Click(object sender, EventArgs e)
    {
        if (DanhSachHuyenDGV.SelectedRows.Count == 0) return;
        if (DanhSachHuyenDGV.SelectedRows[0].DataBoundItem is not HuyenTable selected) return;

        var clone = new HuyenTable
        {
            HuyenId = selected.HuyenId,
            TenHuyen = selected.TenHuyen,
            Info = selected.Info,
        };

        using var form = new HuyenForm(clone);
        if (form.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _huyenService.Update(clone, _username);
            LoadHuyenList();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void XoaHuyen_Click(object sender, EventArgs e)
    {
        if (DanhSachHuyenDGV.SelectedRows.Count == 0) return;
        if (DanhSachHuyenDGV.SelectedRows[0].DataBoundItem is not HuyenTable selected) return;
        if (MessageBox.Show("Bạn có chắc chắn muốn xoá huyện này? Toàn bộ xã thuộc huyện sẽ bị xoá theo.",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _huyenService.Delete(selected.HuyenId, _username);
            LoadHuyenList();
            ClearXaList();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ThemXa_Click(object sender, EventArgs e)
    {
        if (DanhSachHuyen.SelectedValue is not int selectedHuyenId)
        {
            MessageBox.Show("Vui lòng chọn huyện trước khi thêm xã.", "Thiếu huyện",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new XaForm();
        if (form.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _xaService.Create(selectedHuyenId, form.Xa.TenXa, form.Xa.Info, _username);
            LoadXaList(selectedHuyenId);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void SuaXa_Click(object sender, EventArgs e)
    {
        if (DanhSachXa.SelectedRows.Count == 0) return;
        if (DanhSachXa.SelectedRows[0].DataBoundItem is not XaTable selected) return;

        var clone = new XaTable
        {
            XaId = selected.XaId,
            TenXa = selected.TenXa,
            Info = selected.Info,
            HuyenId = selected.HuyenId,
        };

        using var form = new XaForm(clone);
        if (form.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _xaService.Update(clone, _username);
            LoadXaList(clone.HuyenId);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void XoaXa_Click(object sender, EventArgs e)
    {
        if (DanhSachXa.SelectedRows.Count == 0) return;
        if (DanhSachXa.SelectedRows[0].DataBoundItem is not XaTable selected) return;
        if (MessageBox.Show("Bạn có chắc chắn muốn xoá xã này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _xaService.Delete(selected.XaId, _username);
            LoadXaList(selected.HuyenId);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void textBox2_TextChanged(object sender, EventArgs e)
    {
        if (DanhSachHuyen.SelectedValue is not int huyenId) return;
        _xaBinding.DataSource = _xaService.Search(huyenId, textBox2.Text);
    }

    private void textBox3_TextChanged(object sender, EventArgs e)
    {
        _huyenBinding.DataSource = _huyenService.Search(textBox3.Text);
    }

    private void button1_Click(object sender, EventArgs e) => LoadLogList();

    private void DanhSachLog_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (DanhSachLog.SelectedRows.Count == 0) return;
        if (DanhSachLog.SelectedRows[0].DataBoundItem is not LogTable selected) return;
        richTextBox1.Text = selected.LogEvent ?? string.Empty;
        richTextBox2.Text = selected.LogType ?? string.Empty;
    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {
        _logBinding.DataSource = _logQueryService.Search(textBox1.Text);
    }

    private void button2_Click(object sender, EventArgs e)
    {
        var name = textBox4.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Tiêu đề hướng dẫn không được để trống.", "Thiếu dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _instructionService.Create(name, richTextBox3.Text, _username);
            textBox4.Clear();
            richTextBox3.Clear();
            LoadInstructionList();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void button3_Click(object sender, EventArgs e)
    {
        if (comboBox1.SelectedValue is not int id) return;
        if (MessageBox.Show("Bạn có chắc chắn muốn xoá hướng dẫn này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _instructionService.Delete(id, _username);
            LoadInstructionList();
            richTextBox4.Clear();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (comboBox1.SelectedValue is not int id)
        {
            richTextBox4.Clear();
            return;
        }

        var item = _instructionService.Get(id);
        richTextBox4.Text = item?.InstructionContent ?? string.Empty;
    }

    private static void ShowError(Exception ex)
    {
        MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
