using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Interfaces;
using Aktar.Win.Ui;

namespace Aktar.Win.Forms;

public class LoginForm : BaseForm
{
    private readonly IAuthService _auth;
    private readonly TextEdit _userName;
    private readonly TextEdit _password;
    private readonly SimpleButton _loginButton;

    public LoginForm(IAuthService auth)
    {
        _auth = auth;

        Text = "Aktar Otomasyonu — Giriş";
        ClientSize = new Size(440, 330);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            Padding = new Padding(36, 24, 36, 24)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var title = new Label
        {
            Text = "Aktar Otomasyonu",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = Color.FromArgb(46, 125, 50),
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };
        table.Controls.Add(title, 0, 0);
        table.SetColumnSpan(title, 2);

        var subtitle = new Label
        {
            Text = "Baharat, bitki çayı ve doğal ürün dükkânı yönetimi",
            ForeColor = Color.DimGray,
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };
        table.Controls.Add(subtitle, 0, 1);
        table.SetColumnSpan(subtitle, 2);

        _userName = UiHelper.Text("admin");
        _password = UiHelper.Text("1234", password: true);

        table.Controls.Add(UiHelper.Label("Kullanıcı adı"), 0, 2);
        table.Controls.Add(_userName, 1, 2);
        table.Controls.Add(UiHelper.Label("Parola"), 0, 3);
        table.Controls.Add(_password, 1, 3);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
        _loginButton = UiHelper.Button("Giriş", async (_, _) => await LoginAsync(), 130);
        var exitButton = UiHelper.Button("Çıkış", (_, _) => Close(), 90);
        buttons.Controls.Add(_loginButton);
        buttons.Controls.Add(exitButton);
        table.Controls.Add(buttons, 1, 4);

        var hint = new Label
        {
            Text = "Varsayılan giriş: admin / 1234   •   Kasiyer: kasiyer / 1234",
            ForeColor = Color.Gray,
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };
        table.Controls.Add(hint, 0, 5);
        table.SetColumnSpan(hint, 2);

        Controls.Add(table);

        _password.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
                await LoginAsync();
        };
    }

    private async Task LoginAsync()
    {
        _loginButton.Enabled = false;
        try
        {
            var employee = await _auth.LoginAsync(_userName.Text, _password.Text);
            AppServices.CurrentEmployee = employee;

            Hide();
            var main = AppServices.Get<MainForm>();
            main.ShowDialog();
            Close();
        }
        catch (Exception exception)
        {
            UiHelper.Error(this, exception);
            _loginButton.Enabled = true;
        }
    }
}
