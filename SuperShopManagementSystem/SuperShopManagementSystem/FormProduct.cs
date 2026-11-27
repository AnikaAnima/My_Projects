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
    public partial class FormProduct : Form
    {
        private FormAdminDashboard FAdmin {  get; set; }
        private DataAccess Da {  get; set; }
        public FormProduct()
        {
            InitializeComponent();
            Da = new DataAccess();
            this.PopulateGridView();
            this.AutoIdGenerate();
        }
        public FormProduct(FormAdminDashboard fAdmin):this()
        {
            this.FAdmin = fAdmin;
            
        }
        private void PopulateGridView(string sql = "select * from Product;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvProduct.AutoGenerateColumns = false;
            this.dgvProduct.DataSource = ds.Tables[0];
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            
            this.FAdmin.Show();
            this.Hide();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string sql = "select * from Product where ProductName like '" + this.txtSearch.Text + "%';";
            this.PopulateGridView(sql);
            this.dgvProduct.ClearSelection();
        }
        private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            var sql = "select * from Product where ProductCategory = '" + this.cmbSearch.Text + "';";
            this.PopulateGridView(sql);
            this.dgvProduct.ClearSelection();
        }
        private void ClearAll()
        {
            this.txtName.Clear();
            this.txtCode.Clear();
            this.txtQuantity.Clear();
            this.cmbCategory.SelectedIndex = -1;
            this.txtUnitPrice.Clear();
            this.cmbSearch.SelectedIndex = -1;

            this.txtSearch.Clear();

            this.dgvProduct.ClearSelection();
            this.AutoIdGenerate();
        }
        private void btnClearAll_Click(object sender, EventArgs e)
        {
            this.ClearAll();
            this.PopulateGridView();
            this.dgvProduct.ClearSelection();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidToSave())
                {
                    MessageBox.Show("Fill The Fields Properly");
                    return;
                }
                var query = "select * from product where ProductCode = '"+this.txtCode.Text+"';";
                var dt = this.Da.ExecuteQueryTable(query);
                if(dt.Rows.Count == 1)
                {
                    var sql = @"update Product set 
                               ProductName='" + this.txtName.Text + @"' , 
                               ProductQuantity = " + this.txtQuantity.Text + @", 
                               ProductUnitPrice = " + this.txtUnitPrice.Text + @", 
                               ProductCategory = '" + this.cmbCategory.Text + @"' 
                               where ProductCode = '" + this.txtCode.Text + "';";
                    var count = this.Da.ExecuteDMLQuery(sql);

                    if(count == 1)
                    {
                        MessageBox.Show("Updated");
                    }
                    else
                    {
                        MessageBox.Show("Not Updated!");
                    }

                }
                else
                {
                    var sql = ("insert into Product Values ('" + this.txtCode.Text + "', '" + this.txtName.Text + "'," + this.txtQuantity.Text + ", " + this.txtUnitPrice.Text + ", '" + this.cmbCategory.Text + "')");
                    var count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                    {
                        MessageBox.Show("1 Product added");
                    }
                    else
                    {
                        MessageBox.Show("Invalid2!");
                    }
                }

                    
                this.PopulateGridView();
                this.ClearAll() ;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid!");
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvProduct.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please SELECT a ROW First");
                    return;
                }
                var id = this.dgvProduct.CurrentRow.Cells[0].Value.ToString();

                DialogResult result = MessageBox.Show("Are You Sure?", "warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                {
                    return;
                }
                var sql = "delete from Product where ProductCode = '" + id + "';";
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Product DELETED");
                }
                else
                {
                    MessageBox.Show("Product NOT DELETED");
                }
                this.PopulateGridView();
                this.ClearAll();


            }
            catch (Exception exc)
            {
                MessageBox.Show("Invalid!");
            }
        }
        private void FormProduct_Load(object sender, EventArgs e)
        {
            this.dgvProduct.ClearSelection();
        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtName.Text) || string.IsNullOrEmpty(this.txtCode.Text) ||
                string.IsNullOrEmpty(this.txtQuantity.Text) || string.IsNullOrEmpty(this.txtUnitPrice.Text))
                return false;
            else
                return true;
        }
        private void dgvProduct_DoubleClick(object sender, EventArgs e)
        {
            this.txtCode.Text = this.dgvProduct.CurrentRow.Cells[0].Value.ToString();
            this.txtName.Text = this.dgvProduct.CurrentRow.Cells[1].Value.ToString();
            this.txtQuantity.Text = this.dgvProduct.CurrentRow.Cells[2].Value.ToString();
            this.cmbCategory.Text = this.dgvProduct.CurrentRow.Cells[3].Value.ToString();
            this.txtUnitPrice.Text = this.dgvProduct.CurrentRow.Cells[4].Value.ToString();
        }
        private void AutoIdGenerate()
        {
            try
            {
                var query = "select max(productCode) from Product;";
                var dt = this.Da.ExecuteQueryTable(query);
                var oldId = dt.Rows[0][0].ToString();
                var s = oldId.Split('-');
                var temp = Convert.ToInt32(s[1]);
                var newId = "P-" + (++temp).ToString("d3");
                this.txtCode.Text = newId;

            }
            catch(Exception ex)
            {
                MessageBox.Show("No Data Available");
                var temp = 0;
                var newId = "P-" + (++temp).ToString("d3");
                this.txtCode.Text = newId;
            }
            
        }
        private void FormProduct_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}