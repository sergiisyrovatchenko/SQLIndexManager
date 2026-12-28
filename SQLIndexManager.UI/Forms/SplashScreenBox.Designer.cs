namespace SQLIndexManager
{
    partial class SplashScreenBox
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._icon = new DevExpress.XtraEditors.PictureEdit();
            this._version = new DevExpress.XtraEditors.LabelControl();
            this._name = new DevExpress.XtraEditors.LabelControl();
            this._copyright = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this._icon.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // _icon
            // 
            this._icon.EditValue = global::SQLIndexManager.Properties.Resources.icon;
            this._icon.Location = new System.Drawing.Point(12, 12);
            this._icon.Name = "_icon";
            this._icon.Properties.AllowFocused = false;
            this._icon.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this._icon.Properties.Appearance.Options.UseBackColor = true;
            this._icon.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._icon.Properties.ShowMenu = false;
            this._icon.Size = new System.Drawing.Size(374, 141);
            this._icon.TabIndex = 9;
            // 
            // _version
            // 
            this._version.Location = new System.Drawing.Point(251, 144);
            this._version.Name = "_version";
            this._version.Size = new System.Drawing.Size(35, 13);
            this._version.TabIndex = 15;
            this._version.Text = "Version";
            // 
            // _name
            // 
            this._name.Appearance.Font = new System.Drawing.Font("Segoe UI", 12.5F);
            this._name.Appearance.Options.UseFont = true;
            this._name.Appearance.Options.UseTextOptions = true;
            this._name.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this._name.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this._name.Location = new System.Drawing.Point(12, 152);
            this._name.Name = "_name";
            this._name.Size = new System.Drawing.Size(374, 29);
            this._name.TabIndex = 13;
            this._name.Text = "ProductName";
            // 
            // _copyright
            // 
            this._copyright.Appearance.Options.UseTextOptions = true;
            this._copyright.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this._copyright.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this._copyright.Location = new System.Drawing.Point(12, 187);
            this._copyright.Name = "_copyright";
            this._copyright.Size = new System.Drawing.Size(374, 13);
            this._copyright.TabIndex = 18;
            this._copyright.Text = "Copyright";
            // 
            // SplashScreenBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(401, 224);
            this.Controls.Add(this._copyright);
            this.Controls.Add(this._version);
            this.Controls.Add(this._name);
            this.Controls.Add(this._icon);
            this.Name = "SplashScreenBox";
            this.ShowIcon = false;
            ((System.ComponentModel.ISupportInitialize)(this._icon.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.PictureEdit _icon;
        private DevExpress.XtraEditors.LabelControl _version;
        private DevExpress.XtraEditors.LabelControl _name;
        private DevExpress.XtraEditors.LabelControl _copyright;
    }
}
