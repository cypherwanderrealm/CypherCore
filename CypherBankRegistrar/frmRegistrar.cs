using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CypherBankRegistrar
{
    public partial class frmRegistrar : Form
    {
        private frmMain _frmMain;
        public frmRegistrar(frmMain frm)
        {
            InitializeComponent();
            _frmMain = frm;
            #region Button EventHandler
            btnAdd.Click += new EventHandler(btnAdd_Click);
            #endregion
        }
        #region Button Events
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddAccount frmAddAccount = new frmAddAccount(_frmMain);
            UIControlManager.ShowForm(frmAddAccount, _frmMain);
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {

        }
        private void btnView_Click(object sender, EventArgs e)
        {

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            UIControlManager.CloseForm(this);
        }
        #endregion
        #region Form Events

        #endregion
        #region Listview Events

        #endregion
    }
}
