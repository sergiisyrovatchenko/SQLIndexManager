using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using System;
using System.Drawing;
using System.Globalization;
using System.Runtime;
using System.Threading;
using System.Windows.Forms;

namespace SQLIndexManager {

  static class Program {

    [STAThread]
    static void Main() {
      CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
      Thread.CurrentThread.CurrentCulture = culture;
      Thread.CurrentThread.CurrentUICulture = culture;
      CultureInfo.DefaultThreadCurrentCulture = culture;
      CultureInfo.DefaultThreadCurrentUICulture = culture;

      LogFile.Start();
      StartJitProfile();

      Application.ThreadException += Application_ThreadException;
      AppDomain.CurrentDomain.UnhandledException += (s, e) => {
        if (e.ExceptionObject is Exception ex) Dialogs.ShowErrorFrom(ex, "Fatal error, the application has to close");
      };
      Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);

      ApplyLook();

      SplashScreenManager.ShowForm(typeof(SplashScreenBox));
      var mainBox = new MainBox();
      SplashScreenManager.CloseForm();

      UpdateCheck.Start();

      Application.Run(mainBox);
    }

    internal static void ApplyLook() {
      XtraMessageBox.SmartTextWrap = true;
      UserLookAndFeel.Default.SetSkinStyle(SkinStyle.Office2016Colorful);
      WindowsFormsSettings.FontBehavior = WindowsFormsFontBehavior.UseSegoeUI;
      WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9F);
    }

    private static void StartJitProfile() {
      try {
        ProfileOptimization.SetProfileRoot(AppInfo.DataFolder);
        ProfileOptimization.StartProfile(AppInfo.JitProfileName);
      }
      catch { }
    }

    private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e) {
      Dialogs.ShowErrorFrom(e.Exception, "UI thread");
    }

  }

}
