using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using SINVOICE.Extensions;
using SINVOICE.Factory;
using SINVOICE.Models;
using SINVOICE.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;


namespace SINVOICE
{
    public delegate void ReloadGridControlDelegate(IEnumerable<Oinv> document, string invoiceType);
    public partial class frmSInvoice : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        #region Declare Variables
        RestApiServices restApiServices = new RestApiServices();
        public CompanyInfoModel CompanyInfo { get; set; }
        public SInvoiceModel SInvConfig { get; set; }
        public string TransactionUuid { get; set; }
        public string InvoiceType { get; set; }
        public ConfigModel Config { get; set; }
        public System.Windows.Forms.Timer t1 { get; set; }

        private ISapFactory sapFactory;
        #endregion

        public frmSInvoice()
        {
            InitializeComponent();

            sapFactory = My.SapFactory;
        }

        private void barButtonItemAR_ItemClick(object sender, ItemClickEventArgs e)
        {
            LoadData();
        }

        private void LoadCompanyInfo()
        {
            if (CompanyInfo == null)
            {
                CompanyInfo = sapFactory.GetCompanyInfo();
                CompanyInfo.IntrntAdrs = sapFactory.GetWebSite();
            }
            if (CompanyInfo != null)
            {
                barStaticItemMsg.Caption = "Message: " + CompanyInfo.CompnyName;
            }

            //if (SInvConfig == null)
            //    SInvConfig = SapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "INV").FirstOrDefault();

            if (SInvConfig == null)
            {
                SInvConfig = sapFactory.GetSInvoiceInfo();
                if (SInvConfig == null)
                {
                    XtraMessageBox.Show("Can't find SInvoice Config data.", "System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (restApiServices == null)
                    {
                        restApiServices = new RestApiServices(SInvConfig.U_Link, SInvConfig.U_User, SInvConfig.U_Pass);
                    }
                    else
                    {
                        restApiServices.RootUrl = SInvConfig.U_Link;
                        restApiServices.PublicKey = SInvConfig.U_User;
                        restApiServices.SecretKey = SInvConfig.U_Pass;
                    }
                }
            }
        }

        private void LoadData()
        {
            var dataSource = sapFactory.GetCreateDocument();
            gcMain.DataSource = dataSource;
            gvMain.ExpandAllGroups();
            gvMain.BestFitColumns();
        }

        private void LoadDataCanceled()
        {
            var dataSource = sapFactory.GetCanceledDocument();
            gcMain.DataSource = dataSource;
            gvMain.ExpandAllGroups();
            gvMain.BestFitColumns();
        }

        private void frmSInvoice_Load(object sender, EventArgs e)
        {
            LoadCompanyInfo();
            EnableRibbonControl(Utils.InvoiceType);
            this.Text = sapFactory.GetDatabaseName() + " - SInvoice";
            barAppVersion.Caption = $"{Application.ProductVersion}";
            TransactionUuid = Guid.NewGuid().ToString();
            Config = Utils.GetConfig();
            if (Config != null)
            {
                ////t1 = new System.Windows.Forms.Timer();
                ////t1.Interval = Config.TimeSync * 1000 * 60;
                ////t1.Enabled = true;
                ////if (t1.Interval > 0)
                ////    t1.Start();
                ////t1.Tick += T1_Tick;
            }
        }

        //private async void T1_Tick(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        //if (Config != null && Utils.isAutoRun != true)
        //        //{
        //        //    //SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
        //        //    Config = Utils.GetConfig();

        //        //    if (Config.IsSyncCreateARInvoice)
        //        //    {
        //        //        Utils.isAutoRun = true;
        //        //        AutoLoadGridControl("01");
        //        //        barButtonItemCreateInvoice_ItemClick(null, null);

        //        //        AutoLoadGridControl("02");
        //        //        barButtonItemCreateInvoice_ItemClick(null, null);
        //        //        Utils.isAutoRun = false;
        //        //    }
        //        //    if (Config.IsSyncCreateARCreditMemo)
        //        //    {
        //        //        Utils.isAutoRun = true;
        //        //        AutoLoadGridControl("03");
        //        //        barButtonItemCreateInvoice_ItemClick(null, null);
        //        //        Utils.isAutoRun = false;
        //        //    }
        //        //    if (Config.IsSyncCancelARInvoice)
        //        //    {
        //        //        Utils.isAutoRun = true;
        //        //        AutoLoadGridControl("05");
        //        //        barButtonItemCancelInvoice_ItemClick(null, null);
        //        //        AutoLoadGridControl("06");
        //        //        barButtonItemCancelInvoice_ItemClick(null, null);
        //        //        Utils.isAutoRun = false;
        //        //    }
        //        //    if (Config.IsSyncCancelARCreditMemo)
        //        //    {
        //        //        Utils.isAutoRun = true;
        //        //        AutoLoadGridControl("07");
        //        //        barButtonItemCancelInvoice_ItemClick(null, null);
        //        //        Utils.isAutoRun = false;
        //        //    }
        //        //    //SplashScreenManager.CloseForm(false, 0, this);
        //        //}
        //    }
        //    catch (Exception ex)
        //    {
        //        //SplashScreenManager.CloseForm(false, 0, this);
        //        barStaticItemMsg.Caption = $"ERROR : {ex.Message}";

        //    }
        //    finally
        //    {
        //        //SplashScreenManager.CloseForm(false, 0, this);
        //        Utils.isAutoRun = false;
        //    }
        //}

        private void barButtonItemCompanyInfo_ItemClick(object sender, ItemClickEventArgs e)
        {
            //try
            //{
            //    string s =  await restApiServices.GetMetaDataAsync("0100109106-642", "03XKNB0/001");
            //}
            //catch { }

            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"Công ty: {CompanyInfo.CompnyName}");
            stringBuilder.AppendLine($"Địa chỉ : {CompanyInfo.Manager}");
            stringBuilder.AppendLine($"Mã số thuế : {CompanyInfo.TaxIdNum}");
            stringBuilder.AppendLine($"Số điện thoại : {CompanyInfo.Phone1}");
            stringBuilder.AppendLine($"Số Tài khoản : {CompanyInfo.DflBnkAcct}");
            stringBuilder.AppendLine($"Ngân Hàng : {CompanyInfo.DflBranch}");
            stringBuilder.AppendLine($"Website : {CompanyInfo.IntrntAdrs}");
            stringBuilder.AppendLine($"Fax : {CompanyInfo.Fax}");
            stringBuilder.AppendLine($"------------------------------------");
            stringBuilder.AppendLine($"Database : {sapFactory.GetDatabaseName()}");
            stringBuilder.AppendLine($"VStar SInvoice @2022 Version : {Application.ProductVersion}");
            stringBuilder.AppendLine($"Log Path : { Path.Combine(Environment.GetEnvironmentVariable("USERPROFILE"), "Downloads")}");

            //Process.Start("explorer.exe", Path.Combine(Environment.GetEnvironmentVariable("USERPROFILE"), "Downloads"));

            XtraMessageBox.Show(stringBuilder.ToString(), "Thông tin công ty", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private InvoiceModel CreateMergeinvoiceModel(CheckedModel chk)
        {
            InvoiceModel model = new InvoiceModel();
            //TransactionUuid = Guid.NewGuid().ToString();
            TransactionUuid = sapFactory.GetDatabaseName() + "_" + chk.ObjType + "_" + chk.DocEntry;
            try
            {
                if (chk.ObjType == "1250000001" || chk.ObjType == "67")
                {
                    SInvConfig = sapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "TRF").FirstOrDefault();
                }
                else
                {
                    SInvConfig = sapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "INV").FirstOrDefault();
                }

                int invoiceLineType = 1;

                DocumentModel document = null;
                model.GeneralInvoiceInfo = new GeneralInvoiceInfo();
                if (chk.ObjType == "13")
                {
                    document = sapFactory.GetAR(chk.DocEntry);
                    model.GeneralInvoiceInfo.AdjustmentType = "1";
                }

                if (chk.ObjType == "14")
                {
                    document = sapFactory.GetCR(chk.DocEntry);
                    string baseType = document.Lines.FirstOrDefault().BaseType;
                    int baseEntry = document.Lines.FirstOrDefault().BaseEntry;

                    if (baseType != "-1")
                    {
                        var originalInvoice = sapFactory.GetOriginalInvoiceInfo(baseType, baseEntry);

                        if (string.IsNullOrEmpty(originalInvoice.NumAtCard) == true || string.IsNullOrEmpty(originalInvoice.U_InvoiceIssuedDate) == true)
                        {
                            XtraMessageBox.Show("Chưa xuất hóa đơn cho đơn hàng gốc", "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                            return null;
                        }

                        model.GeneralInvoiceInfo.OriginalInvoiceId = originalInvoice.NumAtCard;
                        DateTime IssueDate = Convert.ToDateTime(originalInvoice.U_InvoiceIssuedDate);
                        originalInvoice.U_InvoiceIssuedDate = IssueDate.ToString("yyyy-MM-dd");

                        //model.GeneralInvoiceInfo.OriginalInvoiceIssueDate = originalInvoice.U_InvoiceIssuedDate;
                        model.GeneralInvoiceInfo.OriginalInvoiceIssueDate = ConvertDatetimeToUnixTimeStamp(IssueDate).ToString();
                        model.GeneralInvoiceInfo.AdditionalReferenceDate = ConvertDatetimeToUnixTimeStamp(document.Header.DocDate).ToString();
                        model.GeneralInvoiceInfo.AdditionalReferenceDesc = "Điều Chỉnh " + originalInvoice.NumAtCard;
                        model.GeneralInvoiceInfo.AdjustmentType = "5";
                        model.GeneralInvoiceInfo.AdjustmentInvoiceType = "1";
                    }
                    else
                    {
                        model.GeneralInvoiceInfo.AdjustmentType = "1";
                        invoiceLineType = 3;
                    }

                }

                if (chk.ObjType == "19")
                {
                    document = sapFactory.GetAP(chk.DocEntry);
                    model.GeneralInvoiceInfo.AdjustmentType = "1";
                }

                if (chk.ObjType == "1250000001")
                {
                    document = sapFactory.GetTQ(chk.DocEntry);
                    model.GeneralInvoiceInfo.AdjustmentType = "1";
                }
                if (chk.ObjType == "67")
                {
                    document = sapFactory.GetTR(chk.DocEntry);
                    model.GeneralInvoiceInfo.AdjustmentType = "1";
                }

                if (document == null)
                    return model;

                DateTime CurrentDate = sapFactory.GetCurrentDateTime();

                model.GeneralInvoiceInfo.InvoiceIssuedDate = ConverttoMilliseconds(CurrentDate).ToString();
                //if (Utils.GetConfig().AllowIssueBackDate)
                //{
                //    DateTime IssueDate = Convert.ToDateTime(chk.IssueDate);
                //    if (CurrentDate.ToString("yyyy-MM-dd") != IssueDate.ToString("yyyy-MM-dd"))
                //    {
                //        DateTime InvoiceDate = new DateTime(IssueDate.Year, IssueDate.Month, IssueDate.Day, 23, 59, 59, 99);
                //        var dateTimeOffset = new DateTimeOffset(InvoiceDate);

                //        model.GeneralInvoiceInfo.InvoiceIssuedDate = dateTimeOffset.ToUniversalTime().ToString("s");
                //    }
                //}
                chk.IssueDate = CurrentDate;
                model.GeneralInvoiceInfo.InvoiceType = "1";
                model.GeneralInvoiceInfo.TemplateCode = SInvConfig.U_Pattern;
                model.GeneralInvoiceInfo.InvoiceSeries = SInvConfig.U_Serial;
                model.GeneralInvoiceInfo.TransactionUuid = this.TransactionUuid;
                model.GeneralInvoiceInfo.PaymentStatus = true;
                model.GeneralInvoiceInfo.CusGetInvoiceRight = true;
                model.GeneralInvoiceInfo.CurrencyCode = document.Header.DocCur;

                BuyerInfo buyer = new BuyerInfo();
                buyer.BuyerEmail = document.Header.U_BillEmail;
                if (chk.ObjType == "13" || chk.ObjType == "14" || chk.ObjType == "19")
                {
                    buyer.BuyerName = document.Header.U_ContactPerson;
                }
                if (!document.Header.U_LicTracNum.Contains("xxxx"))
                {
                    buyer.BuyerTaxCode = document.Header.U_LicTracNum;
                    buyer.BuyerLegalName = document.Header.U_BillName;
                } 
                else
                {
                    
                    buyer.BuyerName = document.Header.U_BillName;
                }    
                    

                buyer.BuyerAddressLine = document.Header.U_BillAddress;
                

                
                if (chk.ObjType == "1250000001" || chk.ObjType == "67")
                {
                    buyer.BuyerName = string.Empty;// SapFactory.GetDeliveryManName(document.Header.U_giaonhan);
                }

                string Mobile = string.Empty;
                try
                {
                    if (document.Header.U_ContactPhone != null)
                    {
                        Mobile = document.Header.U_ContactPhone.Trim().Replace(" ", string.Empty).Replace("-", string.Empty);
                    }
                }
                catch
                {
                    Mobile = string.Empty;
                }
                buyer.BuyerPhoneNumber = Mobile;
                model.BuyerInfo = buyer;

                SellerInfo SellerInfo = new SellerInfo();
                SellerInfo.SellerBankAccount = CompanyInfo.DflBnkAcct;
                SellerInfo.SellerBankName = CompanyInfo.DflBranch;
                SellerInfo.SellerWebsite = CompanyInfo.IntrntAdrs;
                SellerInfo.SellerFaxNumber = CompanyInfo.Fax;
                SellerInfo.SellerEmail = CompanyInfo.E_Mail;
                SellerInfo.SellerLegalName = CompanyInfo.PrintHeadr;
                SellerInfo.SellerPhoneNumber = CompanyInfo.Phone1;
                SellerInfo.SellerAddressLine = CompanyInfo.Manager;
                SellerInfo.SellerTaxCode = CompanyInfo.TaxIdNum;

                model.SellerInfo = SellerInfo;

                model.MetaData = new List<MetaData>();

                if (chk.ObjType == "13" || chk.ObjType == "14" || chk.ObjType == "19")
                {
                    MetaData metadata = new MetaData();
                    metadata.KeyLabel = "Ghi chú";
                    metadata.KeyTag = "invoiceNote";
                    metadata.ValueType = "text";
                    if (string.IsNullOrEmpty(document.Header.Comments))
                        metadata.StringValue = string.Empty;
                    else
                        metadata.StringValue = document.Header.Comments.ToString();
                    model.MetaData.Add(metadata);

                }
                if (chk.ObjType == "1250000001" || chk.ObjType == "67")
                {
                   // MetaData metadata = new MetaData();
                    //metadata.KeyLabel = "Căn cứ lệnh điều động số";
                    //metadata.KeyTag = "economicContractNo";
                    //metadata.ValueType = "text";
                    //if (string.IsNullOrEmpty(document.Header.U_economicContractNo))
                    //    metadata.StringValue = string.Empty;
                    //else
                    //    metadata.StringValue = document.Header.U_economicContractNo.ToString();

                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "Ngày tháng năm";
                    //metadata.KeyTag = "commandDate";
                    //metadata.ValueType = "date";
                    //metadata.DateValue = document.Header.DocDate.ToString("yyyy-MM-dd");
                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "về việc";
                    //metadata.KeyTag = "commandDes";
                    //metadata.ValueType = "text";
                    //if (string.IsNullOrEmpty(document.Header.Comments))
                    //    metadata.StringValue = string.Empty;
                    //else
                    //    metadata.StringValue = document.Header.Comments.ToString();
                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "Hợp đồng số";
                    //metadata.KeyTag = "contractNo";
                    //metadata.ValueType = "text";
                    //if (string.IsNullOrEmpty(document.Header.U_contractNo))
                    //    metadata.StringValue = string.Empty;
                    //else
                    //    metadata.StringValue = document.Header.U_contractNo.ToString();
                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "Phương tiện vận chuyển";
                    //metadata.KeyTag = "vehicle";
                    //metadata.ValueType = "text";
                    //if (string.IsNullOrEmpty(document.Header.U_vehicle))
                    //    metadata.StringValue = string.Empty;
                    //else
                    //    metadata.StringValue = document.Header.U_vehicle.ToString();
                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "Xuất tại kho";
                    //metadata.KeyTag = "exportAt";
                    //metadata.ValueType = "text";
                    //metadata.StringValue = sapFactory.GetWhsName(document.Header.Filler);
                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "Mã kho xuất";
                    //metadata.KeyTag = "exportAtNo";
                    //metadata.ValueType = "text";
                    //metadata.StringValue = document.Header.Filler;
                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "Nhập tại kho";
                    //metadata.KeyTag = "importAt";
                    //metadata.ValueType = "text";
                    //metadata.StringValue = sapFactory.GetWhsName(document.Header.ToWhsCode);
                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "Mã kho Nhập";
                    //metadata.KeyTag = "importAtNo";
                    //metadata.ValueType = "text";
                    //metadata.StringValue = document.Header.ToWhsCode;
                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "Số xe";
                    //metadata.KeyTag = "vehicleNo";
                    //metadata.ValueType = "text";
                    //if (string.IsNullOrEmpty(document.Header.U_vehicleNo))
                    //    metadata.StringValue = string.Empty;
                    //else
                    //    metadata.StringValue = document.Header.U_vehicleNo.ToString();
                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "Xuất ngày";
                    //metadata.KeyTag = "commandDateStrEx";
                    //metadata.ValueType = "text";
                    //metadata.DateValue = document.Header.DocDate.ToString("yyyy-MM-dd");
                    //model.MetaData.Add(metadata);

                    //metadata = new MetaData();
                    //metadata.KeyLabel = "Của";
                    //metadata.KeyTag = "commandOf";
                    //metadata.ValueType = "text";
                    //metadata.DateValue = document.Header.U_commandOf;
                    //model.MetaData.Add(metadata);
                }

                model.Payments = new List<Payment>();
                model.Payments.Add(new Payment { PaymentMethodName = document.Header.U_HinhThucThanhToan });

                if (document.Header.DocRate == 0)
                    document.Header.DocRate = 1;

                int RoundingNum = 0;
                if (document.Header.DocCur != "VND")
                    RoundingNum = 2;
                ////////////////////////////////////////////////////////////////////////////////////////
                double TotalDiscount = (100 - document.Header.DiscPrcnt) / 100;
                model.ItemInfo = new List<ItemInfo>();
                foreach (var line in document.Lines)
                {
                    if (document.Header.DocType == "S" && line.LineTotal == 0)
                    {
                        continue;
                    }
                    ItemInfo item = new ItemInfo();

                    item.Discount = line.DiscPrcnt;
                    item.Selection = invoiceLineType;

                    if (document.Header.DocType == "S" && line.LineTotal != 0)
                    {
                        item.UnitName = " ";
                        item.Quantity = 1;
                        item.UnitPrice = line.LineTotal;
                        item.ItemDiscount = 0;
                        item.Selection = 4;
                    }
                    else
                    {
                        item.ItemCode = line.ItemCode;
                        item.Quantity = line.Quantity;
                        item.UnitName = line.unitMsr;
                        item.UnitPrice = line.LineTotal/line.Quantity;
                    }

                    item.TaxPercentage = sapFactory.GetVatPrcnt(line.VatGroup);
                    if (line.VatSum != 0)
                        line.VatPrcnt = line.VatPrcnt;

                    item.TaxAmount =line.VatSum;
                    item.ItemName = line.Dscription;
                    item.LineNumber = line.LineNum;

                    if (chk.ObjType == "14")
                    {
                        item.AdjustmentTaxAmount = item.TaxAmount;
                        item.IsIncreaseItem = false;
                    }
                    if (chk.ObjType == "1250000001" || chk.ObjType == "67")
                    {
                        //item.ItemNote = line.ItemCode;
                        item.UnitPrice = 0;
                        line.LineTotal = 0;
                        item.TaxAmount = 0;
                        item.ItemDiscount = 0;
                    }
                    //item.ItemDiscount = Math.Round((line.PriceBefDi * line.Quantity) - line.LineTotal, 0, MidpointRounding.AwayFromZero);
                    item.ItemTotalAmountWithoutTax = Math.Round((double)item.UnitPrice * (double)item.Quantity, RoundingNum, MidpointRounding.AwayFromZero);
                    item.ItemTotalAmountWithTax = item.ItemTotalAmountWithoutTax + item.TaxAmount;
                    item.ItemTotalAmountAfterDiscount = Math.Round(item.ItemTotalAmountWithoutTax - item.ItemDiscount, RoundingNum, MidpointRounding.AwayFromZero);

                    // final 
                    item.UnitPrice = Math.Round((double)item.UnitPrice / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);
                    item.ItemDiscount = Math.Round(item.ItemDiscount / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);
                    item.TaxAmount = Math.Round(item.TaxAmount / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);
                    item.ItemTotalAmountWithTax = Math.Round(item.ItemTotalAmountWithTax / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);
                    item.ItemTotalAmountWithoutTax = item.ItemTotalAmountWithTax - item.TaxAmount;
                    item.ItemTotalAmountAfterDiscount = Math.Round(item.ItemTotalAmountAfterDiscount / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);

                    //new round
                    //item.UnitPrice = Math.Round((double)(item.ItemTotalAmountWithoutTax / item.Quantity), RoundingNum, MidpointRounding.AwayFromZero);

                    if (document.Header.DocType == "S" && line.LineTotal != 0)
                    {
                        item.UnitName = " ";
                        item.Quantity = null;
                        item.UnitPrice = null;
                        item.ItemDiscount = 0;
                        item.Selection = 4;
                    }

                    model.ItemInfo.Add(item);
                }


                foreach (var line in document.Lines)
                {
                    if (document.Header.DocType == "S" && line.LineTotal == 0)
                    {
                        model.ItemInfo.Add(new ItemInfo
                        {
                            LineNumber = line.LineNum,
                            Selection = 2,
                            ItemName = line.Dscription
                        });
                    }
                }


                // Add Line Text
                if (document.Lines10 != null && document.Lines10.Any())
                {
                    for (int i = 0; i < document.Lines10.Count(); i++)
                    {
                        var line = document.Lines10.ToList()[i];
                        model.ItemInfo.Add(new ItemInfo
                        {
                            LineNumber = line.AftLineNum,
                            Selection = 2,
                            ItemName = line.LineText
                        });
                    }
                }


                var items = model.ItemInfo.OrderBy(x => x.LineNumber).ToList();
                int j = 0;
                foreach (var item in items)
                {
                    item.LineNumber = j;
                    j++;
                }
                model.ItemInfo = items;

                model.SummarizeInfo = new SummarizeInfo();

                //Tổng Line
                model.SummarizeInfo.SumOfTotalLineAmountWithoutTax = Math.Round(model.ItemInfo.Sum(x => x.ItemTotalAmountWithoutTax), RoundingNum, MidpointRounding.AwayFromZero); ;

                model.SummarizeInfo.TotalTaxAmount = Math.Round(model.ItemInfo.Sum(x => x.TaxAmount), RoundingNum, MidpointRounding.AwayFromZero); ;
                //if (Math.Abs(model.SummarizeInfo.TotalTaxAmount - document.Header.VatSum) <= 1)
                //    model.SummarizeInfo.TotalTaxAmount = document.Header.VatSum;

                model.SummarizeInfo.TotalAmountWithoutTax = Math.Round(model.ItemInfo.Sum(x => x.ItemTotalAmountWithTax) - model.SummarizeInfo.TotalTaxAmount, RoundingNum, MidpointRounding.AwayFromZero);
                model.SummarizeInfo.TotalAmountWithTax = Math.Round(model.ItemInfo.Sum(x => x.ItemTotalAmountWithTax), RoundingNum, MidpointRounding.AwayFromZero);
                //if (Math.Abs(model.SummarizeInfo.TotalAmountWithTax - document.Header.DocTotal) <= 1)
                //    model.SummarizeInfo.TotalAmountWithTax = document.Header.DocTotal;

                model.SummarizeInfo.TotalAmountWithTaxInWords = Utils.NumberToWords(model.SummarizeInfo.TotalAmountWithTax, model.GeneralInvoiceInfo.CurrencyCode);
                model.SummarizeInfo.TotalAmountAfterDiscount = Math.Round(model.ItemInfo.Sum(x => x.ItemTotalAmountAfterDiscount), RoundingNum, MidpointRounding.AwayFromZero);
                //model.SummarizeInfo.DiscountAmount = Math.Round(model.ItemInfo.Sum(x => x.ItemDiscount), RoundingNum, MidpointRounding.AwayFromZero);

                model.SummarizeInfo.IsDiscountAmtPos = true;
                model.SummarizeInfo.IsTotalAmountPos = true;
                model.SummarizeInfo.IsTotalAmtWithoutTaxPos = true;
                model.SummarizeInfo.IsTotalTaxAmountPos = true;

                // Tách thuế thành nhiều line (nếu có)
                var vatLines = document.Lines.Select(x => x.VatGroup).Distinct();
                model.TaxBreakdowns = new List<TaxBreakdown>();
                foreach (var vatLine in vatLines)
                {
                    TaxBreakdown taxBreakdown = new TaxBreakdown();
                    taxBreakdown.TaxPercentage = sapFactory.GetVatPrcnt(vatLine);
                    taxBreakdown.TaxAmount = Math.Round(model.ItemInfo.Where(x => x.TaxPercentage == taxBreakdown.TaxPercentage).Sum(x => x.TaxAmount), RoundingNum, MidpointRounding.AwayFromZero); ;
                    taxBreakdown.TaxableAmount = Math.Round(model.ItemInfo.Where(x => x.TaxPercentage == taxBreakdown.TaxPercentage).Sum(x => x.ItemTotalAmountWithTax) - taxBreakdown.TaxAmount, RoundingNum, MidpointRounding.AwayFromZero); ;
                    model.TaxBreakdowns.Add(taxBreakdown);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
            return model;
        }

        private InvoiceModel CreateSplitinvoiceModel(CheckedModel chk)
        {
            InvoiceModel model = new InvoiceModel();
            //TransactionUuid = Guid.NewGuid().ToString();
            TransactionUuid = sapFactory.GetDatabaseName() + "_" + chk.ObjType + "_" + chk.DocEntry;
            try
            {
                if (chk.ObjType == "1250000001" || chk.ObjType == "67")
                {
                    SInvConfig = sapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "TRF").FirstOrDefault();
                }
                else
                {
                    SInvConfig = sapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "INV").FirstOrDefault();
                }

                int invoiceLineType = 1;

                DocumentModel document = null;
                model.GeneralInvoiceInfo = new GeneralInvoiceInfo();
                if (chk.ObjType == "13")
                {
                    document = sapFactory.GetAR(chk.DocEntry);
                    model.GeneralInvoiceInfo.AdjustmentType = "1";
                }

                if (chk.ObjType == "14")
                {
                    document = sapFactory.GetCR(chk.DocEntry);
                    string baseType = document.Lines.FirstOrDefault().BaseType;
                    int baseEntry = document.Lines.FirstOrDefault().BaseEntry;

                    if (baseType != "-1")
                    {
                        var originalInvoice = sapFactory.GetOriginalInvoiceInfo(baseType, baseEntry);
                        if (string.IsNullOrEmpty(originalInvoice.NumAtCard) == true || string.IsNullOrEmpty(originalInvoice.U_InvoiceIssuedDate) == true)
                        {
                            XtraMessageBox.Show("Chưa xuất hóa đơn cho đơn hàng gốc", "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                            return null;
                        }
                        model.GeneralInvoiceInfo.OriginalInvoiceId = originalInvoice.NumAtCard;
                        DateTime U_IssueDate = Convert.ToDateTime(originalInvoice.U_InvoiceIssuedDate);
                        originalInvoice.U_InvoiceIssuedDate = U_IssueDate.ToString("yyyy-MM-dd");

                        //model.GeneralInvoiceInfo.OriginalInvoiceIssueDate = originalInvoice.U_InvoiceIssuedDate;
                        model.GeneralInvoiceInfo.OriginalInvoiceIssueDate = originalInvoice.TaxDate.ToString("yyyy-MM-dd");
                        model.GeneralInvoiceInfo.AdditionalReferenceDate = document.Header.DocDate.ToString("yyyy-MM-dd");
                        model.GeneralInvoiceInfo.AdditionalReferenceDesc = "Điều Chỉnh " + originalInvoice.NumAtCard;
                        model.GeneralInvoiceInfo.AdjustmentType = "5";
                        model.GeneralInvoiceInfo.AdjustmentInvoiceType = "1";
                    }
                    else
                    {
                        model.GeneralInvoiceInfo.AdjustmentType = "1";
                        invoiceLineType = 3;
                    }
                }

                if (chk.ObjType == "19")
                {
                    document = sapFactory.GetAP(chk.DocEntry);
                    model.GeneralInvoiceInfo.AdjustmentType = "1";
                }

                if (chk.ObjType == "1250000001")
                {
                    document = sapFactory.GetTQ(chk.DocEntry);
                    model.GeneralInvoiceInfo.AdjustmentType = "1";
                }
                if (chk.ObjType == "67")
                {
                    document = sapFactory.GetTR(chk.DocEntry);
                    model.GeneralInvoiceInfo.AdjustmentType = "1";
                }

                if (document == null)
                    return model;

                DateTime CurrentDate = sapFactory.GetCurrentDateTime();
                model.GeneralInvoiceInfo.InvoiceIssuedDate = CurrentDate.ToUniversalTime().ToString("s");
                if (Utils.GetConfig().AllowIssueBackDate)
                {
                    DateTime IssueDate = Convert.ToDateTime(chk.IssueDate);
                    if (CurrentDate.ToString("yyyy-MM-dd") != IssueDate.ToString("yyyy-MM-dd"))
                    {
                        DateTime InvoiceDate = new DateTime(IssueDate.Year, IssueDate.Month, IssueDate.Day, 23, 59, 59, 99);
                        var dateTimeOffset = new DateTimeOffset(InvoiceDate);

                        model.GeneralInvoiceInfo.InvoiceIssuedDate = dateTimeOffset.ToUniversalTime().ToString("s");
                    }
                }

                model.GeneralInvoiceInfo.InvoiceType = SInvConfig.U_Pattern.Substring(0, 6);
                model.GeneralInvoiceInfo.TemplateCode = SInvConfig.U_Pattern;
                model.GeneralInvoiceInfo.InvoiceSeries = SInvConfig.U_Serial;
                model.GeneralInvoiceInfo.TransactionUuid = this.TransactionUuid;
                model.GeneralInvoiceInfo.PaymentStatus = true;
                model.GeneralInvoiceInfo.CusGetInvoiceRight = true;
                model.GeneralInvoiceInfo.CurrencyCode = document.Header.DocCur;


                BuyerInfo buyer = new BuyerInfo();
                buyer.BuyerEmail = document.Header.U_BillEmail;
                buyer.BuyerTaxCode = document.Header.U_LicTracNum;
                buyer.BuyerAddressLine = document.Header.U_BillAddress;
                buyer.BuyerLegalName = document.Header.U_BillName;

                if (chk.ObjType == "13" || chk.ObjType == "14" || chk.ObjType == "19")
                {
                    buyer.BuyerName = document.Header.U_ContactPerson;
                }
                if (chk.ObjType == "1250000001" || chk.ObjType == "67")
                {
                    buyer.BuyerName = string.Empty;// SapFactory.GetDeliveryManName(document.Header.U_giaonhan);
                }


                string Mobile = string.Empty;
                try
                {
                    if (document.Header.U_ContactPhone != null)
                    {
                        Mobile = document.Header.U_ContactPhone.Trim().Replace(" ", string.Empty);
                        Mobile = document.Header.U_ContactPhone.Trim().Replace("-", string.Empty);
                    }
                }
                catch
                {
                    Mobile = string.Empty;
                }
                buyer.BuyerPhoneNumber = Mobile;
                model.BuyerInfo = buyer;

                SellerInfo SellerInfo = new SellerInfo();
                SellerInfo.SellerBankAccount = CompanyInfo.DflBnkAcct;
                SellerInfo.SellerBankName = CompanyInfo.DflBranch;
                SellerInfo.SellerWebsite = CompanyInfo.IntrntAdrs;
                SellerInfo.SellerFaxNumber = CompanyInfo.Fax;
                SellerInfo.SellerEmail = CompanyInfo.E_Mail;
                SellerInfo.SellerLegalName = CompanyInfo.PrintHeadr;
                SellerInfo.SellerPhoneNumber = CompanyInfo.Phone1;
                SellerInfo.SellerAddressLine = CompanyInfo.Manager;
                SellerInfo.SellerTaxCode = CompanyInfo.TaxIdNum;
                model.SellerInfo = SellerInfo;


                model.MetaData = new List<MetaData>();
                //if (chk.ObjType == "13" || chk.ObjType == "14" || chk.ObjType == "19")
                //{
                //    MetaData metadata = new MetaData();
                //    metadata.KeyLabel = "Ghi chú";
                //    metadata.KeyTag = "invoiceNote";
                //    metadata.ValueType = "text";
                //    if (string.IsNullOrEmpty(document.Header.Comments))
                //        metadata.StringValue = string.Empty;
                //    else
                //        metadata.StringValue = document.Header.Comments.ToString();
                //    model.MetaData.Add(metadata);

                //}
                //if (chk.ObjType == "1250000001" || chk.ObjType == "67")
                //{
                //    MetaData metadata = new MetaData();
                //    metadata.KeyLabel = "Căn cứ lệnh điều động số";
                //    metadata.KeyTag = "economicContractNo";
                //    metadata.ValueType = "text";
                //    if (string.IsNullOrEmpty(document.Header.U_economicContractNo))
                //        metadata.StringValue = string.Empty;
                //    else
                //        metadata.StringValue = document.Header.U_economicContractNo.ToString();

                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "Ngày tháng năm";
                //    metadata.KeyTag = "commandDate";
                //    metadata.ValueType = "date";
                //    metadata.DateValue = document.Header.DocDate.ToString("yyyy-MM-dd");
                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "về việc";
                //    metadata.KeyTag = "commandDes";
                //    metadata.ValueType = "text";
                //    if (string.IsNullOrEmpty(document.Header.Comments))
                //        metadata.StringValue = string.Empty;
                //    else
                //        metadata.StringValue = document.Header.Comments.ToString();
                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "Hợp đồng số";
                //    metadata.KeyTag = "contractNo";
                //    metadata.ValueType = "text";
                //    if (string.IsNullOrEmpty(document.Header.U_contractNo))
                //        metadata.StringValue = string.Empty;
                //    else
                //        metadata.StringValue = document.Header.U_contractNo.ToString();
                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "Phương tiện vận chuyển";
                //    metadata.KeyTag = "vehicle";
                //    metadata.ValueType = "text";
                //    if (string.IsNullOrEmpty(document.Header.U_vehicle))
                //        metadata.StringValue = string.Empty;
                //    else
                //        metadata.StringValue = document.Header.U_vehicle.ToString();
                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "Xuất tại kho";
                //    metadata.KeyTag = "exportAt";
                //    metadata.ValueType = "text";
                //    metadata.StringValue = sapFactory.GetWhsName(document.Header.Filler);
                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "Mã kho xuất";
                //    metadata.KeyTag = "exportAtNo";
                //    metadata.ValueType = "text";
                //    metadata.StringValue = document.Header.Filler;
                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "Nhập tại kho";
                //    metadata.KeyTag = "importAt";
                //    metadata.ValueType = "text";
                //    metadata.StringValue = sapFactory.GetWhsName(document.Header.ToWhsCode);
                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "Mã kho Nhập";
                //    metadata.KeyTag = "importAtNo";
                //    metadata.ValueType = "text";
                //    metadata.StringValue = document.Header.ToWhsCode;
                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "Số xe";
                //    metadata.KeyTag = "vehicleNo";
                //    metadata.ValueType = "text";
                //    if (string.IsNullOrEmpty(document.Header.U_vehicleNo))
                //        metadata.StringValue = string.Empty;
                //    else
                //        metadata.StringValue = document.Header.U_vehicleNo.ToString();
                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "Xuất ngày";
                //    metadata.KeyTag = "commandDateStrEx";
                //    metadata.ValueType = "text";
                //    metadata.DateValue = document.Header.DocDate.ToString("yyyy-MM-dd");
                //    model.MetaData.Add(metadata);

                //    metadata = new MetaData();
                //    metadata.KeyLabel = "Của";
                //    metadata.KeyTag = "commandOf";
                //    metadata.ValueType = "text";
                //    metadata.DateValue = document.Header.U_commandOf;
                //    model.MetaData.Add(metadata);
                //}


                model.Payments = new List<Payment>();
                model.Payments.Add(new Payment { PaymentMethodName = document.Header.U_HinhThucThanhToan });

                if (document.Header.DocRate == 0)
                    document.Header.DocRate = 1;

                ////////////////////////////////////////////////////////////////////////////////////////
                ///
                int RoundingNum = 0;
                if (document.Header.DocCur != "VND")
                    RoundingNum = 2;

                model.ItemInfo = new List<ItemInfo>();
                foreach (var line in document.Lines)
                {
                    if (document.Header.DocType == "S" && line.LineTotal == 0)
                    {
                        continue;
                    }
                    ItemInfo item = new ItemInfo();

                    item.Discount = line.DiscPrcnt;
                    item.Selection = invoiceLineType;

                    if (document.Header.DocType == "S" && line.LineTotal != 0)
                    {
                        item.UnitName = " ";
                        item.Quantity = 1;
                        item.UnitPrice = line.LineTotal;
                        item.ItemDiscount = 0;
                        item.Selection = 4;
                    }
                    else
                    {
                        item.ItemCode = line.ItemCode;
                        item.Quantity = line.Quantity;
                        item.UnitName = line.unitMsr;
                        item.UnitPrice = line.LineTotal / line.Quantity;
                    }

                    item.TaxPercentage = sapFactory.GetVatPrcnt(line.VatGroup);
                    item.TaxAmount = (double)item.Quantity * (double)item.UnitPrice * line.VatPrcnt / 100;
                    item.ItemName = line.Dscription;
                    item.LineNumber = line.LineNum;

                    if (chk.ObjType == "14")
                    {
                        item.AdjustmentTaxAmount = item.TaxAmount;
                        item.IsIncreaseItem = false;
                    }
                    if (chk.ObjType == "1250000001" || chk.ObjType == "67")
                    {
                        //item.ItemNote = line.ItemCode;
                        item.UnitPrice = 0;
                        line.LineTotal = 0;
                        item.TaxAmount = 0;
                        item.ItemDiscount = 0;
                    }

                    item.ItemTotalAmountWithoutTax = Math.Round((double)item.UnitPrice * (double)item.Quantity, RoundingNum, MidpointRounding.AwayFromZero);
                    item.ItemTotalAmountWithTax = item.ItemTotalAmountWithoutTax + item.TaxAmount;
                    item.ItemTotalAmountWithTax = Math.Round(item.ItemTotalAmountWithTax, RoundingNum, MidpointRounding.AwayFromZero);
                    item.ItemTotalAmountAfterDiscount = Math.Round(item.ItemTotalAmountWithTax - item.ItemDiscount, RoundingNum, MidpointRounding.AwayFromZero);

                    //Final
                    item.UnitPrice = Math.Round((double)item.UnitPrice / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);
                    item.ItemDiscount = Math.Round(item.ItemDiscount / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);
                    item.TaxAmount = Math.Round(item.TaxAmount / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);
                    item.ItemTotalAmountWithTax = Math.Round(item.ItemTotalAmountWithTax / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);
                    item.ItemTotalAmountWithoutTax = item.ItemTotalAmountWithTax - item.TaxAmount;
                    item.ItemTotalAmountAfterDiscount = Math.Round(item.ItemTotalAmountAfterDiscount / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);
                    //new round
                    item.UnitPrice = Math.Round((double)(item.ItemTotalAmountWithoutTax / item.Quantity), RoundingNum, MidpointRounding.AwayFromZero);
                    if (document.Header.DocType == "S" && line.LineTotal != 0)
                    {
                        item.UnitName = " ";
                        item.Quantity = null;
                        item.UnitPrice = null;
                        item.ItemDiscount = 0;
                        item.Selection = 4;
                    }

                    model.ItemInfo.Add(item);
                }
                // new line discount
                if (document.Header.DiscSum > 0)
                {

                    ItemInfo itemDiscount = new ItemInfo();
                    itemDiscount.Discount = 0;
                    itemDiscount.Selection = 3;
                    itemDiscount.IsIncreaseItem = false;
                    itemDiscount.ItemCode = "CKTM";
                    itemDiscount.ItemName = "Chiết khấu thương mại";
                    itemDiscount.UnitName = " ";
                    itemDiscount.UnitPrice = null;
                    itemDiscount.Quantity = null;
                    itemDiscount.TaxAmount = -(model.ItemInfo.Sum(x => x.TaxAmount) - document.Header.VatSum) / document.Header.DocRate;
                    itemDiscount.TaxPercentage = -Convert.ToInt32((Math.Round(itemDiscount.TaxAmount / document.Header.DiscSum * 100)));
                    itemDiscount.ItemTotalAmountWithoutTax = -(document.Header.DiscSum) / document.Header.DocRate;
                    itemDiscount.ItemTotalAmountWithTax = -(document.Header.DiscSum / document.Header.DocRate - itemDiscount.TaxAmount);
                    itemDiscount.ItemTotalAmountAfterDiscount = -(document.Header.DiscSum) / document.Header.DocRate;

                    itemDiscount.TaxAmount = Math.Round(itemDiscount.TaxAmount, RoundingNum, MidpointRounding.AwayFromZero);
                    itemDiscount.TaxPercentage = itemDiscount.TaxPercentage;
                    itemDiscount.ItemTotalAmountWithoutTax = Math.Round(itemDiscount.ItemTotalAmountWithoutTax, RoundingNum, MidpointRounding.AwayFromZero);
                    itemDiscount.ItemTotalAmountWithTax = Math.Round(itemDiscount.ItemTotalAmountWithTax, RoundingNum, MidpointRounding.AwayFromZero);
                    itemDiscount.ItemTotalAmountAfterDiscount = Math.Round(itemDiscount.ItemTotalAmountAfterDiscount, RoundingNum, MidpointRounding.AwayFromZero);

                    itemDiscount.LineNumber = model.ItemInfo.Max(x => x.LineNumber) + 1;
                    model.ItemInfo.Add(itemDiscount);
                }

                foreach (var line in document.Lines)
                {
                    if (document.Header.DocType == "S" && line.LineTotal == 0)
                    {
                        model.ItemInfo.Add(new ItemInfo
                        {
                            LineNumber = line.LineNum,
                            Selection = 2,
                            ItemName = line.Dscription
                        });
                    }
                }


                // Add Line Text
                if (document.Lines10 != null && document.Lines10.Any())
                {
                    for (int i = 0; i < document.Lines10.Count(); i++)
                    {
                        var line = document.Lines10.ToList()[i];
                        model.ItemInfo.Add(new ItemInfo
                        {
                            LineNumber = line.AftLineNum,
                            Selection = 2,
                            ItemName = line.LineText
                        });
                    }
                }


                var items = model.ItemInfo.OrderBy(x => x.LineNumber).ToList();
                int j = 0;
                foreach (var item in items)
                {
                    item.LineNumber = j;
                    j++;
                }
                model.ItemInfo = items;

                model.SummarizeInfo = new SummarizeInfo();

                if (chk.ObjType == "1250000001" || chk.ObjType == "67")
                {
                    document.Header.VatSum = 0;
                    document.Header.DocTotal = 0;
                }

                //Tổng Line
                model.SummarizeInfo.TotalTaxAmount = Math.Round(document.Header.VatSum / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);
                model.SummarizeInfo.SumOfTotalLineAmountWithoutTax = Math.Round(document.Header.DocTotal / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero) - model.SummarizeInfo.TotalTaxAmount;

                model.SummarizeInfo.TotalAmountWithoutTax = Math.Round(model.SummarizeInfo.SumOfTotalLineAmountWithoutTax, MidpointRounding.AwayFromZero);
                model.SummarizeInfo.TotalAmountWithTax = Math.Round(document.Header.DocTotal / document.Header.DocRate, RoundingNum, MidpointRounding.AwayFromZero);

                model.SummarizeInfo.TotalAmountWithTaxInWords = Utils.NumberToWords(model.SummarizeInfo.TotalAmountWithTax, model.GeneralInvoiceInfo.CurrencyCode);
                model.SummarizeInfo.TotalAmountAfterDiscount = Math.Round(model.ItemInfo.Sum(x => x.ItemTotalAmountAfterDiscount), MidpointRounding.AwayFromZero);
                model.SummarizeInfo.DiscountAmount = model.ItemInfo.Sum(x => x.ItemDiscount);

                model.SummarizeInfo.IsDiscountAmtPos = true;
                model.SummarizeInfo.IsTotalAmountPos = true;
                model.SummarizeInfo.IsTotalAmtWithoutTaxPos = true;
                model.SummarizeInfo.IsTotalTaxAmountPos = true;

                // Tách thuế thành nhiều line (nếu có)
                var vatLines = document.Lines.Select(x => x.VatGroup).Distinct();
                model.TaxBreakdowns = new List<TaxBreakdown>();
                foreach (var vatLine in vatLines)
                {
                    TaxBreakdown taxBreakdown = new TaxBreakdown();
                    taxBreakdown.TaxPercentage = sapFactory.GetVatPrcnt(vatLine);
                    taxBreakdown.TaxAmount = Math.Round(model.ItemInfo.Where(x => x.TaxPercentage == taxBreakdown.TaxPercentage).Sum(x => x.TaxAmount), MidpointRounding.AwayFromZero);
                    taxBreakdown.TaxableAmount = Math.Round(model.ItemInfo.Where(x => x.TaxPercentage == taxBreakdown.TaxPercentage).Sum(x => x.ItemTotalAmountWithTax) - taxBreakdown.TaxAmount, MidpointRounding.AwayFromZero);
                    model.TaxBreakdowns.Add(taxBreakdown);
                }

                foreach (var itemDiscount in model.ItemInfo)
                {
                    if (itemDiscount.ItemCode == "CKTM")
                    {
                        itemDiscount.TaxAmount = Math.Round(Math.Abs(itemDiscount.TaxAmount), MidpointRounding.AwayFromZero);
                        itemDiscount.TaxPercentage = Math.Abs(itemDiscount.TaxPercentage);
                        itemDiscount.ItemTotalAmountWithoutTax = Math.Round(Math.Abs(itemDiscount.ItemTotalAmountWithoutTax), MidpointRounding.AwayFromZero);
                        itemDiscount.ItemTotalAmountWithTax = Math.Round(Math.Abs(itemDiscount.ItemTotalAmountWithTax), MidpointRounding.AwayFromZero);
                        itemDiscount.ItemTotalAmountAfterDiscount = Math.Round(Math.Abs(itemDiscount.ItemTotalAmountAfterDiscount), MidpointRounding.AwayFromZero);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
            return model;
        }

        private async void barButtonCreateMergeInvoice_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                string invoiceType = string.Empty;

                var checkedRows = gvMain.GetSelectedRows();
                if (!checkedRows.Any())
                    return;

                if (!Utils.isAutoRun)
                {
                    var dialog = XtraMessageBox.Show("Có chắc bạn muốn lập/điều chỉnh hóa đơn gộp chiết khấu không?", "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (dialog != DialogResult.OK)
                        return;
                }
                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                List<CheckedModel> arl = new List<CheckedModel>();
                foreach (var row in checkedRows)
                {
                    if (row == -1)
                        continue;
                    CheckedModel ckm = new CheckedModel();
                    ckm.DocEntry = (int)gvMain.GetRowCellValue(row, "DocEntry");
                    ckm.ObjType = gvMain.GetRowCellValue(row, "ObjType").ToString();
                    ckm.IssueDate = (DateTime)gvMain.GetRowCellValue(row, "DocDate");
                    arl.Add(ckm);
                }


                foreach (var row in arl)
                {
                    barEditItemProgressbar.EditValue = 0;
                    invoiceType = row.ObjType;

                    InvoiceModel model = CreateMergeinvoiceModel(row);

                    string InvoiceStatus = sapFactory.GetInvoiceSyncStatus(row.DocEntry, row.ObjType);
                    if (InvoiceStatus != "N")
                    {
                        if (!Utils.isAutoRun)
                            XtraMessageBox.Show("Can not get Invoice information", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        barStaticItemMsg.Caption = $"ERROR : Can not get Invoice information ";
                        return;
                    }
                    if (model == null)
                    {
                        if (!Utils.isAutoRun)
                            XtraMessageBox.Show("Can not get Invoice information", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        barStaticItemMsg.Caption = $"ERROR : Can not get Invoice information ";
                        return;
                    }
                    //API call
                    var result = await restApiServices.CreateInvoiceAsync(model);
                    //if (string.IsNullOrEmpty(result.ErrorCode))
                    //{
                    //    //Clipboard.SetText(result.Result.InvoiceNo);
                    //    barEditItemProgressbar.EditValue = 100;
                    //    sapFactory.UpdateDocument(row.DocEntry, row.ObjType, model.GeneralInvoiceInfo.TransactionUuid, model.GeneralInvoiceInfo.InvoiceSeries, model.GeneralInvoiceInfo.TemplateCode, result.Result.InvoiceNo, row.IssueDate, model.GeneralInvoiceInfo.InvoiceIssuedDate);

                    //    //Thread.Sleep(5000);
                    //    //SetInvoiceFileToSAP(objType, docEntry.ToString(), model.GeneralInvoiceInfo.TemplateCode, CompanyInfo.TaxIdNum, result.Result.InvoiceNo);

                    //    barStaticItemMsg.Caption = $"Message: { model.GeneralInvoiceInfo.TransactionUuid} - {result.Result.InvoiceNo}";
                    //    this.TransactionUuid = Guid.NewGuid().ToString();
                    //}
                    //else
                    //{
                    //    if (!Utils.isAutoRun)
                    //        XtraMessageBox.Show($"{result.ErrorCode}-{result.Description}");
                    //    barStaticItemMsg.Caption = $"Message: {result.ErrorCode} - { result.Description}";
                    //}

                    if (result != null)
                    {
                        if (string.IsNullOrEmpty(result.Code))
                        {
                            SplashScreenManager.CloseForm(false, 0, this);
                            //Clipboard.SetText(result.Result.InvoiceNo);
                            barEditItemProgressbar.EditValue = 100;
                            sapFactory.UpdateDocument(row.DocEntry, row.ObjType, model.GeneralInvoiceInfo.TransactionUuid, result.Result.InvoiceNo.Substring(0, 6), model.GeneralInvoiceInfo.TemplateCode, result.Result.InvoiceNo, row.IssueDate);

                            //Thread.Sleep(5000);
                            //SetInvoiceFileToSAP(objType, docEntry.ToString(), model.GeneralInvoiceInfo.TemplateCode, CompanyInfo.TaxIdNum, result.Result.InvoiceNo);

                            barStaticItemMsg.Caption = $"Message: { model.GeneralInvoiceInfo.TransactionUuid} - {result.Result.InvoiceNo}";
                            this.TransactionUuid = Guid.NewGuid().ToString();

                        }
                        else
                        {
                            SplashScreenManager.CloseForm(false, 0, this);
                            if (!Utils.isAutoRun)
                                XtraMessageBox.Show($"{result.Message}-{result.Data}");
                            barStaticItemMsg.Caption = $"Message: {result.Message} - { result.Data}";
                            LoadData();
                        }

                    }
                }
                LoadData();
                SplashScreenManager.CloseForm(false, 0, this);

                if (Utils.GetConfig().IsAutoDownloadPDF)
                    PreviewPDFInvoics(arl);

            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                if (!Utils.isAutoRun)
                    XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                barStaticItemMsg.Caption = $"ERROR : {ex.Message} -  {ex.InnerException} ";
            }
            finally
            {
                SplashScreenManager.CloseForm(false, 0, this);
            }
        }

        private async void barButtonCreateSplitInvoice_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                string invoiceType = string.Empty;

                var checkedRows = gvMain.GetSelectedRows();
                if (!checkedRows.Any())
                    return;

                if (!Utils.isAutoRun)
                {
                    var dialog = XtraMessageBox.Show("Có chắc bạn muốn lập/điều chỉnh hóa đơn tách chiết khấu không?", "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (dialog != DialogResult.OK)
                        return;
                }
                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                List<CheckedModel> arl = new List<CheckedModel>();
                foreach (var row in checkedRows)
                {
                    if (row == -1)
                        continue;
                    CheckedModel ckm = new CheckedModel();
                    ckm.DocEntry = (int)gvMain.GetRowCellValue(row, "DocEntry");
                    ckm.ObjType = gvMain.GetRowCellValue(row, "ObjType").ToString();
                    ckm.IssueDate = (DateTime)gvMain.GetRowCellValue(row, "DocDate");
                    arl.Add(ckm);
                }


                foreach (var row in arl)
                {
                    barEditItemProgressbar.EditValue = 0;
                    invoiceType = row.ObjType;

                    InvoiceModel model = CreateSplitinvoiceModel(row);


                    string InvoiceStatus = sapFactory.GetInvoiceSyncStatus(row.DocEntry, row.ObjType);
                    if (InvoiceStatus != "N")
                    {
                        if (!Utils.isAutoRun)
                            XtraMessageBox.Show("Can not get Invoice information", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        barStaticItemMsg.Caption = $"ERROR : Can not get Invoice information ";
                        return;
                    }
                    if (model == null)
                    {
                        if (!Utils.isAutoRun)
                            XtraMessageBox.Show("Can not get Invoice information", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        barStaticItemMsg.Caption = $"ERROR : Can not get Invoice information ";
                        return;
                    }
                    //API call
                    var result = await restApiServices.CreateInvoiceAsync(model);
                    if (string.IsNullOrEmpty(result.ErrorCode))
                    {
                        //Clipboard.SetText(result.Result.InvoiceNo);
                        barEditItemProgressbar.EditValue = 100;
                        sapFactory.UpdateDocument(row.DocEntry, row.ObjType, model.GeneralInvoiceInfo.TransactionUuid, model.GeneralInvoiceInfo.InvoiceSeries, model.GeneralInvoiceInfo.TemplateCode, result.Result.InvoiceNo, row.IssueDate);

                        //Thread.Sleep(5000);
                        //SetInvoiceFileToSAP(objType, docEntry.ToString(), model.GeneralInvoiceInfo.TemplateCode, CompanyInfo.TaxIdNum, result.Result.InvoiceNo);

                        barStaticItemMsg.Caption = $"Message: { model.GeneralInvoiceInfo.TransactionUuid} - {result.Result.InvoiceNo}";
                        this.TransactionUuid = Guid.NewGuid().ToString();
                    }
                    else
                    {
                        if (!Utils.isAutoRun)
                            XtraMessageBox.Show($"{result.ErrorCode}-{result.Description}");
                        barStaticItemMsg.Caption = $"Message: {result.ErrorCode} - { result.Description}";
                    }
                }
                LoadData();
                SplashScreenManager.CloseForm(false, 0, this);

                if (Utils.GetConfig().IsAutoDownloadPDF)
                    PreviewPDFInvoics(arl);

            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                if (!Utils.isAutoRun)
                    XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                barStaticItemMsg.Caption = $"ERROR : {ex.Message} -  {ex.InnerException} ";
            }
            finally
            {
                SplashScreenManager.CloseForm(false, 0, this);
            }
        }

        //private async void SetInvoiceFileToSAP(string ObjType, string DocEntry, string TemplateCode, string SupplierTaxCode, string InvoiceNo)
        //{

        //    var getFileRequest = new InvoiceRepresentationFileRequest();
        //    getFileRequest.TemplateCode = TemplateCode;
        //    getFileRequest.SupplierTaxCode = SupplierTaxCode;
        //    getFileRequest.InvoiceNo = InvoiceNo;
        //    getFileRequest.FileType = "pdf";
        //    var k = await restApiServices.GetInvoiceRepresentationFileAsync(getFileRequest);

        //    InvoiceNo = InvoiceNo.Replace("/", "");
        //    string Path = SapFactory.GetAttachPath();
        //    string FileName = Path + InvoiceNo + ".pdf";
        //    Utils.SaveBytesToFile(FileName, k.FileToBytes);

        //    if (File.Exists(FileName))
        //    {
        //        SapFactory.SaveAttachment(ObjType, DocEntry, FileName, ".pdf", InvoiceNo);
        //    }

        //}

        private async void PreviewPDFInvoics(List<CheckedModel> arl)
        {
            try
            {
                barEditItemProgressbar.EditValue = 0;

                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                Thread.Sleep(5000);
                List<InvoiceFileResponse> fileResponses = new List<InvoiceFileResponse>();
                //var getFileRequest = new InvoiceFileRequest();
                var getFileRequest = new InvoiceRepresentationFileRequest();

                foreach (var row in arl)
                {
                    DocumentModel document = null;
                    if (row.ObjType == "13")
                    {
                        document = sapFactory.GetAR(row.DocEntry);
                    }

                    if (row.ObjType == "14")
                    {
                        document = sapFactory.GetCR(row.DocEntry);
                    }

                    if (row.ObjType == "19")
                    {
                        document = sapFactory.GetAP(row.DocEntry);
                    }
                    if (row.ObjType == "1250000001")
                    {
                        document = sapFactory.GetTQ(row.DocEntry);
                    }
                    if (row.ObjType == "67")
                    {
                        document = sapFactory.GetTR(row.DocEntry);
                    }
                    if (document == null)
                        continue;

                    //getFileRequest = new InvoiceFileRequest();
                    //getFileRequest.InvoiceNo = document.Header.NumAtCard;

                    //DateTime IssueDate = Convert.ToDateTime(document.Header.U_InvoiceIssuedDate);
                    //document.Header.U_InvoiceIssuedDate = IssueDate.ToString("yyyyMMdd");

                    //getFileRequest.StrIssueDate = document.Header.U_InvoiceIssuedDate.Replace("-", "") + "000000";
                    //getFileRequest.SupplierTaxCode = CompanyInfo.TaxIdNum;
                    //getFileRequest.ExchangeUser = CompanyInfo.PrintHeadr; // Tên người lập hóa đơn chuyển đổi
                    //getFileRequest.TemplateCode = document.Header.U_TemplateCode;
                    //var fileResponse = await restApiServices.CreateExchangeInvoiceFileAsync(getFileRequest);

                    getFileRequest.InvoiceNo = document.Header.NumAtCard;
                    getFileRequest.SupplierTaxCode = CompanyInfo.TaxIdNum;
                    getFileRequest.TemplateCode = SInvConfig.U_Pattern;
                    getFileRequest.FileType = "PDF";
                    var fileResponse = await restApiServices.GetInvoiceRepresentationFileAsync(getFileRequest);
                    if (fileResponse != null && fileResponse.FileToBytes != null && fileResponse.FileToBytes.Any())
                    {
                        fileResponses.Add(fileResponse);
                    }

                    if (fileResponse != null && fileResponse.FileToBytes != null && fileResponse.FileToBytes.Any())
                    {
                        fileResponses.Add(fileResponse);
                    }
                }
                if (fileResponses.Any())
                {

                    string FilePath = Path.Combine(Environment.GetEnvironmentVariable("USERPROFILE"), "Downloads");
                    string FileName = string.Empty;

                    foreach (var fileResponse in fileResponses)
                    {
                        FileName = FilePath + fileResponse.FileName + ".pdf";
                        Utils.SaveBytesToFile(FileName, fileResponse.FileToBytes);
                        Process.Start(FileName);
                    }
                }
                else
                {
                    SplashScreenManager.CloseForm(false, 0, this);
                    if (!Utils.isAutoRun)
                        XtraMessageBox.Show("Không tìm thấy file hóa đơn chuyển đổi!", "System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        barStaticItemMsg.Caption = $"Không tìm thấy file hóa đơn chuyển đổi!";

                }
                barEditItemProgressbar.EditValue = 100;
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                if (!Utils.isAutoRun)
                    XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                barStaticItemMsg.Caption = $"Message: {ex.Message}";
            }
            finally
            {
                gvMain.ClearSelection();
                SplashScreenManager.CloseForm(false, 00, this);
            }
        }

        private async void PreviewPDFCanceledInvoics(List<CheckedModel> arl)
        {
            try
            {
                barEditItemProgressbar.EditValue = 0;

                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                Thread.Sleep(5000);
                List<InvoiceFileResponse> fileResponses = new List<InvoiceFileResponse>();
                var getFileRequest = new InvoiceRepresentationFileRequest();
                foreach (var row in arl)
                {
                    if (row.ObjType == "1250000001" || row.ObjType == "67")
                    {
                        SInvConfig = sapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "TRF").FirstOrDefault();
                    }
                    else
                    {
                        SInvConfig = sapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "INV").FirstOrDefault();
                    }

                    DocumentModel document = null;
                    if (row.ObjType == "13")
                    {
                        document = sapFactory.GetAR(row.DocEntry);
                    }

                    if (row.ObjType == "14")
                    {
                        document = sapFactory.GetCR(row.DocEntry);
                    }

                    if (row.ObjType == "19")
                    {
                        document = sapFactory.GetAP(row.DocEntry);
                    }
                    if (row.ObjType == "1250000001")
                    {
                        document = sapFactory.GetTQ(row.DocEntry);
                    }
                    if (row.ObjType == "67")
                    {
                        document = sapFactory.GetTR(row.DocEntry);
                    }
                    if (document == null)
                        continue;

                    getFileRequest = new InvoiceRepresentationFileRequest();
                    getFileRequest.InvoiceNo = document.Header.NumAtCard;
                    getFileRequest.SupplierTaxCode = CompanyInfo.TaxIdNum;
                    getFileRequest.TemplateCode = SInvConfig.U_Pattern;
                    getFileRequest.FileType = "PDF";
                    var fileResponse = await restApiServices.GetInvoiceRepresentationFileAsync(getFileRequest);

                    if (fileResponse != null && fileResponse.FileToBytes != null && fileResponse.FileToBytes.Any())
                    {
                        fileResponses.Add(fileResponse);
                    }
                }
                if (fileResponses.Any())
                {

                    string FilePath = Path.Combine(Environment.GetEnvironmentVariable("USERPROFILE"), "Downloads");
                    string FileName = string.Empty;

                    foreach (var fileResponse in fileResponses)
                    {
                        FileName = FilePath + fileResponse.FileName + ".pdf";
                        Utils.SaveBytesToFile(FileName, fileResponse.FileToBytes);
                        Process.Start(FileName);
                    }
                }
                else
                {
                    SplashScreenManager.CloseForm(false, 0, this);
                    if (!Utils.isAutoRun)
                        XtraMessageBox.Show("Không tìm thấy file hóa đơn chuyển đổi!", "System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        barStaticItemMsg.Caption = $"Không tìm thấy file hóa đơn chuyển đổi!";

                }
                barEditItemProgressbar.EditValue = 100;
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                if (!Utils.isAutoRun)
                    XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                barStaticItemMsg.Caption = $"Message: {ex.Message}";
            }
            finally
            {
                gvMain.ClearSelection();
                SplashScreenManager.CloseForm(false, 0, this);
            }
        }

        private async void barButtonItemGetInvoiceFile_ItemClick(object sender, ItemClickEventArgs e)
        {
            var checkedRows = gvMain.GetSelectedRows();
            if (!checkedRows.Any())
                return;
            var dialog = XtraMessageBox.Show("Có chắc bạn muốn lấy file hóa đơn không?", "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dialog != DialogResult.OK)
                return;
            try
            {
                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                List<InvoiceFileResponse> fileResponses = new List<InvoiceFileResponse>();

                List<CheckedModel> arl = new List<CheckedModel>();
                foreach (var row in checkedRows)
                {
                    if (row == -1)
                        continue;
                    CheckedModel ckm = new CheckedModel();
                    ckm.DocEntry = (int)gvMain.GetRowCellValue(row, "DocEntry");
                    ckm.ObjType = gvMain.GetRowCellValue(row, "ObjType").ToString();
                    arl.Add(ckm);
                }

                foreach (var row in arl)
                {
                    barEditItemProgressbar.EditValue = 0;

                    if (row.ObjType == "1250000001" || row.ObjType == "67")
                    {
                        SInvConfig = sapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "TRF").FirstOrDefault();
                    }
                    else
                    {
                        SInvConfig = sapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "INV").FirstOrDefault();
                    }

                    DocumentModel document = null;
                    if (row.ObjType == "13")
                    {
                        document = sapFactory.GetAR(row.DocEntry);
                    }

                    if (row.ObjType == "14")
                    {
                        document = sapFactory.GetCR(row.DocEntry);
                    }

                    if (row.ObjType == "19")
                    {
                        document = sapFactory.GetAP(row.DocEntry);
                    }
                    if (row.ObjType == "1250000001")
                    {
                        document = sapFactory.GetTQ(row.DocEntry);
                    }
                    if (row.ObjType == "67")
                    {
                        document = sapFactory.GetTR(row.DocEntry);
                    }
                    if (document == null)
                        continue;

                    var getFileRequest = new InvoiceRepresentationFileRequest();
                    getFileRequest.InvoiceNo = document.Header.NumAtCard;
                    getFileRequest.SupplierTaxCode = CompanyInfo.TaxIdNum;
                    getFileRequest.TemplateCode = SInvConfig.U_Pattern;
                    getFileRequest.FileType = "PDF";
                    var fileResponse = await restApiServices.GetInvoiceRepresentationFileAsync(getFileRequest);
                    if (fileResponse != null && fileResponse.FileToBytes != null && fileResponse.FileToBytes.Any())
                    {
                        fileResponses.Add(fileResponse);
                    }
                }
                if (fileResponses.Any())
                {
                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.InitialDirectory = Path.Combine(Environment.GetEnvironmentVariable("USERPROFILE"), "Downloads");
                    sfd.Title = "Save Files";
                    sfd.FileName = $"sinvoice_{DateTime.Now.ToString("yyyyMMddHHmmss")}.zip";
                    sfd.CheckFileExists = false;
                    sfd.CheckPathExists = false;
                    sfd.DefaultExt = "zip";
                    sfd.Filter = "Zip Files|*.zip";
                    sfd.FilterIndex = 2;
                    sfd.RestoreDirectory = true;
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        using (var compressedFileStream = new MemoryStream())
                        {
                            //Create an archive and store the stream in memory.
                            using (var zipArchive = new ZipArchive(compressedFileStream, ZipArchiveMode.Create, true))
                            {
                                foreach (var fileResponse in fileResponses)
                                {
                                    //Create a zip entry for each attachment
                                    var zipEntry = zipArchive.CreateEntry(fileResponse.FileName + ".pdf");

                                    //Get the stream of the attachment
                                    using (var originalFileStream = new MemoryStream(fileResponse.FileToBytes))
                                    using (var zipEntryStream = zipEntry.Open())
                                    {
                                        //Copy the attachment stream to the zip entry stream
                                        originalFileStream.CopyTo(zipEntryStream);
                                    }
                                }
                            }
                            using (var fileStream = new FileStream(sfd.FileName, FileMode.Create))
                            {
                                compressedFileStream.Seek(0, SeekOrigin.Begin);
                                compressedFileStream.CopyTo(fileStream);
                            }
                        }
                    }
                }
                else
                {
                    SplashScreenManager.CloseForm(false, 0, this);
                    XtraMessageBox.Show("Không tìm thấy file hóa đơn!", "System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                barEditItemProgressbar.EditValue = 100;
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                gvMain.ClearSelection();
                SplashScreenManager.CloseForm(false, 00, this);
            }
        }

        private async void barButtonItemCancelInvoice_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {

                string InvoiceType = string.Empty;
                var checkedRows = gvMain.GetSelectedRows();
                if (!checkedRows.Any())
                    return;
                if (!Utils.isAutoRun)
                {
                    var dialog = XtraMessageBox.Show("Có chắc bạn muốn hủy các hóa đơn đang chọn không?", "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (dialog != DialogResult.OK)
                        return;
                }
                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                List<string> successInvoices = new List<string>();
                List<string> failInvoices = new List<string>();

                List<CheckedModel> arl = new List<CheckedModel>();
                foreach (var row in checkedRows)
                {
                    if (row == -1)
                        continue;

                    CheckedModel ckm = new CheckedModel();
                    ckm.DocEntry = (int)gvMain.GetRowCellValue(row, "DocEntry");
                    ckm.ObjType = gvMain.GetRowCellValue(row, "ObjType").ToString();
                    arl.Add(ckm);
                }

                foreach (var row in arl)
                {
                    barEditItemProgressbar.EditValue = 0;

                    DocumentModel document = null;
                    InvoiceType = row.ObjType;
                    if (row.ObjType == "13")
                    {
                        document = sapFactory.GetAR(row.DocEntry);
                    }
                    if (row.ObjType == "14")
                    {
                        document = sapFactory.GetCR(row.DocEntry);
                    }
                    if (row.ObjType == "19")
                    {
                        document = sapFactory.GetAP(row.DocEntry);
                    }
                    if (row.ObjType == "1250000001")
                    {
                        document = sapFactory.GetTQ(row.DocEntry);
                    }
                    if (row.ObjType == "67")
                    {
                        document = sapFactory.GetTR(row.DocEntry);
                    }
                    if (document == null)
                        continue;
                    CancelInvoiceModel model = new CancelInvoiceModel();
                    model.InvoiceNo = document.Header.NumAtCard;

                    DateTime IssueDate = document.Header.U_InvoiceIssuedDate1;


                    model.StrIssueDate = ConverttoMilliseconds(IssueDate).ToString();
                    model.SupplierTaxCode = CompanyInfo.TaxIdNum;
                    //model.AdditionalReferenceDate = DateTime.Now.ToString("yyyyMMddHHmmss");
                    model.AdditionalReferenceDate = ConverttoMilliseconds(DateTime.Now).ToString();
                    model.AdditionalReferenceDesc = !string.IsNullOrEmpty(document.Header.Comments) ? document.Header.Comments : "HUY_" + document.Header.NumAtCard;
                    var invoiceResponse = await restApiServices.CancelInvoiceAsync(model);
                    if (invoiceResponse != null && string.IsNullOrEmpty(invoiceResponse.ErrorCode))
                    {
                        successInvoices.Add(document.Header.NumAtCard);
                        sapFactory.UpdateDocument(row.DocEntry, row.ObjType);
                        barEditItemProgressbar.EditValue = 100;
                    }
                    else
                    {
                        failInvoices.Add(document.Header.NumAtCard + " - " + invoiceResponse.ErrorCode + " - " + invoiceResponse.Description);
                    }
                }
                string message = "Hủy không hóa đơn không thành công!";
                if (successInvoices.Any() || failInvoices.Any())
                {
                    if (successInvoices.Any())
                    {
                        message = $"Hủy hóa đơn thành công: {string.Join(";", successInvoices)}" + Environment.NewLine;
                    }
                    if (failInvoices.Any())
                    {
                        message += $"Hủy hóa đơn không thành công: {string.Join(";", failInvoices)}";
                    }
                    if (!Utils.isAutoRun)
                        MessageBox.Show(message, "System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (!Utils.isAutoRun)
                        MessageBox.Show(message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                LoadDataCanceled();
                SplashScreenManager.CloseForm(false, 0, this);
                PreviewPDFCanceledInvoics(arl);


            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                if (!Utils.isAutoRun)
                    XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SplashScreenManager.CloseForm(false, 0, this);
            }
        }

        public void ReloadGridControl(IEnumerable<Oinv> document, string invoiceType)
        {
            this.InvoiceType = invoiceType;
            EnableRibbonControl(invoiceType);

            ////if (Utils.SuperUser == "N")
            ////    gcMain.DataSource = document.Where(x => x.UserSign == Utils.UserCode);
            ////else
            gcMain.DataSource = document;

            foreach (DevExpress.XtraGrid.Columns.GridColumn col in gvMain.Columns)
            {
                try
                {
                    if (col.FieldName == "ObjType")
                    {
                        col.GroupIndex = 1;
                    }
                }
                catch
                {
                }
            }
            gvMain.Columns["DocDate"].OptionsColumn.ReadOnly = true;
            if (Utils.GetConfig().AllowIssueBackDate)
            {
                if (this.InvoiceType == "01" || this.InvoiceType == "02" || this.InvoiceType == "03" || this.InvoiceType == "04" || this.InvoiceType == "13")
                {
                    gvMain.Columns["DocDate"].OptionsColumn.ReadOnly = false;
                }
            }
            if (this.InvoiceType == "09" || this.InvoiceType == "10" || this.InvoiceType == "11" || this.InvoiceType == "12" || this.InvoiceType == "15")
            {
                gvMain.Columns["DocCanceled"].Visible = true;
            }
            else
            {
                gvMain.Columns["DocCanceled"].Visible = false;
            }
            gvMain.ExpandAllGroups();
            gvMain.BestFitColumns();
        }

        public void AutoLoadGridControl(string invoiceType)
        {
            try
            {
                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);

                this.InvoiceType = invoiceType;
                Utils.InvoiceType = invoiceType;
                EnableRibbonControl(invoiceType);

                DateTime? fromDate = null;
                DateTime? toDate = null;

                IEnumerable<Oinv> d = sapFactory.GetDocument(Utils.InvoiceType, fromDate, toDate);


                if (Utils.SuperUser == "N")
                    gcMain.DataSource = d.Where(x => x.UserSign == Utils.UserCode);
                else
                    gcMain.DataSource = d;

                foreach (DevExpress.XtraGrid.Columns.GridColumn col in gvMain.Columns)
                {
                    try
                    {
                        if (col.FieldName == "ObjType")
                        {
                            col.GroupIndex = 1;
                        }
                    }
                    catch
                    {
                    }
                }

                gvMain.ExpandAllGroups();
                gvMain.BestFitColumns();
                gvMain.SelectAll();

                SplashScreenManager.CloseForm(false, 0, this);
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                if (!Utils.isAutoRun)
                    XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                barStaticItemMsg.Caption = $"ERROR : {ex.Message} .";
            }

        }

        private void barButtonItemView_ItemClick(object sender, ItemClickEventArgs e)
        {
            frmSearchInvoice frm = new frmSearchInvoice();
            frm.ReloadGridControlDelegate = ReloadGridControl;
            frm.ShowDialog();
        }

        private async void barButtonItemGetConvertedInvoice_ItemClick(object sender, ItemClickEventArgs e)
        {
            var checkedRows = gvMain.GetSelectedRows();
            if (!checkedRows.Any())
                return;
            var dialog = XtraMessageBox.Show("Có chắc bạn muốn lấy file hóa đơn chuyển đổi không?", "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dialog != DialogResult.OK)
                return;
            try
            {
                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                List<InvoiceFileResponse> fileResponses = new List<InvoiceFileResponse>();

                List<CheckedModel> arl = new List<CheckedModel>();
                foreach (var row in checkedRows)
                {
                    if (row == -1)
                        continue;

                    CheckedModel ckm = new CheckedModel();
                    ckm.DocEntry = (int)gvMain.GetRowCellValue(row, "DocEntry");
                    ckm.ObjType = gvMain.GetRowCellValue(row, "ObjType").ToString();
                    arl.Add(ckm);
                }

                foreach (var row in arl)
                {
                    barEditItemProgressbar.EditValue = 0;
                    if (row.ObjType == "1250000001" || row.ObjType == "67")
                    {
                        SInvConfig = sapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "TRF").FirstOrDefault();
                    }
                    else
                    {
                        SInvConfig = sapFactory.GetLstSInvoiceInfo().Where(x => x.Name == "INV").FirstOrDefault();
                    }

                    DocumentModel document = null;
                    if (row.ObjType == "13")
                    {
                        document = sapFactory.GetAR(row.DocEntry);
                    }

                    if (row.ObjType == "14")
                    {
                        document = sapFactory.GetCR(row.DocEntry);
                    }

                    if (row.ObjType == "19")
                    {
                        document = sapFactory.GetAP(row.DocEntry);
                    }
                    if (row.ObjType == "1250000001")
                    {
                        document = sapFactory.GetTQ(row.DocEntry);
                    }
                    if (row.ObjType == "67")
                    {
                        document = sapFactory.GetTR(row.DocEntry);
                    }
                    if (document == null)
                        continue;

                    var getFileRequest = new InvoiceFileRequest();
                    getFileRequest.InvoiceNo = document.Header.NumAtCard;
                    DateTime IssueDate = Convert.ToDateTime(document.Header.U_InvoiceIssuedDate);
                    document.Header.U_InvoiceIssuedDate = IssueDate.ToString("yyyyMMdd");

                    getFileRequest.StrIssueDate = document.Header.U_InvoiceIssuedDate.Replace("-", string.Empty) + "000000";
                    getFileRequest.SupplierTaxCode = CompanyInfo.TaxIdNum;
                    getFileRequest.ExchangeUser = CompanyInfo.PrintHeadr; // Tên người lập hóa đơn chuyển đổi
                    getFileRequest.TemplateCode = document.Header.U_TemplateCode;
                    var fileResponse = await restApiServices.CreateExchangeInvoiceFileAsync(getFileRequest);

                    if (fileResponse != null && fileResponse.FileToBytes != null && fileResponse.FileToBytes.Any())
                    {
                        fileResponses.Add(fileResponse);
                    }
                }
                if (fileResponses.Any())
                {
                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.InitialDirectory = Path.Combine(Environment.GetEnvironmentVariable("USERPROFILE"), "Downloads");
                    sfd.Title = "Save Files";
                    sfd.FileName = $"sinvoice_convert_{DateTime.Now.ToString("yyyyMMddHHmmss")}.zip";
                    sfd.CheckFileExists = false;
                    sfd.CheckPathExists = false;
                    sfd.DefaultExt = "zip";
                    sfd.Filter = "Zip Files|*.zip";
                    sfd.FilterIndex = 2;
                    sfd.RestoreDirectory = true;
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        using (var compressedFileStream = new MemoryStream())
                        {
                            //Create an archive and store the stream in memory.
                            using (var zipArchive = new ZipArchive(compressedFileStream, ZipArchiveMode.Create, true))
                            {
                                foreach (var fileResponse in fileResponses)
                                {
                                    //Create a zip entry for each attachment
                                    var zipEntry = zipArchive.CreateEntry(fileResponse.FileName + ".pdf");

                                    //Get the stream of the attachment
                                    using (var originalFileStream = new MemoryStream(fileResponse.FileToBytes))
                                    using (var zipEntryStream = zipEntry.Open())
                                    {
                                        //Copy the attachment stream to the zip entry stream
                                        originalFileStream.CopyTo(zipEntryStream);
                                    }
                                }
                            }
                            using (var fileStream = new FileStream(sfd.FileName, FileMode.Create))
                            {
                                compressedFileStream.Seek(0, SeekOrigin.Begin);
                                compressedFileStream.CopyTo(fileStream);
                            }
                        }
                    }
                }
                else
                {
                    SplashScreenManager.CloseForm(false, 0, this);
                    XtraMessageBox.Show("Không tìm thấy file hóa đơn chuyển đổi!", "System", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                barEditItemProgressbar.EditValue = 100;
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
            finally
            {
                gvMain.ClearSelection();
                SplashScreenManager.CloseForm(false, 00, this);
            }
        }

        private void barButtonUpdater_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                string lastversion = sapFactory.GetAppVersion() ?? Application.ProductVersion;
                if (lastversion != Application.ProductVersion)
                {
                    SplashScreenManager.CloseForm(false, 0, this);
                    XtraMessageBox.Show(" Please update to version " + lastversion, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    var process = Process.Start("updater.exe", "/checknow");
                    process.Close();
                    return;
                }
                else
                {
                    XtraMessageBox.Show(" Your current version is up to date " + lastversion, "System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {

            }
        }

        private void EnableRibbonControl(string invoiceType)
        {
            if (Utils.SuperUser == "Y")
            {
                barButtonDeleteLst.Enabled = true;
                barButtonVoidTemplate.Enabled = true;
                //barButtonItemConfig.Enabled = true;
            }
            else
            {
                barButtonDeleteLst.Enabled = false;
                barButtonVoidTemplate.Enabled = false;
                //barButtonItemConfig.Enabled = false;
            }

            switch (invoiceType)
            {
                case "01":
                    barButtonCreateMergeInvoice.Enabled = true;
                    barButtonCreateSplitInvoice.Enabled = true;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "02":
                    barButtonCreateMergeInvoice.Enabled = true;
                    barButtonCreateSplitInvoice.Enabled = true;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "03":
                    barButtonCreateMergeInvoice.Enabled = true;
                    barButtonCreateSplitInvoice.Enabled = true;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "04":
                    barButtonCreateMergeInvoice.Enabled = true;
                    barButtonCreateSplitInvoice.Enabled = true;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "05":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = true;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "06":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = true;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "07":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = true;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "08":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = true;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "09":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = true;
                    barButtonItemGetConvertedInvoice.Enabled = true;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "10":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = true;
                    barButtonItemGetConvertedInvoice.Enabled = true;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "11":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = true;
                    barButtonItemGetConvertedInvoice.Enabled = true;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "12":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = true;
                    barButtonItemGetConvertedInvoice.Enabled = true;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "13":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = true;
                    break;
                case "14":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = true;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                case "15":
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = true;
                    barButtonItemGetConvertedInvoice.Enabled = true;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
                default:
                    barButtonCreateMergeInvoice.Enabled = false;
                    barButtonCreateSplitInvoice.Enabled = false;
                    barButtonItemCancelInvoice.Enabled = false;
                    barButtonItemGetInvoiceFile.Enabled = false;
                    barButtonItemGetConvertedInvoice.Enabled = false;
                    barButtonCreateTransferInvoice.Enabled = false;
                    break;
            }
        }

        private void barButtonItemConfig_ItemClick(object sender, ItemClickEventArgs e)
        {
            frmConfig frm = new frmConfig();
            frm.ShowDialog(this);
            Config = Utils.GetConfig();
        }

        private void frmSInvoice_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void barButtonExportExcel_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                sfd.FilterIndex = 2;
                sfd.RestoreDirectory = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gvMain.ExportToXlsx(sfd.FileName + ".xlsx");
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
        }

        private void repositoryItemButtonPreview_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            try
            {
                CheckedModel ckm = new CheckedModel();
                ckm.DocEntry = (int)gvMain.GetFocusedRowCellValue("DocEntry");
                ckm.ObjType = gvMain.GetFocusedRowCellValue("ObjType").ToString();
                InvoiceModel modelMerge = CreateMergeinvoiceModel(ckm);
                //InvoiceModel modelSplit = CreateSplitinvoiceModel(ckm);
                frmPreviewInvoice frm = new frmPreviewInvoice(modelMerge);
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
        }

        private bool ValidateTemplate(DataTable dt)
        {
            bool result = true;
            List<string> columns = new List<string>();
            columns.Add("DocNum");
            columns.Add("ObjType");
            columns.Add("NumAtCard");
            foreach (DataColumn dc in dt.Columns)
            {
                if (!columns.Contains(dc.ColumnName))
                {
                    result = false;
                    break;
                }
            }
            return result;
        }

        private async void barButtonDeleteLst_ItemClick(object sender, ItemClickEventArgs e)
        {
            //try
            //{
            //    SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
            //    List<CheckedModel> arl = new List<CheckedModel>();
            //    OpenFileDialog op = new OpenFileDialog();
            //    op.Filter = "Excel File|*.xlsx;*.xls";
            //    if (op.ShowDialog() == DialogResult.OK)
            //    {
            //        // TODO:

            //        var dt = ExcelLibs.Read(op.FileName);
            //        if (!ValidateTemplate(dt))
            //        {
            //            MessageBox.Show("Template is not valid", "GPOS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            return;
            //        }
            //        if (dt != null && dt.Rows.Count > 0)
            //        {
            //            foreach (DataRow dr in dt.Rows)
            //            {
            //                string DocNum = dr["DocNum"].ToString().Trim();
            //                string ObjType = dr["ObjType"].ToString().Trim();
            //                string NumAtCard = dr["NumAtCard"].ToString().Trim();
            //                CheckedModel ckm = new CheckedModel();
            //                ckm.DocNum = Convert.ToInt32(DocNum);
            //                ckm.ObjType = ObjType;
            //                ckm.NumAtCard = NumAtCard;
            //                arl.Add(ckm);
            //            }
            //        }
            //    }

            //    List<CheckedModel> ResultInvoices = new List<CheckedModel>();

            //    foreach (var row in arl)
            //    {
            //        barEditItemProgressbar.EditValue = 0;
            //        DocumentModel document = null;
            //        InvoiceType = row.ObjType.ToString();
            //        row.DocEntry = SapFactory.GetDocEntry(row.DocNum, row.ObjType);
            //        barEditItemProgressbar.EditValue = 20;
            //        if (InvoiceType == "13")
            //        {
            //            Utils.InvoiceType = "05";
            //            document = SapFactory.GetAR(row.DocEntry);
            //        }
            //        if (InvoiceType == "14")
            //        {
            //            Utils.InvoiceType = "07";
            //            document = SapFactory.GetCR(row.DocEntry);
            //        }
            //        if (InvoiceType == "19")
            //        {
            //            Utils.InvoiceType = "08";
            //            document = SapFactory.GetAP(row.DocEntry);
            //        }
            //        barEditItemProgressbar.EditValue = 30;
            //        if (document == null)
            //            continue;
            //        CancelInvoiceModel model = new CancelInvoiceModel();
            //        model.InvoiceNo = row.NumAtCard;
            //        if (row.NumAtCard.Trim().ToUpper() != document.Header.NumAtCard.Trim().ToUpper())
            //        {
            //            row.Result = document.Header.NumAtCard + " - " + " invaid Invoice no :" + " - " + row.NumAtCard;
            //            ResultInvoices.Add(row);
            //            continue;
            //        }
            //        DateTime IssueDate = Convert.ToDateTime(document.Header.U_InvoiceIssuedDate);
            //        document.Header.U_InvoiceIssuedDate = IssueDate.ToString("yyyyMMdd");

            //        model.StrIssueDate = document.Header.U_InvoiceIssuedDate.Replace("-", "") + "000000";
            //        model.SupplierTaxCode = CompanyInfo.TaxIdNum;
            //        //model.AdditionalReferenceDate = DateTime.Now.ToString("yyyyMMddHHmmss");
            //        model.AdditionalReferenceDate = SapFactory.GetDateTime();
            //        model.AdditionalReferenceDesc = !string.IsNullOrEmpty(document.Header.Comments) ? document.Header.Comments : "HUY_" + document.Header.NumAtCard;

            //        Random rnd = new Random();
            //        barEditItemProgressbar.EditValue = rnd.Next(31, 99);

            //        var invoiceResponse = await restApiServices.CancelInvoiceAsync(model);
            //        if (invoiceResponse != null && string.IsNullOrEmpty(invoiceResponse.ErrorCode))
            //        {
            //            row.Result = "Void successfully";
            //        }
            //        else
            //        {
            //            row.Result = document.Header.NumAtCard + " - " + invoiceResponse.ErrorCode + " - " + invoiceResponse.Description;
            //        }
            //        barEditItemProgressbar.EditValue = 100;
            //        barStaticItemMsg.Caption = $"Message: { row.Result}";
            //        ResultInvoices.Add(row);
            //    }

            //    DataTable dtResult = CreateDatatableFromArray(ResultInvoices);

            //    string FileName = string.Empty;
            //    FileName = ExcelLibs.Export(dtResult, "Result", ExcelLibs.ExcelExtentions.xlsx);
            //    SaveFileDialog sfd = new SaveFileDialog();
            //    sfd.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
            //    sfd.FilterIndex = 2;
            //    sfd.RestoreDirectory = true;

            //    if (sfd.ShowDialog() == DialogResult.OK)
            //    {
            //        File.Copy(FileName, sfd.FileName + ".xlsx");
            //    }
            //    SplashScreenManager.CloseForm(false, 0, this);
            //}
            //catch (Exception ex)
            //{
            //    XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            //finally
            //{
            //    SplashScreenManager.CloseForm(false, 0, this);
            //}

            try
            {
                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                List<CancelList> arl = new List<CancelList>();
                OpenFileDialog op = new OpenFileDialog();
                op.Filter = "Excel File|*.xlsx;*.xls";
                if (op.ShowDialog() == DialogResult.OK)
                {
                    // TODO:

                    var dt = ExcelLibs.Read(op.FileName);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            CancelList ckm = new CancelList();
                            ckm.InvoiceNo = dr["InvoiceNo"].ToString().Trim();
                            ckm.StrIssueDate = dr["StrIssueDate"].ToString().Trim();
                            ckm.SupplierTaxCode = dr["SupplierTaxCode"].ToString().Trim();
                            arl.Add(ckm);
                        }
                    }
                }

                List<CancelList> ResultInvoices = new List<CancelList>();

                foreach (var row in arl)
                {
                    barEditItemProgressbar.EditValue = 0;

                    CancelInvoiceModel model = new CancelInvoiceModel();
                    model.InvoiceNo = row.InvoiceNo;
                    model.StrIssueDate = row.StrIssueDate + "000000";
                    model.SupplierTaxCode = CompanyInfo.TaxIdNum;
                    //model.AdditionalReferenceDate = DateTime.Now.ToString("yyyyMMddHHmmss");
                    model.AdditionalReferenceDate = sapFactory.GetDateTime();
                    model.AdditionalReferenceDesc = "HUY_" + row.InvoiceNo;

                    Random rnd = new Random();
                    barEditItemProgressbar.EditValue = rnd.Next(31, 99);

                    var invoiceResponse = await restApiServices.CancelInvoiceAsync(model);
                    if (invoiceResponse != null && string.IsNullOrEmpty(invoiceResponse.ErrorCode))
                    {
                        row.Result = "Void successfully";
                    }
                    else
                    {
                        row.Result = row.InvoiceNo + " - " + invoiceResponse.ErrorCode + " - " + invoiceResponse.Description;
                    }
                    barEditItemProgressbar.EditValue = 100;
                    barStaticItemMsg.Caption = $"Message: { row.Result}";
                    ResultInvoices.Add(row);
                }

                DataTable dtResult = CreateDatatableFromArray(ResultInvoices);

                string FileName = string.Empty;
                FileName = ExcelLibs.Export(dtResult, "Result", ExcelLibs.ExcelExtentions.xlsx);
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                sfd.FilterIndex = 2;
                sfd.RestoreDirectory = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.Copy(FileName, sfd.FileName + ".xlsx");
                }
                SplashScreenManager.CloseForm(false, 0, this);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SplashScreenManager.CloseForm(false, 0, this);
            }

        }

        private DataTable CreateDatatableFromArray(List<CheckedModel> ckmlst)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("DocNum");
            dt.Columns.Add("ObjType");
            dt.Columns.Add("NumAtCard");
            dt.Columns.Add("Result");
            foreach (var row in ckmlst)
            {
                DataRow dr = dt.NewRow();
                dr["DocNum"] = row.DocNum;
                dr["ObjType"] = row.ObjType;
                dr["NumAtCard"] = row.NumAtCard;
                dr["Result"] = row.Result;
                dt.Rows.Add(dr);
            }

            return dt;
        }

        private DataTable CreateDatatableFromArray(List<CancelList> ckmlst)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("InvoiceNo");
            dt.Columns.Add("StrIssueDate");
            dt.Columns.Add("SupplierTaxCode");
            dt.Columns.Add("Result");
            foreach (var row in ckmlst)
            {
                DataRow dr = dt.NewRow();
                dr["InvoiceNo"] = row.InvoiceNo;
                dr["StrIssueDate"] = row.StrIssueDate;
                dr["SupplierTaxCode"] = row.SupplierTaxCode;
                dr["Result"] = row.Result;
                dt.Rows.Add(dr);
            }

            return dt;
        }

        private DataTable CreateDatatableFromArray(List<CancelListModel> ckmlst)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("InvoiceNo");
            dt.Columns.Add("StrIssueDate");
            dt.Columns.Add("SupplierTaxCode");
            dt.Columns.Add("Result");
            foreach (var row in ckmlst)
            {
                DataRow dr = dt.NewRow();
                dr["InvoiceNo"] = row.InvoiceNo;
                dr["StrIssueDate"] = row.StrIssueDate;
                dr["SupplierTaxCode"] = row.SupplierTaxCode;
                dr["Result"] = row.Result;
                dt.Rows.Add(dr);
            }

            return dt;
        }

        private void barButtonVoidTemplate_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                string FileName = string.Empty;
                FileName = Application.StartupPath + "\\VoidTemplate.xlsx";
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                sfd.FilterIndex = 2;
                sfd.RestoreDirectory = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.Copy(FileName, sfd.FileName + ".xlsx");
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void barButtonGetInvoiceList_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                frmReport frm = new frmReport();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void repositoryItemDateEdit_EditValueChanged(object sender, EventArgs e)
        {
            if (gvMain.PostEditor())
            {
                gvMain.UpdateCurrentRow();
            }
        }

        private async void barButtonCreateTransferInvoice_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                string invoiceType = string.Empty;

                var checkedRows = gvMain.GetSelectedRows();
                if (!checkedRows.Any())
                    return;

                if (!Utils.isAutoRun)
                {
                    var dialog = XtraMessageBox.Show("Có chắc bạn muốn lập/điều chỉnh hóa đơn gộp chiết khấu không?", "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (dialog != DialogResult.OK)
                        return;
                }
                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                List<CheckedModel> arl = new List<CheckedModel>();
                foreach (var row in checkedRows)
                {
                    if (row == -1)
                        continue;
                    CheckedModel ckm = new CheckedModel();
                    ckm.DocEntry = (int)gvMain.GetRowCellValue(row, "DocEntry");
                    ckm.ObjType = gvMain.GetRowCellValue(row, "ObjType").ToString();
                    ckm.IssueDate = (DateTime)gvMain.GetRowCellValue(row, "DocDate");
                    arl.Add(ckm);
                }


                foreach (var row in arl)
                {
                    barEditItemProgressbar.EditValue = 0;
                    invoiceType = row.ObjType;

                    InvoiceModel model = CreateMergeinvoiceModel(row);

                    string InvoiceStatus = sapFactory.GetInvoiceSyncStatus(row.DocEntry, row.ObjType);
                    if (InvoiceStatus != "N")
                    {
                        if (!Utils.isAutoRun)
                            XtraMessageBox.Show("Can not get Invoice information", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        barStaticItemMsg.Caption = $"ERROR : Can not get Invoice information ";
                        return;
                    }
                    if (model == null)
                    {
                        if (!Utils.isAutoRun)
                            XtraMessageBox.Show("Can not get Invoice information", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        barStaticItemMsg.Caption = $"ERROR : Can not get Invoice information ";
                        return;
                    }
                    //API call
                    var result = await restApiServices.CreateInvoiceAsync(model);
                    if (string.IsNullOrEmpty(result.ErrorCode))
                    {
                        //Clipboard.SetText(result.Result.InvoiceNo);
                        barEditItemProgressbar.EditValue = 100;
                        sapFactory.UpdateDocument(row.DocEntry, row.ObjType, model.GeneralInvoiceInfo.TransactionUuid, model.GeneralInvoiceInfo.InvoiceSeries, model.GeneralInvoiceInfo.TemplateCode, result.Result.InvoiceNo, row.IssueDate);

                        //Thread.Sleep(5000);
                        //SetInvoiceFileToSAP(objType, docEntry.ToString(), model.GeneralInvoiceInfo.TemplateCode, CompanyInfo.TaxIdNum, result.Result.InvoiceNo);

                        barStaticItemMsg.Caption = $"Message: { model.GeneralInvoiceInfo.TransactionUuid} - {result.Result.InvoiceNo}";
                        this.TransactionUuid = Guid.NewGuid().ToString();
                    }
                    else
                    {
                        if (!Utils.isAutoRun)
                            XtraMessageBox.Show($"{result.ErrorCode}-{result.Description}");
                        barStaticItemMsg.Caption = $"Message: {result.ErrorCode} - { result.Description}";
                    }
                }
                LoadData();
                SplashScreenManager.CloseForm(false, 0, this);

                if (Utils.GetConfig().IsAutoDownloadPDF)
                    PreviewPDFInvoics(arl);

            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                if (!Utils.isAutoRun)
                    XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                barStaticItemMsg.Caption = $"ERROR : {ex.Message} -  {ex.InnerException} ";
            }
            finally
            {
                SplashScreenManager.CloseForm(false, 0, this);
            }
        }

        public static long ConvertDatetimeToUnixTimeStamp(DateTime date)
        {
            var dateTimeOffset = new DateTimeOffset(date);
            var unixDateTime = dateTimeOffset.ToUnixTimeMilliseconds();
            return unixDateTime;
        }
        private double ConverttoMilliseconds(DateTime date)
        {
            DateTime datenow = new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second);
            DateTimeOffset currDate = new DateTimeOffset(datenow);
            return currDate.ToUnixTimeMilliseconds();
        }
        private DateTime UnixTimeStampToDateTime(string unixTimeStamp)
        {
            double ticks = double.Parse(unixTimeStamp);
            TimeSpan time = TimeSpan.FromMilliseconds(ticks);
            DateTime startdate = new DateTime(1970, 1, 1) + time;
            return startdate;
        }
    }
}
