using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperShopManagementSystem
{
    public partial class FormLogin : Form
    {
        private DataAccess DA { set; get; }
        public FormLogin()
        {
            InitializeComponent();
            this.DA = new DataAccess();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if(this.chkShowPassword.Checked )
            {
                this.txtPassword.UseSystemPasswordChar = true;
            }else if(!this.chkShowPassword.Checked )
            {
                this.txtPassword.UseSystemPasswordChar= false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string str = this.txtUserId.Text;
            str.Split('-');

            if (str[0] == 'A')
            {
                string sql = "select * from Owner where ownerid = '" + this.txtUserId.Text + "' and OwnerPassword = '" + this.txtPassword.Text + "';";

                var ds = this.DA.ExecuteQuery(sql);

                if (ds.Tables[0].Rows.Count == 1)
                {
                    MessageBox.Show("Welcome Admin");

                    FormAdminDashboard fAdmin = new FormAdminDashboard(this, this.txtUserId.Text, ds.Tables[0].Rows[0][1].ToString());
                    fAdmin.Show();
                    this.Hide();
                    return;

                }
            }
            else if (str[0] == 'S')
            {
                string sql = "select * from Salesman where SalesmanId = '" + this.txtUserId.Text + "' and salesmanPassword = '" + this.txtPassword.Text + "';";
                var ds = this.DA.ExecuteQuery(sql);
                if (ds.Tables[0].Rows.Count == 1)
                {
                    MessageBox.Show("Welcome!");
                    FormSalesmenDashboard fSalesmen = new FormSalesmenDashboard(this, this.txtUserId.Text, ds.Tables[0].Rows[0][1].ToString());

                    fSalesmen.Show();
                    this.Hide();
                    return;
                }
            }
            
            MessageBox.Show("Wrong User Name or Password");
        }
        public void Clear()
        {
            this.txtUserId.Clear();
            this.txtPassword.Clear();
        }

        private void btnCancel_MouseHover(object sender, EventArgs e)
        {
            this.btnCancel.BackColor = Color.Red;
            this.btnCancel.ForeColor = Color.White;
        }

        private void btnCancel_MouseLeave(object sender, EventArgs e)
        {
            this.btnCancel.BackColor = SystemColors.Control;
            this.btnCancel.ForeColor = SystemColors.ControlText;
        }

        private void btnLogin_MouseHover(object sender, EventArgs e)
        {
            this.btnLogin.BackColor = Color.Blue;
            this.btnLogin.ForeColor = Color.WhiteSmoke;
        }
        

        private void btnLogin_MouseLeave(object sender, EventArgs e)
        {
            this.btnLogin.BackColor = SystemColors.Control;
            this.btnLogin.ForeColor = SystemColors.ControlText;
        }
    }
}
