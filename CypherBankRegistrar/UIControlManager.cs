using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CypherBankRegistrar
{
    public class UIControlManager
    {
        #region ComboBox Events
        public static void ComboBoxStatus(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = false;
            }
            else
            {
                e.SuppressKeyPress = true;
            }
        }
        public static void ClearComboBox(Control ComboBoxContainer)
        {
            foreach (Control Ctrl in ComboBoxContainer.Controls)
            {
                if (Ctrl is ComboBox)
                {
                    Ctrl.Text = "";
                }
            }
        }
        #endregion
        #region Form Events
        public static void MainControls(Form MainForm, Boolean Lock)
        {
            try
            {
                foreach (Control Ctrl in MainForm.Controls)
                {
                    if (Ctrl is MenuStrip && Lock == true)
                    {
                        Ctrl.Enabled = false;
                    }
                    else if (Ctrl is MenuStrip && Lock == false)
                    {
                        Ctrl.Enabled = true;
                    }
                    if (Ctrl is Panel && Lock == true)
                    {
                        Ctrl.Enabled = false;
                    }
                    else if (Ctrl is Panel && Lock == false)
                    {
                        Ctrl.Enabled = true;
                    }
                    if (Ctrl is StatusStrip && Lock == true)
                    {
                        Ctrl.Enabled = false;
                    }
                    else if (Ctrl is StatusStrip && Lock == false)
                    {
                        Ctrl.Enabled = true;
                    }
                }
            }
            catch
            {

            }
        }
        public static void ChildFormStatus(Form FormMain, Boolean enabled)
        {
            foreach (Form form in FormMain.OwnedForms)
            {
                if (enabled == true)
                {
                    form.Enabled = true;
                }
                else
                {
                    form.Enabled = false;
                }
            }
        }
        public static void UnloadChildForms(Form FormMain)
        {
            for (int x = Application.OpenForms.Count - 1; x > 0; x--)
            {
                if (Application.OpenForms[x].IsMdiChild && Application.OpenForms[x].Name != "frmDesktop")
                {
                    Application.OpenForms[x].Close();
                }
            }
        }
        public static void LockChildForms(Form FormMain, Form ChildForm, Boolean enabled)
        {
            try
            {
                foreach (Form frm in Application.OpenForms)
                {
                    if (frm.IsMdiChild && enabled == true)
                    {
                        MainControls(FormMain, false);
                        frm.Enabled = true;
                    }
                    else
                    {
                        if (frm.IsMdiChild && frm.Name != ChildForm.Name)
                        {
                            MainControls(FormMain, true);
                            frm.Enabled = false;
                        }
                    }
                }
            }
            catch
            {

            }
        }
        public static void ShowForm(Form ShowForm, Form MainForm)
        {
            bool IsOpen = false;
            foreach (Form frm in Application.OpenForms)
            {
                if (frm.Name == ShowForm.Name)
                {
                    IsOpen = true;
                    frm.Focus();
                    break;
                }
            }
            if (IsOpen == false)
            {
                ShowForm.MdiParent = MainForm;
                ShowForm.TopMost = true;
                ShowForm.Show();
            }
        }
        public static void CloseForm(Form frm)
        {
            frm.Close();
            frm.Dispose();
        }
        #endregion
        #region TextBox Events
        public static void TrimTextBox(Control ControlContainer)
        {
            foreach (Control Ctrl in ControlContainer.Controls)
            {
                if (Ctrl is TextBox)
                {
                    Ctrl.Text = Ctrl.Text.TrimStart();
                }
            }
        }
        public static void ClearTextBox(Control TextBoxContainer)
        {
            foreach (Control Ctrl in TextBoxContainer.Controls)
            {
                if (Ctrl is TextBox)
                {
                    Ctrl.Text = "";
                }
            }
        }
        public static void TextProperCase(TextBox txt)
        {
            CultureInfo cI = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cI.TextInfo;
            txt.Text = textInfo.ToTitleCase(txt.Text);
            txt.Select(txt.Text.Length, 1);
        }
        #endregion
        #region System Validation
        public static void NumbersOnly(KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        public static void ValidationFields()
        {
            MessageBox.Show("Fill all required fields.", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public static void ValidationName()
        {
            MessageBox.Show("Name is already exist.", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion
    }
}
