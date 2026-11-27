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
    public partial class FormSalesmenDashboard : Form
    {
        private FormLogin FormLogin {  get; set; }
        private DataAccess Da {  get; set; }
        public FormSalesmenDashboard()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
        }
        public FormSalesmenDashboard(FormLogin fLogin, string id, string name ) :this()
        {
            this.FormLogin = fLogin;
            this.lblId.Text += id;
            this.lblName.Text += name;
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            
            this.FormLogin.Show();
            this.FormLogin.Clear();
            this.Hide();
        }
        private void PopulateGridView(string sql = "select * from Product;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvProductList.AutoGenerateColumns = false;
            this.dgvProductList.DataSource = ds.Tables[0];

            this.dgvProductList.ClearSelection();
        }
        public void ClearAll()
        {
            this.dgvProductList.ClearSelection();
            this.lvCart.Items.Clear();
            this.lblTotal.Text = "Total: (TK)";
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string sql = "select * from Product where ProductName like '" + this.txtSearch.Text + "%';";

            this.PopulateGridView(sql);
            this.dgvProductList.ClearSelection();
        }
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if(dgvProductList.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvProductList.SelectedRows[0];

                string productId = row.Cells["ProductCode"].Value.ToString();

                string name = row.Cells["ProductName"].Value.ToString();
                string price = row.Cells["ProductUnitPrice"].Value.ToString();
                string availableQuantity = row.Cells["ProductQuantity"].Value.ToString();

                int purchaseQuantity = (int)this.nudQuantity.Value;

                if (purchaseQuantity <= 0)
                {
                    MessageBox.Show("Quantity must be at least 1 !");
                    return;
                }
                if (purchaseQuantity > Convert.ToInt32(availableQuantity))
                {
                    MessageBox.Show("Not Available Quantity");
                    return;
                }
                int updatedQuantity = Convert.ToInt32(availableQuantity) - purchaseQuantity;

                var sqlQuarey = "update Product set ProductQuantity = " + updatedQuantity + " where ProductCode = '" + productId + "';";
                this.Da.ExecuteDMLQuery(sqlQuarey);
                this.PopulateGridView();

                bool found = this.IsinCart(productId, purchaseQuantity);

                if (!found)
                {
                    int total = Convert.ToInt32(price) * purchaseQuantity;
                    string[] arr = { productId.ToString(), name, price, purchaseQuantity.ToString() };
                    ListViewItem item = new ListViewItem(arr);
                    this.lvCart.Items.Add(item);
                }
                this.UpdateTotalprice();
                this.nudQuantity.Value = 0;
            }
            else
            {
                MessageBox.Show("Select a item!");
                return;
            }
        }
        private bool IsinCart(string porductId, int purchaseQuantity)
        { 
            foreach (ListViewItem items in this.lvCart.Items)
            {
                if (items.SubItems[0].Text == porductId)
                {
                    int existingQty = Convert.ToInt32(items.SubItems[3].Text);
                    int newQty = existingQty + purchaseQuantity;
                    items.SubItems[3].Text = newQty.ToString();

                    return true;
                }
            }
            return false;
        }
        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if(this.lvCart.SelectedItems.Count == 0)
            {
                MessageBox.Show("No item Selected");
                return;
            }
            foreach(ListViewItem item in this.lvCart.SelectedItems)
            {
                string productCode = item.SubItems[0].Text;
                int removedQuantity = Convert.ToInt32(item.SubItems[3].Text);

                string sql = "update Product set ProductQuantity = ProductQuantity+" + removedQuantity + " where ProductCode = '" + productCode + "';";
                this.Da.ExecuteDMLQuery(sql);
                this.PopulateGridView();


                this.lvCart.Items.Remove(item);
                this.UpdateTotalprice();
            }
        }
        private void FormSalesmenDashboard_Load(object sender, EventArgs e)
        {
            this.ClearAll();
        }
        private void UpdateTotalprice()
        {
            try
            {
                double total = 0;

                foreach (ListViewItem l in this.lvCart.Items)
                {
                    int price = Convert.ToInt32(l.SubItems[2].Text);
                    int qty = Convert.ToInt32(l.SubItems[3].Text);
                    total += price * qty;
                }
                this.lblTotal.Text = "Total: (TK) " + total.ToString();
                this.TotalBill = total;

            }
            catch(Exception ex)
            {
                MessageBox.Show("No items in cart");
            }
        }
        private double TotalBill {  get; set; }
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if(this.lvCart.Items.Count == 0)
            {
                MessageBox.Show("Cart is Empty!");
                return;
            }
            FormPayment fPayment = new FormPayment(this, this.TotalBill);
            fPayment.Show();
            this.Hide();
        }
    }
}
