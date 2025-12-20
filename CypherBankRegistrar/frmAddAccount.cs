using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CypherBankRegistrar
{
    public partial class frmAddAccount : Form
    {
        private frmMain _frmMain;
        private bool _isFormatting = false;

        public frmAddAccount(frmMain frm)
        {
            InitializeComponent();
            _frmMain = frm;
            #region Button EventHandler
            btnSave.Click += new EventHandler(btnSave_Click);
            btnCancel.Click += new EventHandler(btnCancel_Click);
            #endregion
            #region ComboBox EventHandler
            cmbAccountType.KeyDown += new KeyEventHandler(cmbAccoutType_KeyDown);
            #endregion
            #region Form EventHandler
            this.FormClosed += new FormClosedEventHandler(frmAddAccount_FormClosed);
            this.Load += new EventHandler(frmAddAccount_Load);
            #endregion
            #region Textbox EventHandler
            txtContactNumber.KeyPress += new KeyPressEventHandler(txtContactNumber_KeyPress);
            txtInitialDeposit.KeyPress += new KeyPressEventHandler(txtInitialDeposit_KeyPress);
            txtInitialDeposit.Leave += new EventHandler(txtInitialDeposit_Leave);
            txtFullname.TextChanged += new EventHandler(txtFullname_TextChanged);
            txtAddress.TextChanged += new EventHandler(txtAddress_TextChanged);
            #endregion
        }
        #region Button Events
        private void btnSave_Click(object sender, EventArgs e)
        {

        }
        private void btnCancel_Click(object sender, EventArgs e)
        { 
            UIControlManager.CloseForm(this);
        }
        #endregion
        #region ComboBox Events
        private void cmbAccoutType_KeyDown(object sender, KeyEventArgs e)
        {
            UIControlManager.ComboBoxStatus(e);
        }
        #endregion
        #region Form Events
        private void frmAddAccount_FormClosed(object sender, FormClosedEventArgs e)
        {
            UIControlManager.LockChildForms(_frmMain, this, true);
        }
        private void frmAddAccount_Load(object sender, EventArgs e)
        {
            UIControlManager.LockChildForms(_frmMain, this, false);
            lblAccountNumber.Text = GenerateAccountNumber();
            string generatedPin = GeneratePin();
            lblPinNumber.Text = generatedPin;
        }
        #endregion
        #region Textbox Events
        private void txtContactNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            UIControlManager.NumbersOnly(e);
        }
        private void txtInitialDeposit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void txtInitialDeposit_Leave(object sender, EventArgs e)
        {
            if (!decimal.TryParse(
                txtInitialDeposit.Text.Replace(",", ""),
                out decimal value))
            {
                txtInitialDeposit.Text = "10,000.00";
                return;
            }

            if (value < 10000)
                value = 10000;

            txtInitialDeposit.Text = value.ToString("N2");
        }

        private void txtFullname_TextChanged(object sender, EventArgs e)
        {
            UIControlManager.TextProperCase(txtFullname);
        }
        private void txtAddress_TextChanged(object sender, EventArgs e)
        {
            UIControlManager.TextProperCase(txtAddress);
        }
        #endregion
        #region GeneratePIN
        string[] weakPins = { "0000", "1234", "1111", "2222", "1212" };
        public string GeneratePin(int length = 4)
        {
            Random random = new Random();
            string pin;

            do
            {
                pin = "";
                for (int i = 0; i < length; i++)
                {
                    pin += random.Next(0, 10).ToString();
                }
            } while (weakPins.Contains(pin));

            return pin;
        }
        #endregion
        #region GenerateAccountNumber
        public string GenerateAccountNumber(int length = 10)
        {
            Random random = new Random();
            string accountNumber = "";

            // First digit: 1 to 9
            accountNumber += random.Next(1, 10).ToString();

            // Remaining digits: 0 to 9
            for (int i = 1; i < length; i++)
            {
                accountNumber += random.Next(0, 10).ToString();
            }

            return accountNumber;
        }

        #endregion
    }
}
