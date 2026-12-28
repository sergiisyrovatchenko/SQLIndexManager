using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace SQLIndexManager {

  public sealed partial class ErrorBox : XtraForm {

    private const int MaxTitle = 120;
    private const int MaxDetails = 4000;
    private const int MaxUrl = 8000; // GitHub refuses a longer address

    private static readonly Font DetailsFont = new Font("Consolas", 9.75F);

    // The title of the issue Report issue opens
    private readonly string _title;

    public ErrorBox(Exception error, string where, ServerInfo serverInfo) {
      InitializeComponent();

      // Not in the designer: it would write copies of the files into the resx of the form
      _copy.ImageOptions.SvgImage = Icons.Copy;
      _report.ImageOptions.SvgImage = Icons.GitHub;
      _close.ImageOptions.SvgImage = Icons.Close;

      _title = $"{error.GetType().Name}: {error.Message}";
      _details.Font = DetailsFont;
      _details.Text = Details(error, where, serverInfo);
    }

    // Returns when closed. Always on an STA thread, a new one if need be: the clipboard works on no other
    public static void ShowError(Exception error, string where, ServerInfo serverInfo) {
      void Show() {
        using (ErrorBox form = new ErrorBox(error, where, serverInfo)) {
          if (ActiveForm == null)
            form.StartPosition = FormStartPosition.CenterScreen;
          form.ShowDialog();
        }
      }

      if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA) {
        Show();
        return;
      }

      Thread thread = new Thread(Show) { Name = "error dialog" };
      thread.SetApartmentState(ApartmentState.STA);
      thread.Start();
      thread.Join();
    }

    internal static string Details(Exception error, string where, ServerInfo serverInfo) {
      StringBuilder text = new StringBuilder();
      text.AppendLine($"{AppInfo.Title} {AppInfo.Version} ({(Environment.Is64BitProcess ? "64-bit" : "32-bit")})");
      text.AppendLine($"{RuntimeInformation.OSDescription.Trim()}, {RuntimeInformation.FrameworkDescription.Trim()}");
      text.AppendLine($"Culture {CultureInfo.CurrentCulture.Name}, UI {CultureInfo.CurrentUICulture.Name}");
      if (serverInfo != null)
        text.AppendLine(serverInfo.ToString());
      text.AppendLine($"{DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)} UTC, {where}");
      text.AppendLine();
      text.Append(error);
      return text.ToString();
    }

    private void OnCopyClick(object sender, EventArgs e) {
      try {
        Clipboard.SetText(_details.Text);
        _copy.Text = "Copied";
      }
      catch (ExternalException) {
        _copy.Text = "Clipboard is busy. Try again...";
      }
    }

    // In the default browser
    private void OnReportClick(object sender, EventArgs e) => Dialogs.OpenLink(this, IssueUrl(_title, _details.Text));

    // GitHub's form for a new issue, filled in; the end of the details is cut until the address fits
    internal static string IssueUrl(string title, string details) {
      title = Cut(title.Split('\r', '\n')[0].Trim(), MaxTitle, "...");
      details = details.Replace("\r\n", "\n");

      for (int length = MaxDetails; ; length = length * 3 / 4) {
        string body = $"What were you doing when it happened?\n\n\n```\n{Cut(details, length, "\n...")}\n```\n";
        string url = $"https://github.com/{UpdateCheck.Repository}/issues/new?title={Uri.EscapeDataString(title)}&body={Uri.EscapeDataString(body)}";
        if (url.Length <= MaxUrl || length == 0) return url;
      }
    }

    // Not in the middle of a surrogate pair: Uri refuses a half
    private static string Cut(string text, int length, string ending) {
      if (text.Length <= length) return text;
      if (length > 0 && char.IsHighSurrogate(text[length - 1])) length--;
      return text.Substring(0, length) + ending;
    }

  }

}
