using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperShopManagementSystem
{
    public partial class FormCngAdminPass : Form
    {
        private DataAccess Da {  get; set; }
        private FormAdminDashboard FA {  get; set; }
        private string Id {  get; set; }
        public FormCngAdminPass()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }
        public FormCngAdminPass(FormAdminDashboard fA, string id): this()
        {
            this.FA = fA;
            this.Id = id;
        }
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if(this.txtNewPassword.Text == "" || this.txtConfirmPassword.Text == "")
            {
                MessageBox.Show("Write Password Properly");
                return;
            }
            if(this.txtNewPassword.Text != this.txtConfirmPassword.Text)
            {
                MessageBox.Show("New Password and Confirm Password are not same");
                return;
            }
            
             var sql = "select * from Owner where OwnerId = '" + this.Id + "';";
             var dt = this.Da.ExecuteQueryTable(sql);

             if (dt.Rows.Count == 1)
             {

             var query = "update Owner set OwnerPassword = '" + this.txtNewPassword.Text + "' where OwnerId = '" + this.Id + "';";
             var count = this.Da.ExecuteDMLQuery(query);
             if (count == 1)
             {
                MessageBox.Show("Password Changed");
             }
             else
             {
                MessageBox.Show("Invalid!");
             }
             }
            this.FA.Show();
            this.Close();
        }
        private void ckShow_CheckedChanged(object sender, EventArgs e)
        {
            if (this.ckShow.Checked)
            {
                this.txtNewPassword.UseSystemPasswordChar = true;
                this.txtConfirmPassword.UseSystemPasswordChar = true;
            }else if (!this.ckShow.Checked)
            {
                this.txtNewPassword.UseSystemPasswordChar= false;
                this.txtConfirmPassword.UseSystemPasswordChar = false;
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.FA.Show();
        }
    }
}
