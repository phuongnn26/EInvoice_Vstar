namespace SINVOICE
{
    partial class frmPreviewInvoice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPreviewInvoice));
            this.gcPreview = new DevExpress.XtraGrid.GridControl();
            this.gvPreview = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.lblTitleVN = new System.Windows.Forms.Label();
            this.lblForm = new System.Windows.Forms.Label();
            this.lblSerial = new System.Windows.Forms.Label();
            this.lblNo = new System.Windows.Forms.Label();
            this.lblSO = new System.Windows.Forms.Label();
            this.lblAR = new System.Windows.Forms.Label();
            this.lblSeller = new System.Windows.Forms.Label();
            this.lblSellerTaxCode = new System.Windows.Forms.Label();
            this.lblSellerAddress = new System.Windows.Forms.Label();
            this.lblSellerTel = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblCustomerCompanyName = new System.Windows.Forms.Label();
            this.lblCustomerTaxCode = new System.Windows.Forms.Label();
            this.lblCustomerAddress = new System.Windows.Forms.Label();
            this.lblPaymentMode = new System.Windows.Forms.Label();
            this.lblCustomerTel = new System.Windows.Forms.Label();
            this.lblPO = new System.Windows.Forms.Label();
            this.lblFormVal = new System.Windows.Forms.Label();
            this.lblSerialVal = new System.Windows.Forms.Label();
            this.lblSOVal = new System.Windows.Forms.Label();
            this.lblARVal = new System.Windows.Forms.Label();
            this.lblSellerVal = new System.Windows.Forms.Label();
            this.lblSellerTaxCodeVal = new System.Windows.Forms.Label();
            this.lblSellerAddressVal = new System.Windows.Forms.Label();
            this.lblSellerTelVal = new System.Windows.Forms.Label();
            this.lblCustomerVal = new System.Windows.Forms.Label();
            this.lblCustomerCompanyNameVal = new System.Windows.Forms.Label();
            this.lblCustomerTaxCodeVal = new System.Windows.Forms.Label();
            this.lblCustomerTelVal = new System.Windows.Forms.Label();
            this.lblCustomerAddressVal = new System.Windows.Forms.Label();
            this.lblPaymentModeVal = new System.Windows.Forms.Label();
            this.lblPOVal = new System.Windows.Forms.Label();
            this.tsSplitInvoice = new DevExpress.XtraEditors.ToggleSwitch();
            this.btnGetTxt = new DevExpress.XtraEditors.SimpleButton();
            this.btnGetJson = new DevExpress.XtraEditors.SimpleButton();
            this.lblComments = new System.Windows.Forms.Label();
            this.lblCommentsValue = new System.Windows.Forms.Label();
            this.lblCurDateVal = new System.Windows.Forms.Label();
            this.lblCurrentDate = new System.Windows.Forms.Label();
            this.lblDateVal = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.barStaticVersion = new DevExpress.XtraBars.BarStaticItem();
            this.ribbonStatusBar1 = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.ribbonPage2 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.lblTitleEN = new System.Windows.Forms.Label();
            this.txtCurrVAT8 = new System.Windows.Forms.TextBox();
            this.txtTax8Val = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCurrWoVAT = new System.Windows.Forms.TextBox();
            this.txtCurrVAT10 = new System.Windows.Forms.TextBox();
            this.txtCurrVAT5 = new System.Windows.Forms.TextBox();
            this.txtCurrVAT0 = new System.Windows.Forms.TextBox();
            this.txtCurrTotal = new System.Windows.Forms.TextBox();
            this.txtTotalVal = new System.Windows.Forms.TextBox();
            this.txtTotalWoVal = new System.Windows.Forms.TextBox();
            this.txtTax10Val = new System.Windows.Forms.TextBox();
            this.txtTax5Val = new System.Windows.Forms.TextBox();
            this.txtTax0Val = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tblTotal = new System.Windows.Forms.Label();
            this.lblAmtWords = new System.Windows.Forms.Label();
            this.lblTax10 = new System.Windows.Forms.Label();
            this.lblTax5 = new System.Windows.Forms.Label();
            this.lblTax0 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gcPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsSplitInvoice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            this.SuspendLayout();
            // 
            // gcPreview
            // 
            this.gcPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gcPreview.Location = new System.Drawing.Point(15, 339);
            this.gcPreview.LookAndFeel.SkinName = "Office 2019 Colorful";
            this.gcPreview.LookAndFeel.UseDefaultLookAndFeel = false;
            this.gcPreview.MainView = this.gvPreview;
            this.gcPreview.Name = "gcPreview";
            this.gcPreview.Size = new System.Drawing.Size(998, 274);
            this.gcPreview.TabIndex = 0;
            this.gcPreview.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvPreview});
            // 
            // gvPreview
            // 
            this.gvPreview.GridControl = this.gcPreview;
            this.gvPreview.Name = "gvPreview";
            this.gvPreview.OptionsBehavior.ReadOnly = true;
            this.gvPreview.OptionsCustomization.AllowColumnMoving = false;
            this.gvPreview.OptionsCustomization.AllowFilter = false;
            this.gvPreview.OptionsCustomization.AllowGroup = false;
            this.gvPreview.OptionsCustomization.AllowMergedGrouping = DevExpress.Utils.DefaultBoolean.False;
            this.gvPreview.OptionsCustomization.AllowQuickHideColumns = false;
            this.gvPreview.OptionsCustomization.AllowSort = false;
            this.gvPreview.OptionsView.ShowFooter = true;
            this.gvPreview.OptionsView.ShowGroupPanel = false;
            // 
            // lblTitleVN
            // 
            this.lblTitleVN.AutoSize = true;
            this.lblTitleVN.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleVN.Location = new System.Drawing.Point(349, 45);
            this.lblTitleVN.Name = "lblTitleVN";
            this.lblTitleVN.Size = new System.Drawing.Size(303, 30);
            this.lblTitleVN.TabIndex = 1;
            this.lblTitleVN.Text = "HÓA ĐƠN GIÁ TRỊ GIA TĂNG";
            // 
            // lblForm
            // 
            this.lblForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblForm.AutoSize = true;
            this.lblForm.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblForm.Location = new System.Drawing.Point(739, 45);
            this.lblForm.Name = "lblForm";
            this.lblForm.Size = new System.Drawing.Size(103, 17);
            this.lblForm.TabIndex = 3;
            this.lblForm.Text = "Mẫu số (Form):";
            // 
            // lblSerial
            // 
            this.lblSerial.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSerial.AutoSize = true;
            this.lblSerial.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSerial.Location = new System.Drawing.Point(739, 63);
            this.lblSerial.Name = "lblSerial";
            this.lblSerial.Size = new System.Drawing.Size(106, 17);
            this.lblSerial.TabIndex = 4;
            this.lblSerial.Text = "Ký hiệu (Serial):";
            // 
            // lblNo
            // 
            this.lblNo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNo.AutoSize = true;
            this.lblNo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNo.Location = new System.Drawing.Point(739, 81);
            this.lblNo.Name = "lblNo";
            this.lblNo.Size = new System.Drawing.Size(67, 17);
            this.lblNo.TabIndex = 5;
            this.lblNo.Text = "Số (No.): ";
            // 
            // lblSO
            // 
            this.lblSO.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSO.AutoSize = true;
            this.lblSO.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSO.Location = new System.Drawing.Point(739, 135);
            this.lblSO.Name = "lblSO";
            this.lblSO.Size = new System.Drawing.Size(48, 17);
            this.lblSO.TabIndex = 6;
            this.lblSO.Text = "Số SO:";
            this.lblSO.Visible = false;
            // 
            // lblAR
            // 
            this.lblAR.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAR.AutoSize = true;
            this.lblAR.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAR.Location = new System.Drawing.Point(739, 153);
            this.lblAR.Name = "lblAR";
            this.lblAR.Size = new System.Drawing.Size(58, 17);
            this.lblAR.TabIndex = 7;
            this.lblAR.Text = "Số A/R: ";
            this.lblAR.Visible = false;
            // 
            // lblSeller
            // 
            this.lblSeller.AutoSize = true;
            this.lblSeller.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeller.Location = new System.Drawing.Point(12, 144);
            this.lblSeller.Name = "lblSeller";
            this.lblSeller.Size = new System.Drawing.Size(167, 17);
            this.lblSeller.TabIndex = 8;
            this.lblSeller.Text = "Đơn vị bán hàng (Seller): ";
            // 
            // lblSellerTaxCode
            // 
            this.lblSellerTaxCode.AutoSize = true;
            this.lblSellerTaxCode.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellerTaxCode.Location = new System.Drawing.Point(12, 166);
            this.lblSellerTaxCode.Name = "lblSellerTaxCode";
            this.lblSellerTaxCode.Size = new System.Drawing.Size(149, 17);
            this.lblSellerTaxCode.TabIndex = 9;
            this.lblSellerTaxCode.Text = "Mã số thuế (Tax code):";
            // 
            // lblSellerAddress
            // 
            this.lblSellerAddress.AutoSize = true;
            this.lblSellerAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellerAddress.Location = new System.Drawing.Point(12, 188);
            this.lblSellerAddress.Name = "lblSellerAddress";
            this.lblSellerAddress.Size = new System.Drawing.Size(122, 17);
            this.lblSellerAddress.TabIndex = 10;
            this.lblSellerAddress.Text = "Địa chỉ (Address): ";
            // 
            // lblSellerTel
            // 
            this.lblSellerTel.AutoSize = true;
            this.lblSellerTel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellerTel.Location = new System.Drawing.Point(421, 166);
            this.lblSellerTel.Name = "lblSellerTel";
            this.lblSellerTel.Size = new System.Drawing.Size(109, 17);
            this.lblSellerTel.TabIndex = 11;
            this.lblSellerTel.Text = "Điện thoại (Tel):";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomer.Location = new System.Drawing.Point(12, 225);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(285, 17);
            this.lblCustomer.TabIndex = 12;
            this.lblCustomer.Text = "Họ tên người mua hàng (Customer\'s name): ";
            // 
            // lblCustomerCompanyName
            // 
            this.lblCustomerCompanyName.AutoSize = true;
            this.lblCustomerCompanyName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerCompanyName.Location = new System.Drawing.Point(12, 246);
            this.lblCustomerCompanyName.Name = "lblCustomerCompanyName";
            this.lblCustomerCompanyName.Size = new System.Drawing.Size(196, 17);
            this.lblCustomerCompanyName.TabIndex = 13;
            this.lblCustomerCompanyName.Text = "Tên đơn vị (Company\'s name):";
            // 
            // lblCustomerTaxCode
            // 
            this.lblCustomerTaxCode.AutoSize = true;
            this.lblCustomerTaxCode.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerTaxCode.Location = new System.Drawing.Point(12, 267);
            this.lblCustomerTaxCode.Name = "lblCustomerTaxCode";
            this.lblCustomerTaxCode.Size = new System.Drawing.Size(149, 17);
            this.lblCustomerTaxCode.TabIndex = 14;
            this.lblCustomerTaxCode.Text = "Mã số thuế (Tax code):";
            // 
            // lblCustomerAddress
            // 
            this.lblCustomerAddress.AutoSize = true;
            this.lblCustomerAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerAddress.Location = new System.Drawing.Point(12, 288);
            this.lblCustomerAddress.Name = "lblCustomerAddress";
            this.lblCustomerAddress.Size = new System.Drawing.Size(122, 17);
            this.lblCustomerAddress.TabIndex = 15;
            this.lblCustomerAddress.Text = "Địa chỉ (Address): ";
            // 
            // lblPaymentMode
            // 
            this.lblPaymentMode.AutoSize = true;
            this.lblPaymentMode.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentMode.Location = new System.Drawing.Point(12, 309);
            this.lblPaymentMode.Name = "lblPaymentMode";
            this.lblPaymentMode.Size = new System.Drawing.Size(270, 17);
            this.lblPaymentMode.TabIndex = 16;
            this.lblPaymentMode.Text = "Hình thức thanh toán (Payment method): ";
            // 
            // lblCustomerTel
            // 
            this.lblCustomerTel.AutoSize = true;
            this.lblCustomerTel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerTel.Location = new System.Drawing.Point(421, 267);
            this.lblCustomerTel.Name = "lblCustomerTel";
            this.lblCustomerTel.Size = new System.Drawing.Size(109, 17);
            this.lblCustomerTel.TabIndex = 17;
            this.lblCustomerTel.Text = "Điện thoại (Tel):";
            // 
            // lblPO
            // 
            this.lblPO.AutoSize = true;
            this.lblPO.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPO.Location = new System.Drawing.Point(421, 309);
            this.lblPO.Name = "lblPO";
            this.lblPO.Size = new System.Drawing.Size(130, 17);
            this.lblPO.TabIndex = 18;
            this.lblPO.Text = "Số đơn hàng (No.): ";
            // 
            // lblFormVal
            // 
            this.lblFormVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFormVal.AutoSize = true;
            this.lblFormVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormVal.Location = new System.Drawing.Point(842, 45);
            this.lblFormVal.Name = "lblFormVal";
            this.lblFormVal.Size = new System.Drawing.Size(55, 17);
            this.lblFormVal.TabIndex = 27;
            this.lblFormVal.Text = "FormVal";
            // 
            // lblSerialVal
            // 
            this.lblSerialVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSerialVal.AutoSize = true;
            this.lblSerialVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSerialVal.Location = new System.Drawing.Point(842, 64);
            this.lblSerialVal.Name = "lblSerialVal";
            this.lblSerialVal.Size = new System.Drawing.Size(57, 17);
            this.lblSerialVal.TabIndex = 28;
            this.lblSerialVal.Text = "SerialVal";
            // 
            // lblSOVal
            // 
            this.lblSOVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSOVal.AutoSize = true;
            this.lblSOVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSOVal.Location = new System.Drawing.Point(842, 135);
            this.lblSOVal.Name = "lblSOVal";
            this.lblSOVal.Size = new System.Drawing.Size(42, 17);
            this.lblSOVal.TabIndex = 29;
            this.lblSOVal.Text = "SOVal";
            this.lblSOVal.Visible = false;
            // 
            // lblARVal
            // 
            this.lblARVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblARVal.AutoSize = true;
            this.lblARVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblARVal.Location = new System.Drawing.Point(842, 154);
            this.lblARVal.Name = "lblARVal";
            this.lblARVal.Size = new System.Drawing.Size(41, 17);
            this.lblARVal.TabIndex = 30;
            this.lblARVal.Text = "ARVal";
            this.lblARVal.Visible = false;
            // 
            // lblSellerVal
            // 
            this.lblSellerVal.AutoSize = true;
            this.lblSellerVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellerVal.Location = new System.Drawing.Point(173, 144);
            this.lblSellerVal.Name = "lblSellerVal";
            this.lblSellerVal.Size = new System.Drawing.Size(155, 17);
            this.lblSellerVal.TabIndex = 31;
            this.lblSellerVal.Text = "Đơn vị bán hàng (Seller): ";
            // 
            // lblSellerTaxCodeVal
            // 
            this.lblSellerTaxCodeVal.AutoSize = true;
            this.lblSellerTaxCodeVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellerTaxCodeVal.Location = new System.Drawing.Point(159, 166);
            this.lblSellerTaxCodeVal.Name = "lblSellerTaxCodeVal";
            this.lblSellerTaxCodeVal.Size = new System.Drawing.Size(141, 17);
            this.lblSellerTaxCodeVal.TabIndex = 32;
            this.lblSellerTaxCodeVal.Text = "Mã số thuế (Tax code):";
            // 
            // lblSellerAddressVal
            // 
            this.lblSellerAddressVal.AutoSize = true;
            this.lblSellerAddressVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellerAddressVal.Location = new System.Drawing.Point(121, 188);
            this.lblSellerAddressVal.Name = "lblSellerAddressVal";
            this.lblSellerAddressVal.Size = new System.Drawing.Size(114, 17);
            this.lblSellerAddressVal.TabIndex = 33;
            this.lblSellerAddressVal.Text = "Địa chỉ (Address): ";
            // 
            // lblSellerTelVal
            // 
            this.lblSellerTelVal.AutoSize = true;
            this.lblSellerTelVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellerTelVal.Location = new System.Drawing.Point(525, 166);
            this.lblSellerTelVal.Name = "lblSellerTelVal";
            this.lblSellerTelVal.Size = new System.Drawing.Size(98, 17);
            this.lblSellerTelVal.TabIndex = 34;
            this.lblSellerTelVal.Text = "Điện thoại (Tel):";
            // 
            // lblCustomerVal
            // 
            this.lblCustomerVal.AutoSize = true;
            this.lblCustomerVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerVal.Location = new System.Drawing.Point(303, 225);
            this.lblCustomerVal.Name = "lblCustomerVal";
            this.lblCustomerVal.Size = new System.Drawing.Size(124, 17);
            this.lblCustomerVal.TabIndex = 35;
            this.lblCustomerVal.Text = "(Customer\'s name): ";
            // 
            // lblCustomerCompanyNameVal
            // 
            this.lblCustomerCompanyNameVal.AutoSize = true;
            this.lblCustomerCompanyNameVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerCompanyNameVal.Location = new System.Drawing.Point(201, 246);
            this.lblCustomerCompanyNameVal.Name = "lblCustomerCompanyNameVal";
            this.lblCustomerCompanyNameVal.Size = new System.Drawing.Size(119, 17);
            this.lblCustomerCompanyNameVal.TabIndex = 36;
            this.lblCustomerCompanyNameVal.Text = "(Company\'s name):";
            // 
            // lblCustomerTaxCodeVal
            // 
            this.lblCustomerTaxCodeVal.AutoSize = true;
            this.lblCustomerTaxCodeVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerTaxCodeVal.Location = new System.Drawing.Point(159, 267);
            this.lblCustomerTaxCodeVal.Name = "lblCustomerTaxCodeVal";
            this.lblCustomerTaxCodeVal.Size = new System.Drawing.Size(71, 17);
            this.lblCustomerTaxCodeVal.TabIndex = 37;
            this.lblCustomerTaxCodeVal.Text = "(Tax code):";
            // 
            // lblCustomerTelVal
            // 
            this.lblCustomerTelVal.AutoSize = true;
            this.lblCustomerTelVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerTelVal.Location = new System.Drawing.Point(525, 267);
            this.lblCustomerTelVal.Name = "lblCustomerTelVal";
            this.lblCustomerTelVal.Size = new System.Drawing.Size(35, 17);
            this.lblCustomerTelVal.TabIndex = 38;
            this.lblCustomerTelVal.Text = "(Tel):";
            // 
            // lblCustomerAddressVal
            // 
            this.lblCustomerAddressVal.AutoSize = true;
            this.lblCustomerAddressVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerAddressVal.Location = new System.Drawing.Point(132, 288);
            this.lblCustomerAddressVal.Name = "lblCustomerAddressVal";
            this.lblCustomerAddressVal.Size = new System.Drawing.Size(75, 17);
            this.lblCustomerAddressVal.TabIndex = 39;
            this.lblCustomerAddressVal.Text = " (Address): ";
            // 
            // lblPaymentModeVal
            // 
            this.lblPaymentModeVal.AutoSize = true;
            this.lblPaymentModeVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentModeVal.Location = new System.Drawing.Point(281, 309);
            this.lblPaymentModeVal.Name = "lblPaymentModeVal";
            this.lblPaymentModeVal.Size = new System.Drawing.Size(121, 17);
            this.lblPaymentModeVal.TabIndex = 40;
            this.lblPaymentModeVal.Text = "(Payment method): ";
            // 
            // lblPOVal
            // 
            this.lblPOVal.AutoSize = true;
            this.lblPOVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPOVal.Location = new System.Drawing.Point(557, 309);
            this.lblPOVal.Name = "lblPOVal";
            this.lblPOVal.Size = new System.Drawing.Size(48, 17);
            this.lblPOVal.TabIndex = 41;
            this.lblPOVal.Text = " (No.): ";
            // 
            // tsSplitInvoice
            // 
            this.tsSplitInvoice.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tsSplitInvoice.Location = new System.Drawing.Point(416, 117);
            this.tsSplitInvoice.Name = "tsSplitInvoice";
            this.tsSplitInvoice.Properties.OffText = "Hiển thị chiết khấu gộp";
            this.tsSplitInvoice.Properties.OnText = "Hiển thị chiết khấu tách";
            this.tsSplitInvoice.Size = new System.Drawing.Size(205, 19);
            this.tsSplitInvoice.TabIndex = 50;
            this.tsSplitInvoice.Toggled += new System.EventHandler(this.tsSplitInvoice_Toggled);
            // 
            // btnGetTxt
            // 
            this.btnGetTxt.AllowFocus = false;
            this.btnGetTxt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGetTxt.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnGetTxt.ImageOptions.SvgImage")));
            this.btnGetTxt.Location = new System.Drawing.Point(971, 48);
            this.btnGetTxt.Name = "btnGetTxt";
            this.btnGetTxt.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btnGetTxt.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnGetTxt.Size = new System.Drawing.Size(40, 34);
            this.btnGetTxt.TabIndex = 54;
            this.btnGetTxt.Click += new System.EventHandler(this.btnGetTxt_Click);
            // 
            // btnGetJson
            // 
            this.btnGetJson.AllowFocus = false;
            this.btnGetJson.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGetJson.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnGetJson.ImageOptions.SvgImage")));
            this.btnGetJson.Location = new System.Drawing.Point(925, 48);
            this.btnGetJson.Name = "btnGetJson";
            this.btnGetJson.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btnGetJson.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnGetJson.Size = new System.Drawing.Size(40, 34);
            this.btnGetJson.TabIndex = 53;
            this.btnGetJson.Click += new System.EventHandler(this.btnGetJson_Click);
            // 
            // lblComments
            // 
            this.lblComments.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblComments.AutoSize = true;
            this.lblComments.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComments.Location = new System.Drawing.Point(512, 667);
            this.lblComments.Name = "lblComments";
            this.lblComments.Size = new System.Drawing.Size(141, 17);
            this.lblComments.TabIndex = 60;
            this.lblComments.Text = "Ghi Chú (Comments):";
            // 
            // lblCommentsValue
            // 
            this.lblCommentsValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCommentsValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCommentsValue.Location = new System.Drawing.Point(512, 690);
            this.lblCommentsValue.Name = "lblCommentsValue";
            this.lblCommentsValue.Size = new System.Drawing.Size(501, 68);
            this.lblCommentsValue.TabIndex = 61;
            this.lblCommentsValue.Text = "Comments";
            // 
            // lblCurDateVal
            // 
            this.lblCurDateVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCurDateVal.AutoSize = true;
            this.lblCurDateVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurDateVal.Location = new System.Drawing.Point(842, 117);
            this.lblCurDateVal.Name = "lblCurDateVal";
            this.lblCurDateVal.Size = new System.Drawing.Size(52, 17);
            this.lblCurDateVal.TabIndex = 67;
            this.lblCurDateVal.Text = "DateVal";
            // 
            // lblCurrentDate
            // 
            this.lblCurrentDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCurrentDate.AutoSize = true;
            this.lblCurrentDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentDate.Location = new System.Drawing.Point(739, 117);
            this.lblCurrentDate.Name = "lblCurrentDate";
            this.lblCurrentDate.Size = new System.Drawing.Size(101, 17);
            this.lblCurrentDate.TabIndex = 66;
            this.lblCurrentDate.Text = "Ngày Hiện tại :";
            // 
            // lblDateVal
            // 
            this.lblDateVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDateVal.AutoSize = true;
            this.lblDateVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateVal.Location = new System.Drawing.Point(842, 99);
            this.lblDateVal.Name = "lblDateVal";
            this.lblDateVal.Size = new System.Drawing.Size(52, 17);
            this.lblDateVal.TabIndex = 65;
            this.lblDateVal.Text = "DateVal";
            // 
            // lblDate
            // 
            this.lblDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(739, 99);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(107, 17);
            this.lblDate.TabIndex = 64;
            this.lblDate.Text = "Ngày Hóa Đơn :";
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
            this.ribbonControl1.ShowToolbarCustomizeItem = false;
            this.ribbonControl1.Size = new System.Drawing.Size(1022, 36);
            this.ribbonControl1.StatusBar = this.ribbonStatusBar1;
            this.ribbonControl1.Toolbar.ShowCustomizeItem = false;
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
            this.ribbonStatusBar1.Location = new System.Drawing.Point(0, 818);
            this.ribbonStatusBar1.Name = "ribbonStatusBar1";
            this.ribbonStatusBar1.Ribbon = this.ribbonControl1;
            this.ribbonStatusBar1.Size = new System.Drawing.Size(1022, 22);
            // 
            // ribbonPage2
            // 
            this.ribbonPage2.Name = "ribbonPage2";
            this.ribbonPage2.Text = "ribbonPage2";
            // 
            // lblTitleEN
            // 
            this.lblTitleEN.AutoSize = true;
            this.lblTitleEN.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleEN.Location = new System.Drawing.Point(419, 75);
            this.lblTitleEN.Name = "lblTitleEN";
            this.lblTitleEN.Size = new System.Drawing.Size(159, 30);
            this.lblTitleEN.TabIndex = 2;
            this.lblTitleEN.Text = "(VAT INVOICE)";
            // 
            // txtCurrVAT8
            // 
            this.txtCurrVAT8.Location = new System.Drawing.Point(370, 696);
            this.txtCurrVAT8.Name = "txtCurrVAT8";
            this.txtCurrVAT8.ReadOnly = true;
            this.txtCurrVAT8.Size = new System.Drawing.Size(54, 22);
            this.txtCurrVAT8.TabIndex = 88;
            this.txtCurrVAT8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTax8Val
            // 
            this.txtTax8Val.Location = new System.Drawing.Point(266, 696);
            this.txtTax8Val.Name = "txtTax8Val";
            this.txtTax8Val.ReadOnly = true;
            this.txtTax8Val.Size = new System.Drawing.Size(100, 22);
            this.txtTax8Val.TabIndex = 87;
            this.txtTax8Val.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 701);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 17);
            this.label1.TabIndex = 86;
            this.label1.Text = "Loại thuế suất (Tax rate)  8% :";
            // 
            // txtCurrWoVAT
            // 
            this.txtCurrWoVAT.Location = new System.Drawing.Point(370, 630);
            this.txtCurrWoVAT.Name = "txtCurrWoVAT";
            this.txtCurrWoVAT.ReadOnly = true;
            this.txtCurrWoVAT.Size = new System.Drawing.Size(54, 22);
            this.txtCurrWoVAT.TabIndex = 85;
            this.txtCurrWoVAT.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCurrVAT10
            // 
            this.txtCurrVAT10.Location = new System.Drawing.Point(370, 718);
            this.txtCurrVAT10.Name = "txtCurrVAT10";
            this.txtCurrVAT10.ReadOnly = true;
            this.txtCurrVAT10.Size = new System.Drawing.Size(54, 22);
            this.txtCurrVAT10.TabIndex = 84;
            this.txtCurrVAT10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCurrVAT5
            // 
            this.txtCurrVAT5.Location = new System.Drawing.Point(370, 674);
            this.txtCurrVAT5.Name = "txtCurrVAT5";
            this.txtCurrVAT5.ReadOnly = true;
            this.txtCurrVAT5.Size = new System.Drawing.Size(54, 22);
            this.txtCurrVAT5.TabIndex = 83;
            this.txtCurrVAT5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCurrVAT0
            // 
            this.txtCurrVAT0.Location = new System.Drawing.Point(370, 652);
            this.txtCurrVAT0.Name = "txtCurrVAT0";
            this.txtCurrVAT0.ReadOnly = true;
            this.txtCurrVAT0.Size = new System.Drawing.Size(54, 22);
            this.txtCurrVAT0.TabIndex = 82;
            this.txtCurrVAT0.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCurrTotal
            // 
            this.txtCurrTotal.Location = new System.Drawing.Point(370, 740);
            this.txtCurrTotal.Name = "txtCurrTotal";
            this.txtCurrTotal.ReadOnly = true;
            this.txtCurrTotal.Size = new System.Drawing.Size(54, 22);
            this.txtCurrTotal.TabIndex = 81;
            this.txtCurrTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTotalVal
            // 
            this.txtTotalVal.Location = new System.Drawing.Point(266, 740);
            this.txtTotalVal.Name = "txtTotalVal";
            this.txtTotalVal.ReadOnly = true;
            this.txtTotalVal.Size = new System.Drawing.Size(100, 22);
            this.txtTotalVal.TabIndex = 80;
            this.txtTotalVal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTotalWoVal
            // 
            this.txtTotalWoVal.Location = new System.Drawing.Point(266, 630);
            this.txtTotalWoVal.Name = "txtTotalWoVal";
            this.txtTotalWoVal.ReadOnly = true;
            this.txtTotalWoVal.Size = new System.Drawing.Size(100, 22);
            this.txtTotalWoVal.TabIndex = 79;
            this.txtTotalWoVal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTax10Val
            // 
            this.txtTax10Val.Location = new System.Drawing.Point(266, 718);
            this.txtTax10Val.Name = "txtTax10Val";
            this.txtTax10Val.ReadOnly = true;
            this.txtTax10Val.Size = new System.Drawing.Size(100, 22);
            this.txtTax10Val.TabIndex = 78;
            this.txtTax10Val.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTax5Val
            // 
            this.txtTax5Val.Location = new System.Drawing.Point(266, 674);
            this.txtTax5Val.Name = "txtTax5Val";
            this.txtTax5Val.ReadOnly = true;
            this.txtTax5Val.Size = new System.Drawing.Size(100, 22);
            this.txtTax5Val.TabIndex = 77;
            this.txtTax5Val.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTax0Val
            // 
            this.txtTax0Val.Location = new System.Drawing.Point(266, 652);
            this.txtTax0Val.Name = "txtTax0Val";
            this.txtTax0Val.ReadOnly = true;
            this.txtTax0Val.Size = new System.Drawing.Size(100, 22);
            this.txtTax0Val.TabIndex = 76;
            this.txtTax0Val.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 635);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(249, 17);
            this.label2.TabIndex = 75;
            this.label2.Text = "Tổng cộng trước thuế (Total without VAT):";
            // 
            // tblTotal
            // 
            this.tblTotal.AutoSize = true;
            this.tblTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tblTotal.Location = new System.Drawing.Point(12, 745);
            this.tblTotal.Name = "tblTotal";
            this.tblTotal.Size = new System.Drawing.Size(127, 17);
            this.tblTotal.TabIndex = 74;
            this.tblTotal.Text = "Tổng cộng  (Total):";
            // 
            // lblAmtWords
            // 
            this.lblAmtWords.AutoSize = true;
            this.lblAmtWords.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmtWords.Location = new System.Drawing.Point(12, 774);
            this.lblAmtWords.Name = "lblAmtWords";
            this.lblAmtWords.Size = new System.Drawing.Size(184, 17);
            this.lblAmtWords.TabIndex = 73;
            this.lblAmtWords.Text = "Số tiền bằng chữ (In words):";
            // 
            // lblTax10
            // 
            this.lblTax10.AutoSize = true;
            this.lblTax10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTax10.Location = new System.Drawing.Point(12, 723);
            this.lblTax10.Name = "lblTax10";
            this.lblTax10.Size = new System.Drawing.Size(187, 17);
            this.lblTax10.TabIndex = 72;
            this.lblTax10.Text = "Loại thuế suất (Tax rate)  10% :";
            // 
            // lblTax5
            // 
            this.lblTax5.AutoSize = true;
            this.lblTax5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTax5.Location = new System.Drawing.Point(12, 679);
            this.lblTax5.Name = "lblTax5";
            this.lblTax5.Size = new System.Drawing.Size(180, 17);
            this.lblTax5.TabIndex = 71;
            this.lblTax5.Text = "Loại thuế suất (Tax rate)  5% :";
            // 
            // lblTax0
            // 
            this.lblTax0.AutoSize = true;
            this.lblTax0.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTax0.Location = new System.Drawing.Point(12, 657);
            this.lblTax0.Name = "lblTax0";
            this.lblTax0.Size = new System.Drawing.Size(180, 17);
            this.lblTax0.TabIndex = 70;
            this.lblTax0.Text = "Loại thuế suất (Tax rate)  0% :";
            // 
            // frmPreviewInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1022, 840);
            this.Controls.Add(this.txtCurrVAT8);
            this.Controls.Add(this.txtTax8Val);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtCurrWoVAT);
            this.Controls.Add(this.txtCurrVAT10);
            this.Controls.Add(this.txtCurrVAT5);
            this.Controls.Add(this.txtCurrVAT0);
            this.Controls.Add(this.txtCurrTotal);
            this.Controls.Add(this.txtTotalVal);
            this.Controls.Add(this.txtTotalWoVal);
            this.Controls.Add(this.txtTax10Val);
            this.Controls.Add(this.txtTax5Val);
            this.Controls.Add(this.txtTax0Val);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tblTotal);
            this.Controls.Add(this.lblAmtWords);
            this.Controls.Add(this.lblTax10);
            this.Controls.Add(this.lblTax5);
            this.Controls.Add(this.lblTax0);
            this.Controls.Add(this.lblCurDateVal);
            this.Controls.Add(this.lblCurrentDate);
            this.Controls.Add(this.lblDateVal);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblCommentsValue);
            this.Controls.Add(this.lblComments);
            this.Controls.Add(this.btnGetTxt);
            this.Controls.Add(this.btnGetJson);
            this.Controls.Add(this.tsSplitInvoice);
            this.Controls.Add(this.lblPOVal);
            this.Controls.Add(this.lblPaymentModeVal);
            this.Controls.Add(this.lblCustomerAddressVal);
            this.Controls.Add(this.lblCustomerTelVal);
            this.Controls.Add(this.lblCustomerTaxCodeVal);
            this.Controls.Add(this.lblCustomerCompanyNameVal);
            this.Controls.Add(this.lblCustomerVal);
            this.Controls.Add(this.lblSellerTelVal);
            this.Controls.Add(this.lblSellerAddressVal);
            this.Controls.Add(this.lblSellerTaxCodeVal);
            this.Controls.Add(this.lblSellerVal);
            this.Controls.Add(this.lblARVal);
            this.Controls.Add(this.lblSOVal);
            this.Controls.Add(this.lblSerialVal);
            this.Controls.Add(this.lblFormVal);
            this.Controls.Add(this.lblPO);
            this.Controls.Add(this.lblCustomerTel);
            this.Controls.Add(this.lblPaymentMode);
            this.Controls.Add(this.lblCustomerAddress);
            this.Controls.Add(this.lblCustomerTaxCode);
            this.Controls.Add(this.lblCustomerCompanyName);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.lblSellerTel);
            this.Controls.Add(this.lblSellerAddress);
            this.Controls.Add(this.lblSellerTaxCode);
            this.Controls.Add(this.lblSeller);
            this.Controls.Add(this.lblAR);
            this.Controls.Add(this.lblSO);
            this.Controls.Add(this.lblNo);
            this.Controls.Add(this.lblSerial);
            this.Controls.Add(this.lblForm);
            this.Controls.Add(this.lblTitleEN);
            this.Controls.Add(this.lblTitleVN);
            this.Controls.Add(this.gcPreview);
            this.Controls.Add(this.ribbonStatusBar1);
            this.Controls.Add(this.ribbonControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.IconOptions.Icon = ((System.Drawing.Icon)(resources.GetObject("frmPreviewInvoice.IconOptions.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPreviewInvoice";
            this.Ribbon = this.ribbonControl1;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.StatusBar = this.ribbonStatusBar1;
            this.Text = "Xem trước chứng từ";
            this.Load += new System.EventHandler(this.frmPreviewInvoice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gcPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tsSplitInvoice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gcPreview;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPreview;
        private System.Windows.Forms.Label lblTitleVN;
        private System.Windows.Forms.Label lblForm;
        private System.Windows.Forms.Label lblSerial;
        private System.Windows.Forms.Label lblNo;
        private System.Windows.Forms.Label lblSO;
        private System.Windows.Forms.Label lblAR;
        private System.Windows.Forms.Label lblSeller;
        private System.Windows.Forms.Label lblSellerTaxCode;
        private System.Windows.Forms.Label lblSellerAddress;
        private System.Windows.Forms.Label lblSellerTel;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblCustomerCompanyName;
        private System.Windows.Forms.Label lblCustomerTaxCode;
        private System.Windows.Forms.Label lblCustomerAddress;
        private System.Windows.Forms.Label lblPaymentMode;
        private System.Windows.Forms.Label lblCustomerTel;
        private System.Windows.Forms.Label lblPO;
        private System.Windows.Forms.Label lblFormVal;
        private System.Windows.Forms.Label lblSerialVal;
        private System.Windows.Forms.Label lblSOVal;
        private System.Windows.Forms.Label lblARVal;
        private System.Windows.Forms.Label lblSellerVal;
        private System.Windows.Forms.Label lblSellerTaxCodeVal;
        private System.Windows.Forms.Label lblSellerAddressVal;
        private System.Windows.Forms.Label lblSellerTelVal;
        private System.Windows.Forms.Label lblCustomerVal;
        private System.Windows.Forms.Label lblCustomerCompanyNameVal;
        private System.Windows.Forms.Label lblCustomerTaxCodeVal;
        private System.Windows.Forms.Label lblCustomerTelVal;
        private System.Windows.Forms.Label lblCustomerAddressVal;
        private System.Windows.Forms.Label lblPaymentModeVal;
        private System.Windows.Forms.Label lblPOVal;
        private DevExpress.XtraEditors.ToggleSwitch tsSplitInvoice;
        private DevExpress.XtraEditors.SimpleButton btnGetTxt;
        private DevExpress.XtraEditors.SimpleButton btnGetJson;
        private System.Windows.Forms.Label lblComments;
        private System.Windows.Forms.Label lblCommentsValue;
        private System.Windows.Forms.Label lblCurDateVal;
        private System.Windows.Forms.Label lblCurrentDate;
        private System.Windows.Forms.Label lblDateVal;
        private System.Windows.Forms.Label lblDate;
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage2;
        private DevExpress.XtraBars.BarStaticItem barStaticVersion;
        private System.Windows.Forms.Label lblTitleEN;
        private System.Windows.Forms.TextBox txtCurrVAT8;
        private System.Windows.Forms.TextBox txtTax8Val;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCurrWoVAT;
        private System.Windows.Forms.TextBox txtCurrVAT10;
        private System.Windows.Forms.TextBox txtCurrVAT5;
        private System.Windows.Forms.TextBox txtCurrVAT0;
        private System.Windows.Forms.TextBox txtCurrTotal;
        private System.Windows.Forms.TextBox txtTotalVal;
        private System.Windows.Forms.TextBox txtTotalWoVal;
        private System.Windows.Forms.TextBox txtTax10Val;
        private System.Windows.Forms.TextBox txtTax5Val;
        private System.Windows.Forms.TextBox txtTax0Val;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label tblTotal;
        private System.Windows.Forms.Label lblAmtWords;
        private System.Windows.Forms.Label lblTax10;
        private System.Windows.Forms.Label lblTax5;
        private System.Windows.Forms.Label lblTax0;
    }
}