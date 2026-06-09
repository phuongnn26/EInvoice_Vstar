namespace SINVOICE
{
    partial class frmConfigConnect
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConfigConnect));
            this.txtLicenseServer = new DevExpress.XtraEditors.TextEdit();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.txtPassword = new DevExpress.XtraEditors.TextEdit();
            this.txtUsername = new DevExpress.XtraEditors.TextEdit();
            this.cbbServerType = new DevExpress.XtraEditors.ComboBoxEdit();
            this.txtServerIP = new DevExpress.XtraEditors.TextEdit();
            this.txtServerNode = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLicenseServer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUsername.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbServerType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtServerIP.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtServerNode.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // txtLicenseServer
            // 
            this.txtLicenseServer.Location = new System.Drawing.Point(210, 83);
            this.txtLicenseServer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtLicenseServer.Name = "txtLicenseServer";
            this.txtLicenseServer.Properties.NullText = "LicenseServer";
            this.txtLicenseServer.Size = new System.Drawing.Size(192, 20);
            this.txtLicenseServer.TabIndex = 1;
            this.txtLicenseServer.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnSave.ImageOptions.SvgImage")));
            this.btnSave.Location = new System.Drawing.Point(291, 35);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(111, 44);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save Config";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(10, 59);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Properties.NullText = "Password";
            this.txtPassword.Properties.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(274, 20);
            this.txtPassword.TabIndex = 3;
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(10, 35);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Properties.NullText = "Username";
            this.txtUsername.Size = new System.Drawing.Size(274, 20);
            this.txtUsername.TabIndex = 2;
            // 
            // cbbServerType
            // 
            this.cbbServerType.Location = new System.Drawing.Point(290, 11);
            this.cbbServerType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbbServerType.Name = "cbbServerType";
            this.cbbServerType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbServerType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cbbServerType.Size = new System.Drawing.Size(112, 20);
            this.cbbServerType.TabIndex = 5;
            // 
            // txtServerIP
            // 
            this.txtServerIP.Location = new System.Drawing.Point(10, 83);
            this.txtServerIP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtServerIP.Name = "txtServerIP";
            this.txtServerIP.Properties.NullText = "Server IP";
            this.txtServerIP.Size = new System.Drawing.Size(178, 20);
            this.txtServerIP.TabIndex = 0;
            this.txtServerIP.Visible = false;
            this.txtServerIP.EditValueChanged += new System.EventHandler(this.txtServerIP_EditValueChanged);
            // 
            // txtServerNode
            // 
            this.txtServerNode.EditValue = "Server Node";
            this.txtServerNode.Location = new System.Drawing.Point(10, 11);
            this.txtServerNode.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtServerNode.Name = "txtServerNode";
            this.txtServerNode.Properties.NullText = "Server IP";
            this.txtServerNode.Size = new System.Drawing.Size(274, 20);
            this.txtServerNode.TabIndex = 0;
            // 
            // frmConfigConnect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(414, 95);
            this.Controls.Add(this.cbbServerType);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtLicenseServer);
            this.Controls.Add(this.txtServerNode);
            this.Controls.Add(this.txtServerIP);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.IconOptions.Icon = ((System.Drawing.Icon)(resources.GetObject("frmConfigConnect.IconOptions.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConfigConnect";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Config Connection";
            this.Load += new System.EventHandler(this.frmConfigConnect_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtLicenseServer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUsername.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbServerType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtServerIP.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtServerNode.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraEditors.TextEdit txtLicenseServer;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.TextEdit txtUsername;
        private DevExpress.XtraEditors.ComboBoxEdit cbbServerType;
        private DevExpress.XtraEditors.TextEdit txtServerIP;
        private DevExpress.XtraEditors.TextEdit txtServerNode;
    }
}