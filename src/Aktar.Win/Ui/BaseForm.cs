using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Aktar.Win.Ui;

public class BaseForm : XtraForm
{
    protected BaseForm()
    {
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Icon = SystemIcons.Application;
    }

    /// <summary>İşlemi çalıştırır, beklenen hataları Türkçe mesajla gösterir.</summary>
    protected async void Run(Func<Task> action)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            await action();
        }
        catch (Exception exception)
        {
            UiHelper.Error(this, exception);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    protected void Status(string text) => Text = $"Aktar Otomasyonu — {text}";
}
