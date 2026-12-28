using System;
using System.Drawing;
using DevExpress.XtraSplashScreen;

namespace SQLIndexManager {

  public partial class SplashScreenBox : SplashScreen {

    public SplashScreenBox() {
      InitializeComponent();

      _name.Text = AppInfo.Title;
      _version.Text = AppInfo.Version;
      _copyright.Text = $"\u00A9 {AppInfo.Copyright}";
    }

    protected override void OnLoad(EventArgs e) {
      base.OnLoad(e);
      int right = _name.Left + (_name.Width + _name.CalcBestSize().Width) / 2;
      _version.Location = new Point(right, _name.Top - _version.Height / 2);
    }

  }

}
