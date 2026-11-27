using System;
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
    public partial class FormAdminDashboard : Form
    {
        private FormLogin Flogin {  get; set; }
        private string Id {  get; set; }
        public FormAdminDashboard()
        {
            InitializeComponent();
        }
        public FormAdminDashboard(FormLogin flogin, string id, string name) : this()
        {
            this.Flogin = flogin;
            this.lblName.Text += name;
            this.lblId.Text += id;
            this.Id = id;
        }   
        private void btnSignOut_Click(object sender, EventArgs e)
        {
            this.Flogin.Show();
            this.Close();
            this.Flogin.Clear();
        }
        private void lblProduct_Click(object sender, EventArgs e)
        {
            FormProduct fProducct = new FormProduct(this);
            fProducct.Show();
            this.Hide();
        }
        private void lblSalesMen_Click(object sender, EventArgs e)
        {
            FormSalesmen fSalesmen = new FormSalesmen(this);
            fSalesmen.Show();
            this.Hide();
        }
        private void lblChangePassword_Click(object sender, EventArgs e)
        {
             FormCngAdminPass fCngPass = new FormCngAdminPass(this, this.Id);
             fCngPass.Show();
             this.Hide();  
        }
        private void lblSalesDetailes_Click(object sender, EventArgs e)
        {
            FormSalesRecords FSR = new FormSalesRecords(this);
            FSR.Show();
            this.Hide();
        }
    }
}
