using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.LookAndFeel.Design;
using SINVOICE.Factory;
using SINVOICE.Helpers;
using SAPbobsCOM;

namespace SINVOICE
{
    public partial class frmConfigConnect : DevExpress.XtraEditors.XtraForm
    {
        public List<string> CompanyList = new List<string>();
        public bool isDirty = false;

        public ISapFactory sapFactory;

        public frmConfigConnect()
        {
            InitializeComponent();

            sapFactory = My.SapFactory;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtServerIP.Text))
            {
                XtraMessageBox.Show("IP Server may not be blank!", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtServerIP.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtLicenseServer.Text))
            {
                XtraMessageBox.Show("License Server may not be blank!", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLicenseServer.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                XtraMessageBox.Show("Username may not be blank!", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                XtraMessageBox.Show("Password may not be blank!", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtServerNode.Text))
            {
                XtraMessageBox.Show("Server Node may not be blank!", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return;
            }

            Helpers.AppSettings.ServerNode = txtServerNode.Text;
            //Helpers.AppSettings.ServerIP = txtServerIP.Text;
            //Helpers.AppSettings.LicenseServer = txtLicenseServer.Text;
            Helpers.AppSettings.DbUserName = txtUsername.Text;
            Helpers.AppSettings.DbPassword = txtPassword.Text;
            Helpers.AppSettings.ServerTypes = cbbServerType.SelectedItem.ToString();

            Utils.SAPConnect = sapFactory.GetSapConnect(txtServerNode.Text, "", txtUsername.Text, txtPassword.Text);
            IEnumerable<string> listDB = sapFactory.GetCompanyList();
            if (listDB != null && listDB.Any())
            {
                CompanyList = listDB.ToList();
                isDirty = true;
                this.Close();
            }
            else
            {
                XtraMessageBox.Show("The server could not be connected, please check again!", "System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtServerIP_EditValueChanged(object sender, EventArgs e)
        {
            txtLicenseServer.Text = txtServerIP.Text;
        }

        private void frmConfigConnect_Load(object sender, EventArgs e)
        {
            //string serverIp = Helpers.AppSettings.ServerIP;
            //txtServerIP.Text = !string.IsNullOrEmpty(serverIp) ? serverIp : null;

            string serverNode = Helpers.AppSettings.ServerNode;
            txtServerNode.Text = !string.IsNullOrEmpty(serverNode) ? serverNode : null;

            //string licenseServer = Helpers.AppSettings.LicenseServer;
            //txtLicenseServer.Text = !string.IsNullOrEmpty(licenseServer) ? licenseServer : null;

            string username = Helpers.AppSettings.DbUserName;
            txtUsername.Text = !string.IsNullOrEmpty(username) ? username : null;

            string password = Helpers.AppSettings.DbPassword;
            txtPassword.Text = !string.IsNullOrEmpty(password) ? password : null;

            List<string> serverTypes = new List<string>();
            var svTypes = Enum.GetValues(typeof(BoDataServerTypes)).Cast<BoDataServerTypes>();

            foreach (var item in svTypes)
            {
                var name = Enum.GetName(typeof(BoDataServerTypes), item);
                if (name != Utils.SapServerTypeKey)
                {
                    //if (name.StartsWith(Utils.ServerTypeKeySql))
                    //{
                    //    int start = Utils.SapServerTypeKey.Length;
                    //    string serverName = name.Substring(start, name.Length - start);
                    //    serverTypes.Add(serverName);
                    //}
                    int start = Utils.SapServerTypeKey.Length;
                    string serverName = name.Substring(start, name.Length - start);
                    serverTypes.Add(serverName);

                }
            }

            cbbServerType.Properties.Items.Clear();
            cbbServerType.Properties.Items.AddRange(serverTypes.ToArray());

            string serverType = Helpers.AppSettings.ServerTypes;
            if (!string.IsNullOrEmpty(serverType))
            {
                cbbServerType.SelectedItem = serverType;
            }
            else
            {
                cbbServerType.SelectedIndex = 0;
            }

        }
    }
}