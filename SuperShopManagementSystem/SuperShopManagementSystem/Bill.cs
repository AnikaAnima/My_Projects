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
    public partial class Bill : Form
    {
        public Bill()
        {
            InitializeComponent();
        }
        private FormSalesmenDashboard FSD { get; set; }
        public Bill(FormSalesmenDashboard fp, double totalBill, double returnAmount, DateTime billDateTime):this()
        {
            this.lblBill.Text += totalBill.ToString();
            this.lblReturnAmount.Text += returnAmount.ToString();
            this.lblDateTime.Text += billDateTime.ToString();
            this.FSD = fp;
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            this.FSD.Show();
            this.FSD.ClearAll();
            this.Hide();
        }
    }
}
