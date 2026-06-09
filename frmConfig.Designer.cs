namespace SINVOICE
{
    partial class frmConfig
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConfig));
            this.lblCreateARInvoice = new System.Windows.Forms.Label();
            this.tsCreateARInvoice = new DevExpress.XtraEditors.ToggleSwitch();
            this.tsCreateARCreditMemo = new DevExpress.XtraEditors.ToggleSwitch();
            this.lblCreateARCreditMemo = new System.Windows.Forms.Label();
            this.tsCancelARCreditMemo = new DevExpress.XtraEditors.ToggleSwitch();
            this.lblCancelARCreditMemo = new System.Windows.Forms.Label();
            this.tsCancelARInvoice = new DevExpress.XtraEditors.ToggleSwitch();
            this.lblCancelARInvoice = new System.Windows.Forms.Label();
            this.lblSyncTime = new System.Windows.Forms.Label();
            this.txtSyncTime = new DevExpress.XtraEditors.TextEdit();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnExit = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.tsIssueBackDate = new DevExpress.XtraEditors.ToggleSwitch();
            this.label2 = new System.Windows.Forms.Label();
            this.grpAuto = new DevExpress.XtraEditors.GroupControl();
            this.grpConfig = new DevExpress.XtraEditors.GroupControl();
            this.tsPDFDownload = new DevExpress.XtraEditors.ToggleSwitch();
            this.label5 = new System.Windows.Forms.Label();
            this.tsDarkMode = new DevExpress.XtraEditors.ToggleSwitch();
            this.label4 = new System.Windows.Forms.Label();
            this.tsSplitDiscount = new DevExpress.XtraEditors.ToggleSwitch();
            this.label3 = new System.Windows.Forms.Label();
            this.grpAdminFunction = new DevExpress.XtraEditors.GroupControl();
            this.ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.barStaticVersion = new DevExpress.XtraBars.BarStaticItem();
            this.ribbonStatusBar1 = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.ribbonPage2 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ((System.ComponentModel.ISupportInitialize)(this.tsCreateARInvoice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsCreateARCreditMemo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsCancelARCreditMemo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsCancelARInvoice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSyncTime.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsIssueBackDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAuto)).BeginInit();
            this.grpAuto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpConfig)).BeginInit();
            this.grpConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tsPDFDownload.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsDarkMode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsSplitDiscount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAdminFunction)).BeginInit();
            this.grpAdminFunction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCreateARInvoice
            // 
            this.lblCreateARInvoice.AutoSize = true;
            this.lblCreateARInvoice.Location = new System.Drawing.Point(14, 42);
            this.lblCreateARInvoice.Name = "lblCreateARInvoice";
            this.lblCreateARInvoice.Size = new System.Drawing.Size(117, 13);
            this.lblCreateARInvoice.TabIndex = 0;
            this.lblCreateARInvoice.Text = "Tự động lập hóa đơn";
            // 
            // tsCreateARInvoice
            // 
            this.tsCreateARInvoice.Location = new System.Drawing.Point(219, 39);
            this.tsCreateARInvoice.Name = "tsCreateARInvoice";
            this.tsCreateARInvoice.Properties.OffText = "Off";
            this.tsCreateARInvoice.Properties.OnText = "On";
            this.tsCreateARInvoice.Size = new System.Drawing.Size(95, 19);
            this.tsCreateARInvoice.TabIndex = 1;
            // 
            // tsCreateARCreditMemo
            // 
            this.tsCreateARCreditMemo.Location = new System.Drawing.Point(219, 64);
            this.tsCreateARCreditMemo.Name = "tsCreateARCreditMemo";
            this.tsCreateARCreditMemo.Properties.OffText = "Off";
            this.tsCreateARCreditMemo.Properties.OnText = "On";
            this.tsCreateARCreditMemo.Size = new System.Drawing.Size(95, 19);
            this.tsCreateARCreditMemo.TabIndex = 3;
            // 
            // lblCreateARCreditMemo
            // 
            this.lblCreateARCreditMemo.AutoSize = true;
            this.lblCreateARCreditMemo.Location = new System.Drawing.Point(14, 67);
            this.lblCreateARCreditMemo.Name = "lblCreateARCreditMemo";
            this.lblCreateARCreditMemo.Size = new System.Drawing.Size(175, 13);
            this.lblCreateARCreditMemo.TabIndex = 2;
            this.lblCreateARCreditMemo.Text = "Tự động lập hóa đơn điều chỉnh";
            // 
            // tsCancelARCreditMemo
            // 
            this.tsCancelARCreditMemo.Location = new System.Drawing.Point(219, 114);
            this.tsCancelARCreditMemo.Name = "tsCancelARCreditMemo";
            this.tsCancelARCreditMemo.Properties.OffText = "Off";
            this.tsCancelARCreditMemo.Properties.OnText = "On";
            this.tsCancelARCreditMemo.Size = new System.Drawing.Size(95, 19);
            this.tsCancelARCreditMemo.TabIndex = 7;
            // 
            // lblCancelARCreditMemo
            // 
            this.lblCancelARCreditMemo.AutoSize = true;
            this.lblCancelARCreditMemo.Location = new System.Drawing.Point(14, 117);
            this.lblCancelARCreditMemo.Name = "lblCancelARCreditMemo";
            this.lblCancelARCreditMemo.Size = new System.Drawing.Size(178, 13);
            this.lblCancelARCreditMemo.TabIndex = 6;
            this.lblCancelARCreditMemo.Text = "Tự động hủy hóa đơn điều chỉnh";
            // 
            // tsCancelARInvoice
            // 
            this.tsCancelARInvoice.Location = new System.Drawing.Point(219, 89);
            this.tsCancelARInvoice.Name = "tsCancelARInvoice";
            this.tsCancelARInvoice.Properties.OffText = "Off";
            this.tsCancelARInvoice.Properties.OnText = "On";
            this.tsCancelARInvoice.Size = new System.Drawing.Size(95, 19);
            this.tsCancelARInvoice.TabIndex = 5;
            // 
            // lblCancelARInvoice
            // 
            this.lblCancelARInvoice.AutoSize = true;
            this.lblCancelARInvoice.Location = new System.Drawing.Point(14, 92);
            this.lblCancelARInvoice.Name = "lblCancelARInvoice";
            this.lblCancelARInvoice.Size = new System.Drawing.Size(120, 13);
            this.lblCancelARInvoice.TabIndex = 4;
            this.lblCancelARInvoice.Text = "Tự động hủy hóa đơn";
            // 
            // lblSyncTime
            // 
            this.lblSyncTime.AutoSize = true;
            this.lblSyncTime.Location = new System.Drawing.Point(14, 142);
            this.lblSyncTime.Name = "lblSyncTime";
            this.lblSyncTime.Size = new System.Drawing.Size(104, 13);
            this.lblSyncTime.TabIndex = 8;
            this.lblSyncTime.Text = "Thời gian đồng bộ";
            // 
            // txtSyncTime
            // 
            this.txtSyncTime.EditValue = "1";
            this.txtSyncTime.Location = new System.Drawing.Point(219, 139);
            this.txtSyncTime.Name = "txtSyncTime";
            this.txtSyncTime.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtSyncTime.Properties.Mask.ShowPlaceHolders = false;
            this.txtSyncTime.Size = new System.Drawing.Size(38, 20);
            this.txtSyncTime.TabIndex = 9;
            // 
            // btnSave
            // 
            this.btnSave.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnSave.ImageOptions.SvgImage")));
            this.btnSave.Location = new System.Drawing.Point(12, 412);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 35);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExit
            // 
            this.btnExit.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnExit.ImageOptions.SvgImage")));
            this.btnExit.Location = new System.Drawing.Point(246, 412);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(90, 35);
            this.btnExit.TabIndex = 11;
            this.btnExit.Text = "Thoát";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(263, 142);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "(phút)";
            // 
            // tsIssueBackDate
            // 
            this.tsIssueBackDate.Location = new System.Drawing.Point(219, 55);
            this.tsIssueBackDate.Name = "tsIssueBackDate";
            this.tsIssueBackDate.Properties.OffText = "Off";
            this.tsIssueBackDate.Properties.OnText = "On";
            this.tsIssueBackDate.Size = new System.Drawing.Size(95, 19);
            this.tsIssueBackDate.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Cho phép lùi ngày";
            // 
            // grpAuto
            // 
            this.grpAuto.Controls.Add(this.lblCreateARCreditMemo);
            this.grpAuto.Controls.Add(this.lblCreateARInvoice);
            this.grpAuto.Controls.Add(this.tsCreateARInvoice);
            this.grpAuto.Controls.Add(this.label1);
            this.grpAuto.Controls.Add(this.tsCreateARCreditMemo);
            this.grpAuto.Controls.Add(this.lblCancelARInvoice);
            this.grpAuto.Controls.Add(this.txtSyncTime);
            this.grpAuto.Controls.Add(this.lblSyncTime);
            this.grpAuto.Controls.Add(this.tsCancelARInvoice);
            this.grpAuto.Controls.Add(this.lblCancelARCreditMemo);
            this.grpAuto.Controls.Add(this.tsCancelARCreditMemo);
            this.grpAuto.Location = new System.Drawing.Point(12, 49);
            this.grpAuto.Name = "grpAuto";
            this.grpAuto.Size = new System.Drawing.Size(324, 175);
            this.grpAuto.TabIndex = 15;
            this.grpAuto.Text = "Schedule";
            // 
            // grpConfig
            // 
            this.grpConfig.Controls.Add(this.tsPDFDownload);
            this.grpConfig.Controls.Add(this.label5);
            this.grpConfig.Controls.Add(this.tsDarkMode);
            this.grpConfig.Controls.Add(this.label4);
            this.grpConfig.Location = new System.Drawing.Point(12, 324);
            this.grpConfig.Name = "grpConfig";
            this.grpConfig.Size = new System.Drawing.Size(324, 82);
            this.grpConfig.TabIndex = 16;
            this.grpConfig.Text = "Config";
            // 
            // tsPDFDownload
            // 
            this.tsPDFDownload.Location = new System.Drawing.Point(219, 26);
            this.tsPDFDownload.Name = "tsPDFDownload";
            this.tsPDFDownload.Properties.OffText = "Off";
            this.tsPDFDownload.Properties.OnText = "On";
            this.tsPDFDownload.Size = new System.Drawing.Size(95, 19);
            this.tsPDFDownload.TabIndex = 20;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 29);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 13);
            this.label5.TabIndex = 19;
            this.label5.Text = "Tự động tải PDF";
            // 
            // tsDarkMode
            // 
            this.tsDarkMode.Location = new System.Drawing.Point(219, 51);
            this.tsDarkMode.Name = "tsDarkMode";
            this.tsDarkMode.Properties.OffText = "Off";
            this.tsDarkMode.Properties.OnText = "On";
            this.tsDarkMode.Size = new System.Drawing.Size(95, 19);
            this.tsDarkMode.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "Giao diện tối";
            // 
            // tsSplitDiscount
            // 
            this.tsSplitDiscount.Location = new System.Drawing.Point(219, 30);
            this.tsSplitDiscount.Name = "tsSplitDiscount";
            this.tsSplitDiscount.Properties.OffText = "Off";
            this.tsSplitDiscount.Properties.OnText = "On";
            this.tsSplitDiscount.Size = new System.Drawing.Size(95, 19);
            this.tsSplitDiscount.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 33);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "Ưu tiên Tách Chiết Khấu";
            // 
            // grpAdminFunction
            // 
            this.grpAdminFunction.Controls.Add(this.tsSplitDiscount);
            this.grpAdminFunction.Controls.Add(this.label3);
            this.grpAdminFunction.Controls.Add(this.tsIssueBackDate);
            this.grpAdminFunction.Controls.Add(this.label2);
            this.grpAdminFunction.Location = new System.Drawing.Point(12, 230);
            this.grpAdminFunction.Name = "grpAdminFunction";
            this.grpAdminFunction.Size = new System.Drawing.Size(324, 88);
            this.grpAdminFunction.TabIndex = 17;
            this.grpAdminFunction.Text = "Function";
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ColorScheme = DevExpress.XtraBars.Ribbon.RibbonControlColorScheme.Blue;
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl1.ExpandCollapseItem,
            this.ribbonControl1.SearchEditItem,
            this.barStaticVersion});
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.MaxItemId = 2;
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl1.ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl1.ShowExpandCollapseButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl1.ShowMoreCommandsButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl1.ShowPageHeadersInFormCaption = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl1.ShowPageHeadersMode = DevExpress.XtraBars.Ribbon.ShowPageHeadersMode.Hide;
            this.ribbonControl1.ShowQatLocationSelector = false;
            this.ribbonControl1.Size = new System.Drawing.Size(348, 36);
            this.ribbonControl1.StatusBar = this.ribbonStatusBar1;
            // 
            // barStaticVersion
            // 
            this.barStaticVersion.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barStaticVersion.Caption = "barStaticVersion";
            this.barStaticVersion.Id = 1;
            this.barStaticVersion.Name = "barStaticVersion";
            // 
            // ribbonStatusBar1
            // 
            this.ribbonStatusBar1.ItemLinks.Add(this.barStaticVersion);
            this.ribbonStatusBar1.Location = new System.Drawing.Point(0, 460);
            this.ribbonStatusBar1.Name = "ribbonStatusBar1";
            this.ribbonStatusBar1.Ribbon = this.ribbonControl1;
            this.ribbonStatusBar1.Size = new System.Drawing.Size(348, 22);
            // 
            // ribbonPage2
            // 
            this.ribbonPage2.Name = "ribbonPage2";
            this.ribbonPage2.Text = "ribbonPage2";
            // 
            // frmConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(348, 482);
            this.Controls.Add(this.grpAdminFunction);
            this.Controls.Add(this.grpConfig);
            this.Controls.Add(this.grpAuto);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.ribbonStatusBar1);
            this.Controls.Add(this.ribbonControl1);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.None;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.IconOptions.Icon = ((System.Drawing.Icon)(resources.GetObject("frmConfig.IconOptions.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConfig";
            this.Ribbon = this.ribbonControl1;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.StatusBar = this.ribbonStatusBar1;
            this.Text = "Cấu hình";
            this.Load += new System.EventHandler(this.frmConfig_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tsCreateARInvoice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsCreateARCreditMemo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsCancelARCreditMemo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsCancelARInvoice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSyncTime.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsIssueBackDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAuto)).EndInit();
            this.grpAuto.ResumeLayout(false);
            this.grpAuto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpConfig)).EndInit();
            this.grpConfig.ResumeLayout(false);
            this.grpConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tsPDFDownload.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsDarkMode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsSplitDiscount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAdminFunction)).EndInit();
            this.grpAdminFunction.ResumeLayout(false);
            this.grpAdminFunction.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCreateARInvoice;
        private DevExpress.XtraEditors.ToggleSwitch tsCreateARInvoice;
        private DevExpress.XtraEditors.ToggleSwitch tsCreateARCreditMemo;
        private System.Windows.Forms.Label lblCreateARCreditMemo;
        private DevExpress.XtraEditors.ToggleSwitch tsCancelARCreditMemo;
        private System.Windows.Forms.Label lblCancelARCreditMemo;
        private DevExpress.XtraEditors.ToggleSwitch tsCancelARInvoice;
        private System.Windows.Forms.Label lblCancelARInvoice;
        private System.Windows.Forms.Label lblSyncTime;
        private DevExpress.XtraEditors.TextEdit txtSyncTime;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnExit;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.ToggleSwitch tsIssueBackDate;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.GroupControl grpAuto;
        private DevExpress.XtraEditors.GroupControl grpConfig;
        private DevExpress.XtraEditors.ToggleSwitch tsSplitDiscount;
        private System.Windows.Forms.Label label3;
        private DevExpress.XtraEditors.ToggleSwitch tsDarkMode;
        private System.Windows.Forms.Label label4;
        private DevExpress.XtraEditors.ToggleSwitch tsPDFDownload;
        private System.Windows.Forms.Label label5;
        private DevExpress.XtraEditors.GroupControl grpAdminFunction;
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage2;
        private DevExpress.XtraBars.BarStaticItem barStaticVersion;
    }
}