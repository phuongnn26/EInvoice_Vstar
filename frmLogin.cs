using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using LCF_SINVOICE.Services;
using SAPbobsCOM;
using SINVOICE.Factory;
using SINVOICE.Helpers;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace SINVOICE
{
    public partial class frmLogin : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        //public SAPbobsCOM.Company oCompany;
        private ISapFactory sapFactory;
        private ServiceLayerAPI ServiceLayer;

        public frmLogin()
        {
            InitializeComponent();

            sapFactory = My.SapFactory;
            ServiceLayer = Extensions.GenericSingleton<ServiceLayerAPI>.GetInstance();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ServiceLayer.BaseUrl))
                {
                    XtraMessageBox.Show("Cannot find service layer url.", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SplashScreenManager.ShowForm(this, typeof(frmWait), false, false, false, ParentFormState.Locked);
                AppSettings.DbCompany = cmbCompany.Text;
                Models.B1Session b1Session = ServiceLayer.Login(cmbCompany.Text, txtUser.Text, txtPass.Text).Result;
                if (string.IsNullOrEmpty(b1Session.B1SESSION))
                {
                    SplashScreenManager.CloseForm(false, 0, this);
                    XtraMessageBox.Show(b1Session.ErrMsg, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    SplashScreenManager.CloseForm(false, 0, this);
                    var response = ServiceLayer.Logout();
                    Utils.UserName = (txtUser.Text);
                    Utils.SAPConnect = sapFactory.GetSapConnect(AppSettings.ServerNode, cmbCompany.Text, AppSettings.DbUserName, AppSettings.DbPassword);
                    Utils.UserCode = sapFactory.GetUserCode(txtUser.Text);
                    Utils.SuperUser = sapFactory.GetSuperUser(txtUser.Text);

                    string lastversion = sapFactory.GetAppVersion() ?? Application.ProductVersion;
                    if (lastversion != Application.ProductVersion)
                    {
                        SplashScreenManager.CloseForm(false, 0, this);
                        XtraMessageBox.Show(" Please update to version " + lastversion, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        var process = Process.Start("updater.exe", "/checknow");
                        process.Close();
                        return;
                    }

                    frmSInvoice frm = new frmSInvoice();
                    frm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false, 0, this);
                XtraMessageBox.Show(ex.Message, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            //cmbCompany.SelectedIndex = 0;
            try
            {
                WindowsFormsSettings.DefaultLookAndFeel.SetSkinStyle(Utils.GetConfig().SkinName);
            }
            catch { }
            barStaticVersion.Caption = "VStar SInvoice @" + Application.ProductVersion;

            System.Collections.Generic.IEnumerable<string> companyList = null;
            bool isOpenConnect = false;
            if (string.IsNullOrEmpty(AppSettings.ServerNode) || string.IsNullOrEmpty(AppSettings.DbUserName) || string.IsNullOrEmpty(AppSettings.DbPassword))
            {
                isOpenConnect = true;
            }
            else
            {
                //string serverNode = "192.168.5.249:30041";
                //string dbUserName = "SYSTEM";
                //string pass = "LCAdmin@787";
                Utils.SAPConnect = sapFactory.GetSapConnect(AppSettings.ServerNode, AppSettings.DbCompany, AppSettings.DbUserName, AppSettings.DbPassword);
                companyList = sapFactory.GetCompanyList();
                if (companyList == null || !companyList.Any())
                {
                    isOpenConnect = true;
                }
            }

            if (isOpenConnect)
            {
                frmConfigConnect configConnect = new frmConfigConnect();
                configConnect.ShowDialog();
                if (configConnect.isDirty)
                {
                    companyList = configConnect.CompanyList;
                }
                else
                {
                    this.Close();
                }
            }

            if (companyList != null && companyList.Count() > 0)
            {
                cmbCompany.Properties.Items.Clear();
                cmbCompany.Properties.Items.AddRange(companyList.ToArray());
            }
            if (!string.IsNullOrEmpty(AppSettings.DbCompany))
            {
                cmbCompany.SelectedItem = AppSettings.DbCompany;
            }
            else
            {
                cmbCompany.SelectedIndex = 0;
            }

            ServiceLayer.BaseUrl = sapFactory.GetServiceLayerUrl();
        }

        private void txtPass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                btnLogin_Click(null, null);

        }

        private void lblversion_Click(object sender, EventArgs e)
        {
           
        }

        private void barStaticVersion_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if ((ModifierKeys & Keys.Control) == Keys.Control)
                {
                    frmConfigConnect configConnect = new frmConfigConnect();
                    configConnect.ShowDialog();
                    if (configConnect.isDirty)
                    {
                        var companyList = configConnect.CompanyList;
                        if (companyList != null && companyList.Count() > 0)
                        {
                            cmbCompany.Properties.Items.Clear();
                            cmbCompany.Properties.Items.AddRange(companyList.ToArray());
                        }
                    }
                }
                else
                {
                    string lastversion = sapFactory.GetAppVersion() ?? Application.ProductVersion;
                    if (lastversion != Application.ProductVersion)
                    {
                        SplashScreenManager.CloseForm(false, 0, this);
                        XtraMessageBox.Show(" Please update to version " + lastversion, "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        var process = Process.Start("updater.exe.exe", "/checknow");
                        process.Close();
                        return;
                    }
                    else
                    {
                        XtraMessageBox.Show(" Your current version is up to date " + lastversion, "System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch
            {

            }
        }
    }
}