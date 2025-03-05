using Anystore.BLL;
using Anystore.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Anystore.UI
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
           
        }
        loginBLL l = new loginBLL();

        loginDAL dal = new loginDAL();
        public static string loggedIn;
        private string place = "enter ur username";


        private void sub(object sender, EventArgs e)
        {
            if (txtUsername.Text == place)
            {
                txtUsername.Text = "";


            }
        }
        private void add(object sender, EventArgs e)
        {
            if (txtUsername.Text == "")
            {
                txtUsername.Text = place;

            }
        }











        private void pboxClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            l.username = txtUsername.Text;
            l.password = txtPassword.Text;
            l.user_type = cmbUserType.Text;
            if (txtUsername.Text == string.Empty)
            {
                MessageBox.Show("enter ausername");

            }
            else if (txtPassword.Text == string.Empty)
            {
                MessageBox.Show("enter a password");
            }
            else if (cmbUserType.Text == string.Empty)
            {
                MessageBox.Show("select usertype");

            }
            else
            {

                bool sucess = dal.loginCheck(l);
                if (sucess == true)
                {
                    MessageBox.Show("login suceess");
                    this.Hide();
                     loggedIn = l.username;
                    switch (l.user_type)
                    {
                        case "Admin":
                            {
                                FrmAdminDashboard ad = new FrmAdminDashboard();
                                ad.Show();
                               
                            }
                            break;
                        case "User":
                            {
                                frmUserDashboard ud = new frmUserDashboard();
                                ud.Show();
                               
                            }
                            break;
                        default:
                            {
                                MessageBox.Show("invalid user type");

                            }
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("login failed");

                }
            }
        }

        private void pcb1_Click(object sender, EventArgs e)
        {


            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;

            if (!txtPassword.UseSystemPasswordChar)
            {
                pcb1.Image = Image.FromFile(@"C:\Users\91940\Downloads\777494-200.png");
            }

            else
            {

                pcb1.Image = Image.FromFile(@"C:\Users\91940\Downloads\th.jpg");
            }


        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

            //txtUsername.Text = place;
            txtUsername.GotFocus += sub;
            txtUsername.LostFocus += add;




        }

        private void cmbUserType_MouseHover(object sender, EventArgs e)
        {
            cmbUserType.Cursor = Cursors.Hand;
            

        }

       
    }
}
