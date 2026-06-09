namespace SINVOICE
{
    partial class frmSInvoice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSInvoice));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.barButtonItemRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonCreateMergeInvoice = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItemCancelInvoice = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItemGetConvertedInvoice = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItemGetInvoiceFile = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItemCompanyInfo = new DevExpress.XtraBars.BarButtonItem();
            this.barStaticItemMsg = new DevExpress.XtraBars.BarStaticItem();
            this.barEditItemProgressbar = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemProgressBar1 = new DevExpress.XtraEditors.Repository.RepositoryItemProgressBar();
            this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem2 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItemView = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonUpdater = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItemConfig = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonExportExcel = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonDeleteLst = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonVoidTemplate = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonGetInvoiceList = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonCreateSplitInvoice = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonCreateTransferInvoice = new DevExpress.XtraBars.BarButtonItem();
            this.barAppVersion = new DevExpress.XtraBars.BarStaticItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup6 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup5 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup4 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup3 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.gcMain = new DevExpress.XtraGrid.GridControl();
            this.gvMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.cDocEntry = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cU_PosID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cDocNum = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemButtonPreview = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.cDocDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemDateEdit = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.cCardCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cCardName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cU_LicTracNum = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cDocCur = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cTotalwoVat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cVatSum = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cDocTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cU_Pattern = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cU_Serial = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cNumAtCard = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cU_BillName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cU_BillEmail = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cU_BillAddress = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cObjType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cU_WhsCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cUSER_CODE = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cCanceled = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemProgressBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit.CalendarTimeProperties)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ColorScheme = DevExpress.XtraBars.Ribbon.RibbonControlColorScheme.Blue;
            this.ribbon.ExpandCollapseItem.Id = 0;
            this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbon.ExpandCollapseItem,
            this.ribbon.SearchEditItem,
            this.barButtonItemRefresh,
            this.barButtonCreateMergeInvoice,
            this.barButtonItemCancelInvoice,
            this.barButtonItemGetConvertedInvoice,
            this.barButtonItemGetInvoiceFile,
            this.barButtonItemCompanyInfo,
            this.barStaticItemMsg,
            this.barEditItemProgressbar,
            this.barButtonItem1,
            this.barButtonItem2,
            this.barButtonItemView,
            this.barButtonUpdater,
            this.barButtonItemConfig,
            this.barButtonExportExcel,
            this.barButtonDeleteLst,
            this.barButtonVoidTemplate,
            this.barButtonGetInvoiceList,
            this.barButtonCreateSplitInvoice,
            this.barButtonCreateTransferInvoice,
            this.barAppVersion});
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.MaxItemId = 15;
            this.ribbon.Name = "ribbon";
            this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbon.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemProgressBar1});
            this.ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbon.ShowExpandCollapseButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbon.ShowPageHeadersMode = DevExpress.XtraBars.Ribbon.ShowPageHeadersMode.Hide;
            this.ribbon.ShowToolbarCustomizeItem = false;
            this.ribbon.Size = new System.Drawing.Size(1088, 132);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            this.ribbon.Toolbar.ShowCustomizeItem = false;
            // 
            // barButtonItemRefresh
            // 
            this.barButtonItemRefresh.ActAsDropDown = true;
            this.barButtonItemRefresh.ButtonStyle = DevExpress.XtraBars.BarButtonStyle.DropDown;
            this.barButtonItemRefresh.Caption = "Document";
            this.barButtonItemRefresh.Id = 1;
            this.barButtonItemRefresh.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItemRefresh.ImageOptions.Image")));
            this.barButtonItemRefresh.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonItemRefresh.ImageOptions.LargeImage")));
            this.barButtonItemRefresh.Name = "barButtonItemRefresh";
            this.barButtonItemRefresh.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // barButtonCreateMergeInvoice
            // 
            this.barButtonCreateMergeInvoice.Caption = "Lập hóa đơn gộp CK";
            this.barButtonCreateMergeInvoice.Id = 4;
            this.barButtonCreateMergeInvoice.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonCreateMergeInvoice.ImageOptions.SvgImage")));
            this.barButtonCreateMergeInvoice.Name = "barButtonCreateMergeInvoice";
            this.barButtonCreateMergeInvoice.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonCreateMergeInvoice_ItemClick);
            // 
            // barButtonItemCancelInvoice
            // 
            this.barButtonItemCancelInvoice.Caption = "Hủy hóa đơn";
            this.barButtonItemCancelInvoice.Id = 5;
            this.barButtonItemCancelInvoice.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonItemCancelInvoice.ImageOptions.SvgImage")));
            this.barButtonItemCancelInvoice.Name = "barButtonItemCancelInvoice";
            this.barButtonItemCancelInvoice.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItemCancelInvoice_ItemClick);
            // 
            // barButtonItemGetConvertedInvoice
            // 
            this.barButtonItemGetConvertedInvoice.Caption = "Lấy file chuyển đổi";
            this.barButtonItemGetConvertedInvoice.Id = 6;
            this.barButtonItemGetConvertedInvoice.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonItemGetConvertedInvoice.ImageOptions.SvgImage")));
            this.barButtonItemGetConvertedInvoice.Name = "barButtonItemGetConvertedInvoice";
            this.barButtonItemGetConvertedInvoice.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItemGetConvertedInvoice_ItemClick);
            // 
            // barButtonItemGetInvoiceFile
            // 
            this.barButtonItemGetInvoiceFile.Caption = "Lấy file hóa đơn";
            this.barButtonItemGetInvoiceFile.Id = 7;
            this.barButtonItemGetInvoiceFile.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonItemGetInvoiceFile.ImageOptions.SvgImage")));
            this.barButtonItemGetInvoiceFile.Name = "barButtonItemGetInvoiceFile";
            this.barButtonItemGetInvoiceFile.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItemGetInvoiceFile_ItemClick);
            // 
            // barButtonItemCompanyInfo
            // 
            this.barButtonItemCompanyInfo.Caption = "Thông tin công ty";
            this.barButtonItemCompanyInfo.Id = 10;
            this.barButtonItemCompanyInfo.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonItemCompanyInfo.ImageOptions.SvgImage")));
            this.barButtonItemCompanyInfo.Name = "barButtonItemCompanyInfo";
            this.barButtonItemCompanyInfo.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItemCompanyInfo_ItemClick);
            // 
            // barStaticItemMsg
            // 
            this.barStaticItemMsg.Caption = "Message :";
            this.barStaticItemMsg.Id = 16;
            this.barStaticItemMsg.Name = "barStaticItemMsg";
            // 
            // barEditItemProgressbar
            // 
            this.barEditItemProgressbar.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barEditItemProgressbar.Edit = this.repositoryItemProgressBar1;
            this.barEditItemProgressbar.Id = 18;
            this.barEditItemProgressbar.Name = "barEditItemProgressbar";
            // 
            // repositoryItemProgressBar1
            // 
            this.repositoryItemProgressBar1.Name = "repositoryItemProgressBar1";
            this.repositoryItemProgressBar1.ShowTitle = true;
            // 
            // barButtonItem1
            // 
            this.barButtonItem1.Caption = "barButtonItem1";
            this.barButtonItem1.Id = 19;
            this.barButtonItem1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem1.ImageOptions.Image")));
            this.barButtonItem1.Name = "barButtonItem1";
            // 
            // barButtonItem2
            // 
            this.barButtonItem2.Caption = "barButtonItem2";
            this.barButtonItem2.Id = 20;
            this.barButtonItem2.Name = "barButtonItem2";
            // 
            // barButtonItemView
            // 
            this.barButtonItemView.Caption = "Tìm kiếm";
            this.barButtonItemView.Id = 1;
            this.barButtonItemView.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonItemView.ImageOptions.SvgImage")));
            this.barButtonItemView.Name = "barButtonItemView";
            this.barButtonItemView.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItemView_ItemClick);
            // 
            // barButtonUpdater
            // 
            this.barButtonUpdater.Caption = "Check for Updates";
            this.barButtonUpdater.Id = 2;
            this.barButtonUpdater.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonUpdater.ImageOptions.SvgImage")));
            this.barButtonUpdater.Name = "barButtonUpdater";
            this.barButtonUpdater.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonUpdater_ItemClick);
            // 
            // barButtonItemConfig
            // 
            this.barButtonItemConfig.Caption = "Cấu hình";
            this.barButtonItemConfig.Id = 3;
            this.barButtonItemConfig.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonItemConfig.ImageOptions.SvgImage")));
            this.barButtonItemConfig.Name = "barButtonItemConfig";
            this.barButtonItemConfig.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItemConfig_ItemClick);
            // 
            // barButtonExportExcel
            // 
            this.barButtonExportExcel.Caption = "Export Excel";
            this.barButtonExportExcel.Id = 4;
            this.barButtonExportExcel.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonExportExcel.ImageOptions.SvgImage")));
            this.barButtonExportExcel.Name = "barButtonExportExcel";
            this.barButtonExportExcel.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonExportExcel_ItemClick);
            // 
            // barButtonDeleteLst
            // 
            this.barButtonDeleteLst.Caption = "Hủy hóa đơn hàng loạt";
            this.barButtonDeleteLst.Id = 6;
            this.barButtonDeleteLst.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonDeleteLst.ImageOptions.SvgImage")));
            this.barButtonDeleteLst.Name = "barButtonDeleteLst";
            this.barButtonDeleteLst.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonDeleteLst_ItemClick);
            // 
            // barButtonVoidTemplate
            // 
            this.barButtonVoidTemplate.Caption = "Template hủy hoá đơn";
            this.barButtonVoidTemplate.Id = 7;
            this.barButtonVoidTemplate.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonVoidTemplate.ImageOptions.SvgImage")));
            this.barButtonVoidTemplate.Name = "barButtonVoidTemplate";
            this.barButtonVoidTemplate.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonVoidTemplate_ItemClick);
            // 
            // barButtonGetInvoiceList
            // 
            this.barButtonGetInvoiceList.Caption = "Báo cáo Hóa Đơn";
            this.barButtonGetInvoiceList.Id = 8;
            this.barButtonGetInvoiceList.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonGetInvoiceList.ImageOptions.SvgImage")));
            this.barButtonGetInvoiceList.Name = "barButtonGetInvoiceList";
            this.barButtonGetInvoiceList.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.barButtonGetInvoiceList.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonGetInvoiceList_ItemClick);
            // 
            // barButtonCreateSplitInvoice
            // 
            this.barButtonCreateSplitInvoice.Caption = "Lập hóa đơn tách CK";
            this.barButtonCreateSplitInvoice.Id = 10;
            this.barButtonCreateSplitInvoice.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonCreateSplitInvoice.ImageOptions.SvgImage")));
            this.barButtonCreateSplitInvoice.Name = "barButtonCreateSplitInvoice";
            this.barButtonCreateSplitInvoice.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.barButtonCreateSplitInvoice.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonCreateSplitInvoice_ItemClick);
            // 
            // barButtonCreateTransferInvoice
            // 
            this.barButtonCreateTransferInvoice.Caption = "Lập hóa đơn vận chuyển";
            this.barButtonCreateTransferInvoice.Id = 12;
            this.barButtonCreateTransferInvoice.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonCreateTransferInvoice.ImageOptions.SvgImage")));
            this.barButtonCreateTransferInvoice.Name = "barButtonCreateTransferInvoice";
            this.barButtonCreateTransferInvoice.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonCreateTransferInvoice_ItemClick);
            // 
            // barAppVersion
            // 
            this.barAppVersion.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barAppVersion.Caption = "barStaticItem";
            this.barAppVersion.Id = 13;
            this.barAppVersion.Name = "barAppVersion";
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1,
            this.ribbonPageGroup2,
            this.ribbonPageGroup6,
            this.ribbonPageGroup5,
            this.ribbonPageGroup4,
            this.ribbonPageGroup3});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "Tool";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonPageGroup1.ItemLinks.Add(this.barButtonItemView);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            // 
            // ribbonPageGroup2
            // 
            this.ribbonPageGroup2.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonPageGroup2.ItemLinks.Add(this.barButtonCreateMergeInvoice);
            this.ribbonPageGroup2.ItemLinks.Add(this.barButtonCreateSplitInvoice);
            this.ribbonPageGroup2.ItemLinks.Add(this.barButtonCreateTransferInvoice);
            this.ribbonPageGroup2.ItemLinks.Add(this.barButtonItemCancelInvoice);
            this.ribbonPageGroup2.Name = "ribbonPageGroup2";
            // 
            // ribbonPageGroup6
            // 
            this.ribbonPageGroup6.ItemLinks.Add(this.barButtonItemGetInvoiceFile);
            this.ribbonPageGroup6.ItemLinks.Add(this.barButtonItemGetConvertedInvoice);
            this.ribbonPageGroup6.ItemLinks.Add(this.barButtonGetInvoiceList);
            this.ribbonPageGroup6.Name = "ribbonPageGroup6";
            // 
            // ribbonPageGroup5
            // 
            this.ribbonPageGroup5.ItemLinks.Add(this.barButtonExportExcel);
            this.ribbonPageGroup5.ItemLinks.Add(this.barButtonVoidTemplate);
            this.ribbonPageGroup5.ItemLinks.Add(this.barButtonDeleteLst);
            this.ribbonPageGroup5.Name = "ribbonPageGroup5";
            // 
            // ribbonPageGroup4
            // 
            this.ribbonPageGroup4.ItemLinks.Add(this.barButtonItemConfig);
            this.ribbonPageGroup4.Name = "ribbonPageGroup4";
            // 
            // ribbonPageGroup3
            // 
            this.ribbonPageGroup3.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonPageGroup3.ItemLinks.Add(this.barButtonItemCompanyInfo);
            this.ribbonPageGroup3.ItemLinks.Add(this.barButtonUpdater);
            this.ribbonPageGroup3.Name = "ribbonPageGroup3";
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.ItemLinks.Add(this.barStaticItemMsg);
            this.ribbonStatusBar.ItemLinks.Add(this.barEditItemProgressbar);
            this.ribbonStatusBar.ItemLinks.Add(this.barAppVersion);
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 513);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(1088, 22);
            // 
            // gcMain
            // 
            this.gcMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcMain.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.gcMain.Location = new System.Drawing.Point(0, 132);
            this.gcMain.MainView = this.gvMain;
            this.gcMain.MenuManager = this.ribbon;
            this.gcMain.Name = "gcMain";
            this.gcMain.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemButtonPreview,
            this.repositoryItemDateEdit});
            this.gcMain.Size = new System.Drawing.Size(1088, 381);
            this.gcMain.TabIndex = 2;
            this.gcMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvMain});
            // 
            // gvMain
            // 
            this.gvMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.cDocEntry,
            this.cU_PosID,
            this.cDocNum,
            this.cDocDate,
            this.cCardCode,
            this.cCardName,
            this.cU_LicTracNum,
            this.cDocCur,
            this.cTotalwoVat,
            this.cVatSum,
            this.cDocTotal,
            this.cU_Pattern,
            this.cU_Serial,
            this.cNumAtCard,
            this.cU_BillName,
            this.cU_BillEmail,
            this.cU_BillAddress,
            this.cObjType,
            this.cU_WhsCode,
            this.cUSER_CODE,
            this.cCanceled});
            this.gvMain.GridControl = this.gcMain;
            this.gvMain.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "DocNum", this.cDocNum, "Số Lượng = {0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "DocTotal", this.cDocTotal, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "VatSum", this.cVatSum, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalwoVat", this.cTotalwoVat, "{0:N0}")});
            this.gvMain.Name = "gvMain";
            this.gvMain.OptionsFind.AlwaysVisible = true;
            this.gvMain.OptionsFind.FindDelay = 500;
            this.gvMain.OptionsSelection.CheckBoxSelectorColumnWidth = 50;
            this.gvMain.OptionsSelection.MultiSelect = true;
            this.gvMain.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.gvMain.OptionsView.ColumnAutoWidth = false;
            // 
            // cDocEntry
            // 
            this.cDocEntry.Caption = "DocEntry";
            this.cDocEntry.FieldName = "DocEntry";
            this.cDocEntry.Name = "cDocEntry";
            this.cDocEntry.OptionsColumn.ReadOnly = true;
            // 
            // cU_PosID
            // 
            this.cU_PosID.Caption = "U_PosID";
            this.cU_PosID.FieldName = "U_PosID";
            this.cU_PosID.Name = "cU_PosID";
            this.cU_PosID.OptionsColumn.ReadOnly = true;
            // 
            // cDocNum
            // 
            this.cDocNum.Caption = "DocNum";
            this.cDocNum.ColumnEdit = this.repositoryItemButtonPreview;
            this.cDocNum.FieldName = "DocNum";
            this.cDocNum.Name = "cDocNum";
            this.cDocNum.OptionsColumn.ReadOnly = true;
            this.cDocNum.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
            this.cDocNum.Visible = true;
            this.cDocNum.VisibleIndex = 1;
            // 
            // repositoryItemButtonPreview
            // 
            this.repositoryItemButtonPreview.AutoHeight = false;
            this.repositoryItemButtonPreview.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Search)});
            this.repositoryItemButtonPreview.Name = "repositoryItemButtonPreview";
            this.repositoryItemButtonPreview.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.repositoryItemButtonPreview_ButtonClick);
            // 
            // cDocDate
            // 
            this.cDocDate.Caption = "DocDate";
            this.cDocDate.ColumnEdit = this.repositoryItemDateEdit;
            this.cDocDate.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.cDocDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.cDocDate.FieldName = "DocDate";
            this.cDocDate.Name = "cDocDate";
            this.cDocDate.Visible = true;
            this.cDocDate.VisibleIndex = 2;
            // 
            // repositoryItemDateEdit
            // 
            this.repositoryItemDateEdit.AutoHeight = false;
            this.repositoryItemDateEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.repositoryItemDateEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.repositoryItemDateEdit.EditFormat.FormatString = "dd.MM.yyyy";
            this.repositoryItemDateEdit.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.repositoryItemDateEdit.Mask.EditMask = "dd.MM.yyyy";
            this.repositoryItemDateEdit.Name = "repositoryItemDateEdit";
            this.repositoryItemDateEdit.EditValueChanged += new System.EventHandler(this.repositoryItemDateEdit_EditValueChanged);
            // 
            // cCardCode
            // 
            this.cCardCode.Caption = "CardCode";
            this.cCardCode.FieldName = "CardCode";
            this.cCardCode.Name = "cCardCode";
            this.cCardCode.OptionsColumn.ReadOnly = true;
            this.cCardCode.Visible = true;
            this.cCardCode.VisibleIndex = 3;
            // 
            // cCardName
            // 
            this.cCardName.Caption = "CardName";
            this.cCardName.FieldName = "CardName";
            this.cCardName.Name = "cCardName";
            this.cCardName.OptionsColumn.ReadOnly = true;
            this.cCardName.Visible = true;
            this.cCardName.VisibleIndex = 4;
            // 
            // cU_LicTracNum
            // 
            this.cU_LicTracNum.Caption = "LicTracNum";
            this.cU_LicTracNum.FieldName = "U_LicTracNum";
            this.cU_LicTracNum.Name = "cU_LicTracNum";
            this.cU_LicTracNum.OptionsColumn.ReadOnly = true;
            this.cU_LicTracNum.Visible = true;
            this.cU_LicTracNum.VisibleIndex = 5;
            // 
            // cDocCur
            // 
            this.cDocCur.Caption = "DocCur";
            this.cDocCur.FieldName = "DocCur";
            this.cDocCur.Name = "cDocCur";
            this.cDocCur.OptionsColumn.ReadOnly = true;
            this.cDocCur.Visible = true;
            this.cDocCur.VisibleIndex = 6;
            // 
            // cTotalwoVat
            // 
            this.cTotalwoVat.Caption = "DocTotalWithoutTax";
            this.cTotalwoVat.DisplayFormat.FormatString = "N0";
            this.cTotalwoVat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.cTotalwoVat.FieldName = "TotalwoVat";
            this.cTotalwoVat.Name = "cTotalwoVat";
            this.cTotalwoVat.OptionsColumn.ReadOnly = true;
            this.cTotalwoVat.Visible = true;
            this.cTotalwoVat.VisibleIndex = 7;
            // 
            // cVatSum
            // 
            this.cVatSum.Caption = "TaxTotal";
            this.cVatSum.DisplayFormat.FormatString = "N0";
            this.cVatSum.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.cVatSum.FieldName = "VatSum";
            this.cVatSum.Name = "cVatSum";
            this.cVatSum.OptionsColumn.ReadOnly = true;
            this.cVatSum.Visible = true;
            this.cVatSum.VisibleIndex = 8;
            // 
            // cDocTotal
            // 
            this.cDocTotal.Caption = "DocTotal";
            this.cDocTotal.DisplayFormat.FormatString = "N0";
            this.cDocTotal.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.cDocTotal.FieldName = "DocTotal";
            this.cDocTotal.Name = "cDocTotal";
            this.cDocTotal.OptionsColumn.ReadOnly = true;
            this.cDocTotal.Visible = true;
            this.cDocTotal.VisibleIndex = 9;
            // 
            // cU_Pattern
            // 
            this.cU_Pattern.Caption = "U_Pattern";
            this.cU_Pattern.FieldName = "U_Pattern";
            this.cU_Pattern.Name = "cU_Pattern";
            this.cU_Pattern.OptionsColumn.ReadOnly = true;
            // 
            // cU_Serial
            // 
            this.cU_Serial.Caption = "U_Serial";
            this.cU_Serial.FieldName = "U_Serial";
            this.cU_Serial.Name = "cU_Serial";
            this.cU_Serial.OptionsColumn.ReadOnly = true;
            // 
            // cNumAtCard
            // 
            this.cNumAtCard.Caption = "Invoice No";
            this.cNumAtCard.FieldName = "NumAtCard";
            this.cNumAtCard.Name = "cNumAtCard";
            this.cNumAtCard.OptionsColumn.ReadOnly = true;
            this.cNumAtCard.Visible = true;
            this.cNumAtCard.VisibleIndex = 10;
            // 
            // cU_BillName
            // 
            this.cU_BillName.Caption = "BillName";
            this.cU_BillName.FieldName = "U_BillName";
            this.cU_BillName.Name = "cU_BillName";
            this.cU_BillName.OptionsColumn.ReadOnly = true;
            this.cU_BillName.Visible = true;
            this.cU_BillName.VisibleIndex = 11;
            // 
            // cU_BillEmail
            // 
            this.cU_BillEmail.Caption = "BillEmail";
            this.cU_BillEmail.FieldName = "U_BillEmail";
            this.cU_BillEmail.Name = "cU_BillEmail";
            this.cU_BillEmail.OptionsColumn.ReadOnly = true;
            this.cU_BillEmail.Visible = true;
            this.cU_BillEmail.VisibleIndex = 12;
            // 
            // cU_BillAddress
            // 
            this.cU_BillAddress.Caption = "BillAddress";
            this.cU_BillAddress.FieldName = "U_BillAddress";
            this.cU_BillAddress.Name = "cU_BillAddress";
            this.cU_BillAddress.OptionsColumn.ReadOnly = true;
            this.cU_BillAddress.Visible = true;
            this.cU_BillAddress.VisibleIndex = 13;
            // 
            // cObjType
            // 
            this.cObjType.Caption = "ObjType";
            this.cObjType.FieldName = "ObjType";
            this.cObjType.Name = "cObjType";
            this.cObjType.OptionsColumn.ReadOnly = true;
            this.cObjType.Visible = true;
            this.cObjType.VisibleIndex = 14;
            // 
            // cU_WhsCode
            // 
            this.cU_WhsCode.Caption = "WhsCode";
            this.cU_WhsCode.FieldName = "U_WhsCode";
            this.cU_WhsCode.Name = "cU_WhsCode";
            this.cU_WhsCode.OptionsColumn.ReadOnly = true;
            this.cU_WhsCode.Visible = true;
            this.cU_WhsCode.VisibleIndex = 16;
            // 
            // cUSER_CODE
            // 
            this.cUSER_CODE.Caption = "UserSign";
            this.cUSER_CODE.FieldName = "USER_CODE";
            this.cUSER_CODE.Name = "cUSER_CODE";
            this.cUSER_CODE.Visible = true;
            this.cUSER_CODE.VisibleIndex = 15;
            // 
            // cCanceled
            // 
            this.cCanceled.Caption = "CANCELED";
            this.cCanceled.FieldName = "DocCanceled";
            this.cCanceled.Name = "cCanceled";
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "DocTotal";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 7;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "DocTotal";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 7;
            // 
            // frmSInvoice
            // 
            this.AllowFormGlass = DevExpress.Utils.DefaultBoolean.True;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1088, 535);
            this.Controls.Add(this.gcMain);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Shadow;
            this.IconOptions.Icon = ((System.Drawing.Icon)(resources.GetObject("frmSInvoice.IconOptions.Icon")));
            this.Name = "frmSInvoice";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "VStar-SInvoice";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmSInvoice_FormClosed);
            this.Load += new System.EventHandler(this.frmSInvoice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemProgressBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.BarButtonItem barButtonItemRefresh;
        private DevExpress.XtraGrid.GridControl gcMain;
        private DevExpress.XtraGrid.Views.Grid.GridView gvMain;
        private DevExpress.XtraBars.BarButtonItem barButtonCreateMergeInvoice;
        private DevExpress.XtraBars.BarButtonItem barButtonItemCancelInvoice;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.BarButtonItem barButtonItemGetConvertedInvoice;
        private DevExpress.XtraBars.BarButtonItem barButtonItemGetInvoiceFile;
        private DevExpress.XtraBars.BarButtonItem barButtonItemCompanyInfo;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup3;
        private DevExpress.XtraBars.BarStaticItem barStaticItemMsg;
        private DevExpress.XtraGrid.Columns.GridColumn cDocEntry;
        private DevExpress.XtraGrid.Columns.GridColumn cDocNum;
        private DevExpress.XtraGrid.Columns.GridColumn cDocDate;
        private DevExpress.XtraGrid.Columns.GridColumn cCardCode;
        private DevExpress.XtraGrid.Columns.GridColumn cCardName;
        private DevExpress.XtraGrid.Columns.GridColumn cDocCur;
        private DevExpress.XtraGrid.Columns.GridColumn cDocTotal;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn cVatSum;
        private DevExpress.XtraGrid.Columns.GridColumn cU_Pattern;
        private DevExpress.XtraGrid.Columns.GridColumn cU_Serial;
        private DevExpress.XtraGrid.Columns.GridColumn cNumAtCard;
        private DevExpress.XtraGrid.Columns.GridColumn cU_PosID;
        private DevExpress.XtraGrid.Columns.GridColumn cU_LicTracNum;
        private DevExpress.XtraGrid.Columns.GridColumn cU_BillName;
        private DevExpress.XtraGrid.Columns.GridColumn cU_BillEmail;
        private DevExpress.XtraGrid.Columns.GridColumn cU_BillAddress;
        private DevExpress.XtraGrid.Columns.GridColumn cObjType;
        private DevExpress.XtraBars.BarEditItem barEditItemProgressbar;
        private DevExpress.XtraEditors.Repository.RepositoryItemProgressBar repositoryItemProgressBar1;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraBars.BarButtonItem barButtonItem2;
        private DevExpress.XtraBars.BarButtonItem barButtonItemView;
        private DevExpress.XtraBars.BarButtonItem barButtonUpdater;
        private DevExpress.XtraBars.BarButtonItem barButtonItemConfig;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup4;
        private DevExpress.XtraGrid.Columns.GridColumn cU_WhsCode;
        private DevExpress.XtraBars.BarButtonItem barButtonExportExcel;
        private DevExpress.XtraGrid.Columns.GridColumn cTotalwoVat;
        private DevExpress.XtraGrid.Columns.GridColumn cUSER_CODE;
        private DevExpress.XtraGrid.Columns.GridColumn cCanceled;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonPreview;
        private DevExpress.XtraBars.BarButtonItem barButtonDeleteLst;
        private DevExpress.XtraBars.BarButtonItem barButtonVoidTemplate;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup5;
        private DevExpress.XtraBars.BarButtonItem barButtonGetInvoiceList;
        private DevExpress.XtraBars.BarButtonItem barButtonCreateSplitInvoice;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit;
        private DevExpress.XtraBars.BarButtonItem barButtonCreateTransferInvoice;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup6;
        private DevExpress.XtraBars.BarStaticItem barAppVersion;
    }
}