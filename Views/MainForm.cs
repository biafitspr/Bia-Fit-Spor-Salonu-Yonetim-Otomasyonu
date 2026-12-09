using BiaFit.Controllers;
using BiaFit.Helpers;

namespace BiaFit.Views;

public sealed class MainForm : Form
{
    private readonly MainController _controller;
    private readonly Label _statusLabel;
    private readonly Button _testConnectionButton;

    public MainForm(MainController controller)
    {
        _controller = controller;
        Text = "BİA FİT";
        BackColor = Color.FromArgb(12, 12, 24);
        ForeColor = Color.White;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(720, 420);
        Size = new Size(820, 500);

        var titleLabel = new Label
        {
            AutoSize = true,
            Text = "BİA FİT",
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 130, 255),
            Location = new Point(48, 42)
        };

        var subtitleLabel = new Label
        {
            AutoSize = true,
            Text = "Sağlıklı yaşam yönetim platformu",
            Font = new Font("Segoe UI", 12),
            ForeColor = Color.FromArgb(190, 190, 210),
            Location = new Point(53, 98)
        };

        _statusLabel = new Label
        {
            AutoSize = false,
            Text = "Veritabanı bağlantısı test edilmedi.",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 11),
            ForeColor = Color.FromArgb(220, 220, 230),
            BackColor = Color.FromArgb(25, 25, 45),
            Location = new Point(53, 180),
            Size = new Size(690, 54),
            Padding = new Padding(14, 0, 14, 0)
        };

        _testConnectionButton = new Button
        {
            Text = "MySQL Bağlantısını Test Et",
            AutoSize = true,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(105, 50, 165),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Location = new Point(53, 270),
            Padding = new Padding(14, 8, 14, 8)
        };
        _testConnectionButton.FlatAppearance.BorderColor = Color.FromArgb(170, 100, 235);
        _testConnectionButton.Click += TestConnectionButton_Click;

        Controls.AddRange([titleLabel, subtitleLabel, _statusLabel, _testConnectionButton]);
    }

    private async void TestConnectionButton_Click(object? sender, EventArgs e)
    {
        _testConnectionButton.Enabled = false;
        _statusLabel.Text = "MySQL bağlantısı test ediliyor...";
        _statusLabel.ForeColor = Color.FromArgb(255, 220, 120);

        try
        {
            var result = await _controller.TestDatabaseConnectionAsync();
            _statusLabel.Text = result.Message;
            _statusLabel.ForeColor = result.IsConnected
                ? Color.FromArgb(120, 230, 160)
                : Color.FromArgb(255, 130, 130);
        }
        catch (Exception exception)
        {
            UiErrorHandler.ShowError(exception);
            _statusLabel.Text = "Bağlantı testi sırasında hata oluştu.";
            _statusLabel.ForeColor = Color.FromArgb(255, 130, 130);
        }
        finally
        {
            _testConnectionButton.Enabled = true;
        }
    }
}
