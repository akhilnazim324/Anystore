using Anystore.UI;

namespace Anystore
{
    public partial class FrmAdminDashboard : Form
    {
        public FrmAdminDashboard()
        {
            InitializeComponent();
        }




        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUsers user = new frmUsers();
            user.Show();

        }

        private void FrmAdminDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmLogin lg = new frmLogin();
            lg.Show();
            lg.Close();
        }

        private void FrmAdminDashboard_Load(object sender, EventArgs e)
        {
            lblLoggedInUser.Text = frmLogin.loggedIn;
        }
    }
}
