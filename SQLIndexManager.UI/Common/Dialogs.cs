using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SQLIndexManager {

  public static class Dialogs {

    public static void ShowErrorFrom(Exception e, string message = "Error", ServerInfo serverInfo = null) {
      Output.Add($"{message}: {e.Source}", e.Message);
      try {
        ErrorBox.ShowError(e, message, serverInfo);
      }
      catch (Exception failed) { // Even that dialog can fail: DevExpress assemblies missing, out of memory
        Output.Add("Failed to show error", failed.Message);
        MessageBox.Show(e.ToString(), AppInfo.Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    // Before every recent connection is forgotten
    public static readonly string ForgetHosts = $"Remove all recent connections?{Environment.NewLine}(Passwords remembered for them are removed too.)";

    // A question with two answers, the second is the default; true: the first
    public static bool Ask(IWin32Window owner, string text, string yes, string no) {
      XtraMessageBoxArgs args = new XtraMessageBoxArgs {
        Owner = owner,
        Caption = AppInfo.Title,
        Text = text,
        Icon = SystemIcons.Question,
        Buttons = new[] { DialogResult.Yes, DialogResult.No },
        DefaultButtonIndex = 1
      };
      args.Showing += (s, e) => {
        e.Buttons[DialogResult.Yes].Text = yes;
        e.Buttons[DialogResult.No].Text = no;
      };
      return XtraMessageBox.Show(args) == DialogResult.Yes;
    }

    // Nothing to copy (an empty cell): the clipboard stays as it is. Another program may hold it
    public static void Copy(IWin32Window owner, string text) {
      if (string.IsNullOrEmpty(text)) return;

      try {
        Clipboard.SetText(text);
      }
      catch (ExternalException ex) {
        XtraMessageBox.Show(owner, ex.Message, "Copy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    // Esc and Enter in a dialog; true: it closes
    public static bool CloseByKey(Form dialog, Keys key, bool canAccept) {
      if (key == Keys.Escape)
        dialog.DialogResult = DialogResult.Cancel;
      else if (key == Keys.Enter && canAccept)
        dialog.DialogResult = DialogResult.OK;
      else
        return false;
      return true;
    }

    // The tests open no browser
    internal static Action<string> Start = url => {
      using (Process.Start(url)) { }
    };

    // A web page in the default browser; none set: said in a message, not as an error of the application
    public static void OpenLink(IWin32Window owner, string url) {
      try {
        Start(url);
      }
      catch (Win32Exception ex) {
        XtraMessageBox.Show(owner, ex.Message + Environment.NewLine + url, "Open link", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

  }

}
