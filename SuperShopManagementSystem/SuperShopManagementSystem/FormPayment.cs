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
    public partial class FormPayment : Form
    {
        private DataAccess Da {  get; set; }
        private DateTime BillDateTime {  get; set; }
        private FormSalesmenDashboard FSD {  get; set; }
       
        public FormPayment()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }
        private double TotalBill {  get; set; }
        private double ReturnAmount {  get; set; }
        public FormPayment(FormSalesmenDashboard fsd, double totalBill) : this()
        {
            this.FSD = fsd;
            this.lblTotalAmount.Text += totalBill.ToString();
            this.TotalBill = totalBill;
            this.BillDateTime = DateTime.Now;
            
        }
        private void btnPay_Click(object sender, EventArgs e)
        {
            try
            {
                if(this.txtReceiveCash.Text == "")
                {
                    MessageBox.Show("Fill ReceiveCash!");
                    return;
                }
                double tk = Convert.ToDouble(this.txtReceiveCash.Text);

                    if (tk < this.TotalBill)
                    {
                        MessageBox.Show("Not Enough Money!");
                        return;
                    }
                    this.ReturnAmount = tk - this.TotalBill;

                Bill bill = new Bill(this.FSD, this.TotalBill, this.ReturnAmount, this.BillDateTime);
                bill.Show();
                this.Hide();
                this.lblTotalAmount.Text = "Total Amount (TK): ";
                this.SaveBill();

            }
            catch(Exception ex)
            {
                MessageBox.Show("Fill Properly");
            }
               
        }
        private void SaveBill()
        {
            try
            {
                var sql = "insert into Sales values('" + this.AutoIdGenerate() + "'," + this.TotalBill + ",'" + this.BillDateTime.ToString() + "');";
                var count = this.Da.ExecuteDMLQuery(sql);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Invalid!");
            }
        }
        private string AutoIdGenerate()
        {
            try
            {
                var query = "select max(Billid) from Sales;";
                var dt = this.Da.ExecuteQueryTable(query);
                var oldId = dt.Rows[0][0].ToString();
                var s = oldId.Split('-');
                var temp = Convert.ToInt32(s[1]);
                var newId = "B-" + (++temp).ToString("d3");
                return newId;

            }
            catch (Exception ex)
            {
                MessageBox.Show("No Data Available");
                var temp = 0;
                var newId = "B-" + (++temp).ToString("d3");
                return newId;
            }

        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.FSD.Show();
            this.Hide();
        }
    }
}
