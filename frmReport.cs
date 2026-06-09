using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using Newtonsoft.Json;
using SINVOICE.Factory;
using SINVOICE.Models;
using SINVOICE.Models.ReportModel;
using SINVOICE.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;

namespace SINVOICE
{
    public partial class frmReport : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        RestApiServices restApiServices = new RestApiServices();
        public SInvoiceModel SInvConfig { get; set; }

        private ISapFactory sapFactory;

        public frmReport()
        {
            InitializeComponent();

            sapFactory = My.SapFactory;
        }


        private async void btnViewDetail_Click(object sender, EventArgs e)
        {
            try
            {
                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                CompanyInfoModel CompanyInfo = sapFactory.GetCompanyInfo();

                var getInvoiceListRequest = new InvoiceGetListRequest();
                getInvoiceListRequest.SupplierTaxCode = CompanyInfo.TaxIdNum;
                getInvoiceListRequest.FromDate = deFromDate.DateTime.ToString("dd/MM/yyyy");
                getInvoiceListRequest.ToDate = deTodate.DateTime.ToString("dd/MM/yyyy");
                var fileResponse = await restApiServices.GetInvoiceListAsync(getInvoiceListRequest);

                List<InvoiceData> lstInvoiceData = new List<InvoiceData>();
                foreach (var InvoiceBo in fileResponse.LstInvoiceBo)
                {
                    var r = JsonConvert.DeserializeObject<InvoiceData>(InvoiceBo.InvoiceData);
                    r.GeneralInvoiceInfo.AdjustmentType = InvoiceBo.AdjustmentType;
                    lstInvoiceData.Add(r);
                }


                DisplayDetailGridFromObj(lstInvoiceData);

                SplashScreenManager.CloseForm(false, 0, this);
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public string UnixTimeToDateTime(long unixtime)
        {
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddMilliseconds(unixtime).ToLocalTime();
            //return dtDateTime.ToString("dd/MM/yyyy"); ;
            return dtDateTime.ToString("yyyyMMdd");
        }
        public void DisplayDetailGridFromObj(List<InvoiceData> lstInvoiceData)
        {

            DataTable dt = new DataTable();
            //dt.Columns.Add("invoiceType");
            dt.Columns.Add("adjustmentType");
            dt.Columns.Add("invoiceSeries");
            dt.Columns.Add("invoiceNumber");
            dt.Columns.Add("invoiceNo");
            dt.Columns.Add("invoiceIssuedDate");
            //
            dt.Columns.Add("buyerName");
            dt.Columns.Add("buyerLegalName");
            dt.Columns.Add("buyerTaxCode");
            dt.Columns.Add("buyerAddressLine");
            dt.Columns.Add("buyerPhoneNumber");
            dt.Columns.Add("buyerEmail");
            //
            dt.Columns.Add("lineNumber", typeof(int));
            dt.Columns.Add("itemCode");
            dt.Columns.Add("itemName");
            dt.Columns.Add("unitName");
            dt.Columns.Add("unitPrice", typeof(double));
            dt.Columns.Add("quantity", typeof(double));
            dt.Columns.Add("itemTotalAmountWithoutTax", typeof(double));
            dt.Columns.Add("itemTotalAmountWithTax", typeof(double));
            dt.Columns.Add("taxPercentage", typeof(double));
            dt.Columns.Add("taxAmount", typeof(double));
            //dt.Columns.Add("SO");
            //dt.Columns.Add("AR");
            //dt.Columns.Add("PO");

            foreach (var invData in lstInvoiceData)
            {
                foreach (var iteminfo in invData.ItemInfo)
                {
                    DataRow dr = dt.NewRow();
                    if (invData.GeneralInvoiceInfo.AdjustmentType == "1")
                        dr["adjustmentType"] = "Hóa đơn gốc";
                    else if (invData.GeneralInvoiceInfo.AdjustmentType == "3")
                        dr["adjustmentType"] = "Hóa đơn thay thế";
                    else if (invData.GeneralInvoiceInfo.AdjustmentType == "5")
                        dr["adjustmentType"] = "Hóa đơn điều chỉnh";
                    else if (invData.GeneralInvoiceInfo.AdjustmentType == "7")
                        dr["adjustmentType"] = "Hóa đơn hủy";
                    else
                        dr["adjustmentType"] = invData.GeneralInvoiceInfo.AdjustmentType;

                    //dr["invoiceType"] = invData.GeneralInvoiceInfo.InvoiceType;
                    //dr["templateCode"] = invData.GeneralInvoiceInfo.TemplateCode;
                    dr["invoiceSeries"] = invData.GeneralInvoiceInfo.InvoiceSeries;
                    dr["invoiceNumber"] = invData.GeneralInvoiceInfo.InvoiceNumber;
                    dr["invoiceNo"] = invData.GeneralInvoiceInfo.InvoiceNo;
                    dr["invoiceIssuedDate"] = UnixTimeToDateTime(invData.GeneralInvoiceInfo.InvoiceIssuedDate);

                    dr["buyerName"] = invData.BuyerInfo.BuyerName;
                    dr["buyerLegalName"] = invData.BuyerInfo.BuyerLegalName;
                    dr["buyerTaxCode"] = invData.BuyerInfo.BuyerTaxCode;
                    dr["buyerAddressLine"] = invData.BuyerInfo.BuyerAddressLine;
                    dr["buyerPhoneNumber"] = invData.BuyerInfo.BuyerPhoneNumber;
                    dr["buyerEmail"] = invData.BuyerInfo.BuyerEmail;

                    dr["lineNumber"] = iteminfo.LineNumber;
                    dr["itemCode"] = iteminfo.ItemCode;
                    dr["itemName"] = iteminfo.ItemName;

                    dr["unitPrice"] = iteminfo.UnitPrice;
                    dr["unitName"] = iteminfo.UnitName;

                    dr["quantity"] = iteminfo.Quantity;

                    int i = 1;
                    if (iteminfo.Selection == 3)
                        i = -1;

                    dr["itemTotalAmountWithoutTax"] = iteminfo.ItemTotalAmountWithoutTax * i;
                    dr["itemTotalAmountWithTax"] = iteminfo.ItemTotalAmountWithTax * i;
                    dr["taxPercentage"] = iteminfo.TaxPercentage;
                    dr["taxAmount"] = iteminfo.TaxAmount * i;

                    //foreach (var metadata in invData.Metadata)
                    //{
                    //    if (metadata.KeyTag == "AR")
                    //        dr["AR"] = metadata.StringValue;
                    //    if (metadata.KeyTag == "SO")
                    //        dr["SO"] = metadata.StringValue;
                    //    //if (metadata.KeyTag == "billNo")
                    //    //    dr["PO"] = metadata.StringValue;
                    //}
                    dt.Rows.Add(dr);
                }
            }
            gcReport.DataSource = null;
            gvReport.Columns.Clear();
            gcReport.DataSource = dt;
            gvReport.Columns["invoiceIssuedDate"].DisplayFormat.FormatType = FormatType.DateTime;
            gvReport.Columns["invoiceIssuedDate"].DisplayFormat.FormatString = "G";
            gvReport.Columns["unitPrice"].DisplayFormat.FormatType = FormatType.Numeric;
            gvReport.Columns["unitPrice"].DisplayFormat.FormatString = "N0";
            gvReport.Columns["quantity"].DisplayFormat.FormatType = FormatType.Numeric;
            gvReport.Columns["quantity"].DisplayFormat.FormatString = "N0";
            gvReport.Columns["itemTotalAmountWithoutTax"].DisplayFormat.FormatType = FormatType.Numeric;
            gvReport.Columns["itemTotalAmountWithoutTax"].DisplayFormat.FormatString = "N0";
            gvReport.Columns["itemTotalAmountWithTax"].DisplayFormat.FormatType = FormatType.Numeric;
            gvReport.Columns["itemTotalAmountWithTax"].DisplayFormat.FormatString = "N0";
            gvReport.Columns["taxPercentage"].DisplayFormat.FormatType = FormatType.Numeric;
            gvReport.Columns["taxPercentage"].DisplayFormat.FormatString = "N0";
            gvReport.Columns["taxAmount"].DisplayFormat.FormatType = FormatType.Numeric;
            gvReport.Columns["taxAmount"].DisplayFormat.FormatString = "N0";
            gvReport.BestFitColumns();

        }

        public void DisplayHeaderGridFromObj(List<InvoiceData> lstInvoiceData)
        {

            DataTable dt = new DataTable();
            //dt.Columns.Add("invoiceType");
            dt.Columns.Add("adjustmentType");
            dt.Columns.Add("invoiceSeries");
            dt.Columns.Add("invoiceNumber");
            dt.Columns.Add("invoiceNo");
            dt.Columns.Add("invoiceIssuedDate");
            //
            dt.Columns.Add("buyerName");
            dt.Columns.Add("buyerLegalName");
            dt.Columns.Add("buyerTaxCode");
            dt.Columns.Add("buyerAddressLine");
            dt.Columns.Add("buyerPhoneNumber");
            dt.Columns.Add("buyerEmail");
            //
            dt.Columns.Add("TotalAmountWithoutTax", typeof(double));
            dt.Columns.Add("TotalAmountTax", typeof(double));
            dt.Columns.Add("TotalAmountWithTax", typeof(double));
            //dt.Columns.Add("SO");
            //dt.Columns.Add("AR");
            //dt.Columns.Add("PO");

            foreach (var invData in lstInvoiceData)
            {
                DataRow dr = dt.NewRow();
                if (invData.GeneralInvoiceInfo.AdjustmentType == "1")
                    dr["adjustmentType"] = "Hóa đơn gốc";
                else if (invData.GeneralInvoiceInfo.AdjustmentType == "3")
                    dr["adjustmentType"] = "Hóa đơn thay thế";
                else if (invData.GeneralInvoiceInfo.AdjustmentType == "5")
                    dr["adjustmentType"] = "Hóa đơn điều chỉnh";
                else if (invData.GeneralInvoiceInfo.AdjustmentType == "7")
                    dr["adjustmentType"] = "Hóa đơn hủy";
                else
                    dr["adjustmentType"] = invData.GeneralInvoiceInfo.AdjustmentType;

                //dr["invoiceType"] = invData.GeneralInvoiceInfo.InvoiceType;
                //dr["templateCode"] = invData.GeneralInvoiceInfo.TemplateCode;
                dr["invoiceSeries"] = invData.GeneralInvoiceInfo.InvoiceSeries;
                dr["invoiceNumber"] = invData.GeneralInvoiceInfo.InvoiceNumber;
                dr["invoiceNo"] = invData.GeneralInvoiceInfo.InvoiceNo;
                dr["invoiceIssuedDate"] = UnixTimeToDateTime(invData.GeneralInvoiceInfo.InvoiceIssuedDate);

                dr["buyerName"] = invData.BuyerInfo.BuyerName;
                dr["buyerLegalName"] = invData.BuyerInfo.BuyerLegalName;
                dr["buyerTaxCode"] = invData.BuyerInfo.BuyerTaxCode;
                dr["buyerAddressLine"] = invData.BuyerInfo.BuyerAddressLine;
                dr["buyerPhoneNumber"] = invData.BuyerInfo.BuyerPhoneNumber;
                dr["buyerEmail"] = invData.BuyerInfo.BuyerEmail;

                dr["TotalAmountWithoutTax"] = invData.SummarizeInfo.TotalAmountWithoutTax;
                dr["TotalAmountTax"] = invData.SummarizeInfo.TotalTaxAmount;
                dr["TotalAmountWithTax"] = invData.SummarizeInfo.TotalAmountWithTax;



                //foreach (var metadata in invData.Metadata)
                //{
                //    if (metadata.KeyTag == "AR")
                //        dr["AR"] = metadata.StringValue;
                //    if (metadata.KeyTag == "SO")
                //        dr["SO"] = metadata.StringValue;
                //}
                dt.Rows.Add(dr);
            }

            gcReport.DataSource = null;
            gvReport.Columns.Clear();
            gcReport.DataSource = dt;
           
            gvReport.Columns["invoiceIssuedDate"].DisplayFormat.FormatType = FormatType.DateTime;
            gvReport.Columns["invoiceIssuedDate"].DisplayFormat.FormatString = "G";
            gvReport.Columns["TotalAmountWithoutTax"].DisplayFormat.FormatType = FormatType.Numeric;
            gvReport.Columns["TotalAmountWithoutTax"].DisplayFormat.FormatString = "N0";
            gvReport.Columns["TotalAmountTax"].DisplayFormat.FormatType = FormatType.Numeric;
            gvReport.Columns["TotalAmountTax"].DisplayFormat.FormatString = "N0";
            gvReport.Columns["TotalAmountWithTax"].DisplayFormat.FormatType = FormatType.Numeric;
            gvReport.Columns["TotalAmountWithTax"].DisplayFormat.FormatString = "N0";

            gvReport.BestFitColumns();

        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            barStaticVersion.Caption =  Application.ProductVersion;
            deFromDate.DateTime = DateTime.Now.AddMonths(-1);
            deTodate.DateTime = DateTime.Now;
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

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                sfd.FilterIndex = 2;
                sfd.RestoreDirectory = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gvReport.ExportToXlsx(sfd.FileName + ".xlsx");
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
        }

        private async void btnViewDetail_Click_1(object sender, EventArgs e)
        {
            try
            {
                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                CompanyInfoModel CompanyInfo = sapFactory.GetCompanyInfo();

                var getInvoiceListRequest = new InvoiceGetListRequest();
                getInvoiceListRequest.SupplierTaxCode = CompanyInfo.TaxIdNum;
                getInvoiceListRequest.FromDate = deFromDate.DateTime.ToString("dd/MM/yyyy");
                getInvoiceListRequest.ToDate = deTodate.DateTime.ToString("dd/MM/yyyy");
                var fileResponse = await restApiServices.GetInvoiceListAsync(getInvoiceListRequest);

                List<InvoiceData> lstInvoiceData = new List<InvoiceData>();
                foreach (var InvoiceBo in fileResponse.LstInvoiceBo)
                {
                    var r = JsonConvert.DeserializeObject<InvoiceData>(InvoiceBo.InvoiceData);
                    r.GeneralInvoiceInfo.AdjustmentType = InvoiceBo.AdjustmentType;
                    lstInvoiceData.Add(r);
                }


                DisplayHeaderGridFromObj(lstInvoiceData);

                SplashScreenManager.CloseForm(false, 0, this);
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}