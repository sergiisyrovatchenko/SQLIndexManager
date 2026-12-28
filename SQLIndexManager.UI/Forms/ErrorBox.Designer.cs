namespace SQLIndexManager
{
    partial class ErrorBox
    {
        // Required designer variable.
        private System.ComponentModel.IContainer components = null;

        // Clean up any resources being used.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // Required method for Designer support - do not modify the contents of this method with the code editor.
        private void InitializeComponent()
        {
            this._details = new DevExpress.XtraEditors.MemoEdit();
            this._footer = new DevExpress.XtraEditors.PanelControl();
            this._copy = new DevExpress.XtraEditors.SimpleButton();
            this._report = new DevExpress.XtraEditors.SimpleButton();
            this._close = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this._details.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._footer)).BeginInit();
            this._footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // _details
            // 
            this._details.Dock = System.Windows.Forms.DockStyle.Fill;
            this._details.Location = new System.Drawing.Point(12, 12);
            this._details.Name = "_details";
            this._details.Properties.ReadOnly = true;
            this._details.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this._details.Properties.WordWrap = false;
            this._details.Size = new System.Drawing.Size(616, 352);
            this._details.TabIndex = 1;
            // 
            // _footer
            // 
            this._footer.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._footer.Controls.Add(this._copy);
            this._footer.Controls.Add(this._report);
            this._footer.Controls.Add(this._close);
            this._footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footer.Location = new System.Drawing.Point(12, 364);
            this._footer.Name = "_footer";
            this._footer.Size = new System.Drawing.Size(616, 44);
            this._footer.TabIndex = 2;
            // 
            // _copy
            // 
            this._copy.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this._copy.Location = new System.Drawing.Point(0, 14);
            this._copy.Name = "_copy";
            this._copy.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this._copy.Size = new System.Drawing.Size(136, 26);
            this._copy.TabIndex = 0;
            this._copy.Text = "&Copy details";
            this._copy.Click += new System.EventHandler(this.OnCopyClick);
            // 
            // _report
            // 
            this._report.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this._report.Location = new System.Drawing.Point(142, 15);
            this._report.Name = "_report";
            this._report.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this._report.Size = new System.Drawing.Size(130, 26);
            this._report.TabIndex = 1;
            this._report.Text = "&Report issue";
            this._report.Click += new System.EventHandler(this.OnReportClick);
            // 
            // _close
            // 
            this._close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._close.DialogResult = System.Windows.Forms.DialogResult.OK;
            this._close.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this._close.Location = new System.Drawing.Point(513, 15);
            this._close.Name = "_close";
            this._close.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this._close.Size = new System.Drawing.Size(100, 26);
            this._close.TabIndex = 2;
            this._close.Text = "Close";
            // 
            // ErrorBox
            // 
            this.AcceptButton = this._close;
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._close;
            this.ClientSize = new System.Drawing.Size(640, 420);
            this.Controls.Add(this._details);
            this.Controls.Add(this._footer);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.None;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.IconOptions.Icon = global::SQLIndexManager.Properties.Resources.AppIcon;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ErrorBox";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Error";
            ((System.ComponentModel.ISupportInitialize)(this._details.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._footer)).EndInit();
            this._footer.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private DevExpress.XtraEditors.MemoEdit _details;
        private DevExpress.XtraEditors.PanelControl _footer;
        private DevExpress.XtraEditors.SimpleButton _copy;
        private DevExpress.XtraEditors.SimpleButton _report;
        private DevExpress.XtraEditors.SimpleButton _close;
    }
}
