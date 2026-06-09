using DevExpress.XtraEditors;
using SINVOICE.Factory;
using SINVOICE.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SINVOICE
{
    public partial class frmSearchInvoice : DevExpress.XtraEditors.XtraForm
    {
        public ReloadGridControlDelegate ReloadGridControlDelegate;

        private ISapFactory sapFactory;

        public frmSearchInvoice()
        {
            InitializeComponent();

            sapFactory = My.SapFactory;
        }

        private void frmSearchInvoice_Load(object sender, EventArgs e)
        {
            //deFrom.EditValue = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            //deTo.EditValue = DateTime.Today;
            LoadInvoiceType();
        }

        private void LoadInvoiceType()
        {
            List<InvoiceTypeModel> models = new List<InvoiceTypeModel>();
            models.AddRange(new List<InvoiceTypeModel>
            {
                new InvoiceTypeModel{Code = "01", Name = @"Phát hành - AR Invoice"},
                new InvoiceTypeModel{Code = "03", Name = @"Phát hành - AR Credit Memo"},
                new InvoiceTypeModel{Code = "05", Name = @"Hủy - Canceled AR Invoice"},
                new InvoiceTypeModel{Code = "07", Name = @"Hủy - Canceled AR Credit Memo"},
                new InvoiceTypeModel{Code = "09", Name = @"Danh sách AR Invoice đã phát hành"},
                new InvoiceTypeModel{Code = "11", Name = @"Danh sách AR Credit Memo đã phát hành"},
            });
            lueInvoiceType.Properties.DataSource = models;
            lueInvoiceType.Properties.ValueMember = "Code";
            lueInvoiceType.Properties.DisplayMember = "Name";
            lueInvoiceType.Properties.KeyMember = "Code";
            lueInvoiceType.Properties.ShowHeader = false;
            lueInvoiceType.Properties.ShowFooter = false;
            lueInvoiceType.EditValue = Utils.InvoiceType;
            //deFrom.EditValue = null;
            //deTo.EditValue = null;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (deFrom.EditValue != null)
                    fromDate = (DateTime)deFrom.EditValue;
                if (deTo.EditValue != null)
                    toDate = (DateTime)deTo.EditValue;
                Utils.InvoiceType = lueInvoiceType.EditValue.ToString();

                //SplashScreenManager.ShowForm(typeof(frmWait));
                IEnumerable<Oinv> d = sapFactory.GetDocument(Utils.InvoiceType, fromDate, toDate);
                this.ReloadGridControlDelegate(d, Utils.InvoiceType);
                //SplashScreenManager.CloseForm(false, 000, this);
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lueInvoiceType_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (lueInvoiceType.EditValue.ToString() != "01" && lueInvoiceType.EditValue.ToString() != "02" && lueInvoiceType.EditValue.ToString() != "03" && lueInvoiceType.EditValue.ToString() != "04" &&
                    lueInvoiceType.EditValue.ToString() != "05" && lueInvoiceType.EditValue.ToString() != "06" && lueInvoiceType.EditValue.ToString() != "07" && lueInvoiceType.EditValue.ToString() != "08" &&
                    lueInvoiceType.EditValue.ToString() != "13" && lueInvoiceType.EditValue.ToString() != "14")
                {
                    deFrom.EditValue = DateTime.Now;
                    deTo.EditValue = DateTime.Now;
                }
                else
                {
                    deFrom.EditValue = null;
                    deTo.EditValue = null;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
