namespace CypherBankRegistrar
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            this.Load += new EventHandler(frmMain_Load);
        }
        #region Form Events
        private void frmMain_Load(object sender, EventArgs e)
        {
            frmRegistrar frmRegistrar = new frmRegistrar(this);
            UIControlManager.ShowForm(frmRegistrar, this);
        }
        #endregion
    }
}
