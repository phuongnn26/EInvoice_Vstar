using DevExpress.Printing.Core.PdfExport.Metafile;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using SINVOICE.Extensions;
using SINVOICE.Factory;
using SINVOICE.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace SINVOICE
{

    public partial class frmPreviewInvoice : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private ISapFactory sapFactory;
        InvoiceModel PreviewModel = new InvoiceModel();
        InvoiceModel InvoiceMerge = new InvoiceModel();
        InvoiceModel InvoiceSplit = new InvoiceModel();
        public frmPreviewInvoice(InvoiceModel inInvoiceMerge)
        {
            PreviewModel = inInvoiceMerge;
            InvoiceMerge = inInvoiceMerge;
            InvoiceSplit = inInvoiceMerge;
            InitializeComponent();
            sapFactory = My.SapFactory;
        }
        private void ReloadPreviewModel()
        {
            try
            {
                lblFormVal.Text = PreviewModel.GeneralInvoiceInfo.TemplateCode;
                lblSerialVal.Text = PreviewModel.GeneralInvoiceInfo.InvoiceSeries;

                //lblSOVal.Text = PreviewModel.MetaData[0].StringValue;
                //lblARVal.Text = PreviewModel.MetaData[1].StringValue;
                //lblPOVal.Text = PreviewModel.MetaData[2].StringValue;

                // seller
                lblSellerVal.Text = PreviewModel.SellerInfo.SellerLegalName;
                lblSellerTaxCodeVal.Text = PreviewModel.SellerInfo.SellerTaxCode;
                lblSellerTelVal.Text = PreviewModel.SellerInfo.SellerPhoneNumber;
                lblSellerAddressVal.Text = PreviewModel.SellerInfo.SellerAddressLine;

                // buyer
                lblCustomerVal.Text = PreviewModel.BuyerInfo.BuyerName;
                lblCustomerCompanyNameVal.Text = PreviewModel.BuyerInfo.BuyerLegalName;
                lblCustomerTaxCodeVal.Text = PreviewModel.BuyerInfo.BuyerTaxCode;
                if (PreviewModel.BuyerInfo.BuyerAddressLine != null)
                {
                    lblCustomerAddressVal.Text = PreviewModel.BuyerInfo.BuyerAddressLine.Replace("  ", "");
                }
                else
                {
                    lblCustomerAddressVal.Text = "Người mua không cũng cấp";
                }
                lblCustomerTelVal.Text = PreviewModel.BuyerInfo.BuyerPhoneNumber;

                lblPaymentModeVal.Text = PreviewModel.Payments[0].PaymentMethodName;

                string FormatCurr = string.Empty;
                if (PreviewModel.GeneralInvoiceInfo.CurrencyCode == "VND")
                    FormatCurr = "N0";
                else
                    FormatCurr = "N2";

                DataTable dtview = new DataTable();
                dtview.Columns.Add("ItemCode");
                dtview.Columns.Add("ItemName");
                dtview.Columns.Add("UOM");
                dtview.Columns.Add("Qty", typeof(double));
                dtview.Columns.Add("UnitPrice", typeof(double));
                dtview.Columns.Add("Amount", typeof(double));
                dtview.Columns.Add("Tax", typeof(double));
                dtview.Columns.Add("TaxAmount", typeof(double));
                dtview.Columns.Add("Total", typeof(double));

                foreach (var item in PreviewModel.ItemInfo)
                {
                    DataRow dr = dtview.NewRow();
                    dr["ItemCode"] = item.ItemCode;
                    dr["ItemName"] = item.ItemName;
                    dr["UOM"] = item.UnitName;
                    if (item.Quantity == null)
                        dr["Qty"] = DBNull.Value;
                    else
                        dr["Qty"] = item.Quantity;
                    if (item.UnitPrice == null)
                        dr["UnitPrice"] = DBNull.Value;
                    else
                        dr["UnitPrice"] = item.UnitPrice;

                    int i = 1;
                    if (item.ItemCode == "CKTM")
                        i = -1;
                    dr["Amount"] = item.ItemTotalAmountWithoutTax * i;
                    if (item.TaxPercentage != null)
                    {
                        dr["Tax"] = item.TaxPercentage;
                    }

                    if (item.TaxAmount != null)
                    {
                        dr["TaxAmount"] = item.TaxAmount * i;
                    }

                    dr["Total"] = item.ItemTotalAmountWithTax * i;
                    dtview.Rows.Add(dr);
                }
                gcPreview.DataSource = null;
                gcPreview.DataSource = dtview;

                gvPreview.Columns["Qty"].DisplayFormat.FormatType = FormatType.Numeric;
                gvPreview.Columns["Qty"].DisplayFormat.FormatString = FormatCurr;
                gvPreview.Columns["UnitPrice"].DisplayFormat.FormatType = FormatType.Numeric;
                gvPreview.Columns["UnitPrice"].DisplayFormat.FormatString = FormatCurr;
                gvPreview.Columns["Amount"].DisplayFormat.FormatType = FormatType.Numeric;
                gvPreview.Columns["Amount"].DisplayFormat.FormatString = FormatCurr;
                gvPreview.Columns["Tax"].DisplayFormat.FormatType = FormatType.Numeric;
                gvPreview.Columns["Tax"].DisplayFormat.FormatString = FormatCurr;
                gvPreview.Columns["TaxAmount"].DisplayFormat.FormatType = FormatType.Numeric;
                gvPreview.Columns["TaxAmount"].DisplayFormat.FormatString = FormatCurr;
                gvPreview.Columns["Total"].DisplayFormat.FormatType = FormatType.Numeric;
                gvPreview.Columns["Total"].DisplayFormat.FormatString = FormatCurr;

                gvPreview.BestFitColumns();

                foreach (var tax in PreviewModel.TaxBreakdowns)
                {
                    if (tax.TaxPercentage == 0)
                        txtTax0Val.Text = tax.TaxAmount.ToString(FormatCurr);
                    if (tax.TaxPercentage == 5)
                        txtTax5Val.Text = tax.TaxAmount.ToString(FormatCurr);
                    if (tax.TaxPercentage == 10)
                        txtTax10Val.Text = tax.TaxAmount.ToString(FormatCurr);
                    if (tax.TaxPercentage == 8)
                        txtTax8Val.Text = tax.TaxAmount.ToString(FormatCurr);
                }
                txtTotalWoVal.Text = PreviewModel.SummarizeInfo.TotalAmountWithoutTax.ToString(FormatCurr);
                txtTotalVal.Text = PreviewModel.SummarizeInfo.TotalAmountWithTax.ToString(FormatCurr);
                lblAmtWords.Text = null;
                lblAmtWords.Text = lblAmtWords.Text + PreviewModel.SummarizeInfo.TotalAmountWithTaxInWords;
                txtCurrTotal.Text = PreviewModel.GeneralInvoiceInfo.CurrencyCode;
                txtCurrWoVAT.Text = PreviewModel.GeneralInvoiceInfo.CurrencyCode;
                txtCurrVAT0.Text = PreviewModel.GeneralInvoiceInfo.CurrencyCode;
                txtCurrVAT5.Text = PreviewModel.GeneralInvoiceInfo.CurrencyCode;
                txtCurrVAT8.Text = PreviewModel.GeneralInvoiceInfo.CurrencyCode;
                txtCurrVAT10.Text = PreviewModel.GeneralInvoiceInfo.CurrencyCode;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmPreviewInvoice_Load(object sender, EventArgs e)
        {
            barStaticVersion.Caption = Application.ProductVersion;
            ReloadPreviewModel();
        }

        private void tsSplitInvoice_Toggled(object sender, EventArgs e)
        {
            if (tsSplitInvoice.IsOn)
                PreviewModel = InvoiceMerge;
            else
                PreviewModel = InvoiceSplit;

            ReloadPreviewModel();
        }

        private void btnGetJson_Click(object sender, EventArgs e)
        {
            string json = PreviewModel.ToJson();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Json files (*.json)|*.json|All files (*.*)|*.*";
            sfd.FilterIndex = 2;
            sfd.RestoreDirectory = true;

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                FileStream fParameter = new FileStream(sfd.FileName + ".json", FileMode.Create, FileAccess.Write);
                StreamWriter m_WriterParameter = new StreamWriter(fParameter);
                m_WriterParameter.BaseStream.Seek(0, SeekOrigin.End);
                m_WriterParameter.Write(json);
                m_WriterParameter.Flush();
                m_WriterParameter.Close();
            }
        }

        private void btnGetTxt_Click(object sender, EventArgs e)
        {
            string json = PreviewModel.ToJson();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            sfd.FilterIndex = 2;
            sfd.RestoreDirectory = true;

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                FileStream fParameter = new FileStream(sfd.FileName + ".txt", FileMode.Create, FileAccess.Write);
                StreamWriter m_WriterParameter = new StreamWriter(fParameter);
                m_WriterParameter.BaseStream.Seek(0, SeekOrigin.End);
                m_WriterParameter.Write(json);
                m_WriterParameter.Flush();
                m_WriterParameter.Close();
            }
        }

        private void tblTotal_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                sfd.FilterIndex = 2;
                sfd.RestoreDirectory = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gcPreview.ExportToXlsx(sfd.FileName + ".xlsx");
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
        }
    }
}
