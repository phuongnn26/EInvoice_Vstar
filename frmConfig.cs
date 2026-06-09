using DevExpress.XtraEditors;
using Newtonsoft.Json;
using SINVOICE.Models;
using System;
using System.Configuration;
using System.IO;
using System.Windows.Forms;

namespace SINVOICE
{
    public partial class frmConfig : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public frmConfig()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ConfigModel config = new ConfigModel();
                config.IsSyncCreateARInvoice = tsCreateARInvoice.IsOn;
                config.IsSyncCreateARCreditMemo = tsCreateARCreditMemo.IsOn;
                config.IsSyncCancelARInvoice = tsCancelARInvoice.IsOn;
                config.IsSyncCancelARCreditMemo = tsCancelARCreditMemo.IsOn;
                config.AllowIssueBackDate = tsIssueBackDate.IsOn;
                config.IsSplitDiscount = tsSplitDiscount.IsOn;
                config.IsAutoDownloadPDF = tsPDFDownload.IsOn;
                config.IsDarkMode = tsDarkMode.IsOn;

                if (txtSyncTime.EditValue != null)
                {
                    int timesync;
                    int.TryParse(txtSyncTime.EditValue.ToString(), out timesync);
                    if (timesync <= 0)
                        timesync = 1;
                    config.TimeSync = timesync;
                }

                if (config.IsDarkMode)
                {
                    config.SkinName = "Office 2019 Black";
                }
                else
                {
                    config.SkinName = "Office 2019 Colorful";
                }


                string jsonContent = JsonConvert.SerializeObject(config);
                File.WriteAllText(Utils.GetConfigPath(), jsonContent);

                WindowsFormsSettings.DefaultLookAndFeel.SetSkinStyle(config.SkinName, "Fire Brick");

                DialogResult dialogResult = XtraMessageBox.Show("Save successfully. The system needs to reboot", "System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (dialogResult == DialogResult.OK)
                {
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void frmConfig_Load(object sender, EventArgs e)
        {
            barStaticVersion.Caption = Application.ProductVersion;
            var config = Utils.GetConfig();
            if (config != null)
            {
                tsCreateARInvoice.IsOn = config.IsSyncCreateARInvoice;
                tsCreateARCreditMemo.IsOn = config.IsSyncCreateARCreditMemo;
                tsCancelARInvoice.IsOn = config.IsSyncCancelARInvoice;
                tsCancelARCreditMemo.IsOn = config.IsSyncCancelARCreditMemo;
                tsIssueBackDate.IsOn = config.AllowIssueBackDate;
                tsSplitDiscount.IsOn = config.IsSplitDiscount;
                txtSyncTime.EditValue = config.TimeSync;
                tsPDFDownload.IsOn = config.IsAutoDownloadPDF;
                tsDarkMode.IsOn = config.IsDarkMode;
            }
            if (Utils.SuperUser == "Y")
            {
                grpAdminFunction.Enabled = true;
                grpAuto.Enabled = true;
            }
            else
            {
                grpAdminFunction.Enabled = false;
                grpAuto.Enabled = false;
            }
        }
    }
}
