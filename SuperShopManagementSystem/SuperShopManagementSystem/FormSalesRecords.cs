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
    public partial class FormSalesRecords : Form
    {
        private DataAccess Da {  get; set; }
        private FormAdminDashboard FAD {  get; set; }
        public FormSalesRecords()
        {
            InitializeComponent();
            Da = new DataAccess();
            this.PopulateGridView();
        }
        public FormSalesRecords(FormAdminDashboard fAD) : this()
        {
            this.FAD = fAD;
        }
        private void PopulateGridView(string sql = "select * from Sales;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvBill.AutoGenerateColumns = false;
            this.dgvBill.DataSource = ds.Tables[0];
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            this.dtpFrom.Text = DateTime.Now.ToString();
            this.dtpTo.Text = DateTime.Now.ToString();
            this.PopulateGridView();
            this.dgvBill.ClearSelection();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvBill.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please SELECT a ROW First");
                    return;
                }
                var id = this.dgvBill.CurrentRow.Cells[0].Value.ToString();
                DialogResult result = MessageBox.Show("Are You Sure?", "warning!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                {
                    return;
                }
                var sql = "delete from Sales where BillId = '" + id + "';";
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Bill Details DELETED");
                }
                else
                {
                    MessageBox.Show("Bill Details NOT DELETED");
                }
                this.PopulateGridView();
                this.dgvBill.ClearSelection();

            }
            catch(Exception ex)
            {
                MessageBox.Show("Invalid!");

            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.FAD.Show();
            this.Hide();
        }

        private void btnShowSales_Click(object sender, EventArgs e)
        {
            string from = this.dtpFrom.Value.ToString("yyyy-MM-dd");
            string to = this.dtpTo.Value.ToString("yyyy-MM-dd");

            var sql = "select * from sales where Billdate between '" + from + "' and '" + to + "';";
            this.PopulateGridView(sql);
            this.dgvBill.ClearSelection();
        }

        private void showTotal_Click(object sender, EventArgs e)
        {
            try
            {
                string from = this.dtpFrom.Value.ToString("yyyy-MM-dd");
                string to = this.dtpTo.Value.ToString("yyyy-MM-dd");

                var sql = "select sum(BillAmount) from sales where Billdate between '" + from + "' and '" + to + "';";
                var ds= this.Da.ExecuteQuery(sql);
                string total = ds.Tables[0].Rows[0][0].ToString();

                if (string.IsNullOrEmpty(total))
                {
                    MessageBox.Show("Total: 0");
                    return;
                }
                MessageBox.Show("Total: "+total);
            }catch(Exception)
            {
                MessageBox.Show("Invalid1");
            }
            
        }

        private void FormSalesRecords_Load(object sender, EventArgs e)
        {
            this.dgvBill.ClearSelection();
        }
    }
}
