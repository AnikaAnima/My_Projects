using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace SuperShopManagementSystem
{
    public partial class FormSalesmen : Form
    {
        private DataAccess Da {  get; set; }
        private FormAdminDashboard FAdmin { set; get; }
        public FormSalesmen()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
            this.AutoIdGenerate();
        }
        public FormSalesmen(FormAdminDashboard fAdmin) : this()
        {
            this.FAdmin = fAdmin;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.FAdmin.Show();
            this.Hide();
        }
        private void PopulateGridView(string sql = "select * from Salesman;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvSalesman.AutoGenerateColumns = false;
            this.dgvSalesman.DataSource = ds.Tables[0];
        }

        private void FormSalesmen_Load(object sender, EventArgs e)
        {
            this.dgvSalesman.ClearSelection();
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            this.ClearAll();
            this.PopulateGridView();
            this.dgvSalesman.ClearSelection();
        }
        private void ClearAll()
        {
            this.txtName.Clear();
            this.txtPassword.Clear();
            this.txtSalary.Clear();
            this.cmbStatus.SelectedIndex = -1;
            this.dtpJoiningDate.Value = DateTime.Now;
            this.txtSearch.Clear();
            this.cmbRole.SelectedIndex = 0;

            this.AutoIdGenerate();
           


        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string sql = "select* from Salesman where SalesmanName Like '" + this.txtSearch.Text + "%'";
            this.PopulateGridView(sql);
            this.dgvSalesman.ClearSelection();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvSalesman.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please SELECT a ROW First");
                    return;
                }
                var id = this.dgvSalesman.CurrentRow.Cells[0].Value.ToString();
                DialogResult result = MessageBox.Show("Are You Sure?", "warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                {
                    return;
                }
                var sql = "Delete from Salesman where SalesmanId ='" + id + "';";
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Salesman Details DELETED");
                }
                else
                {
                    MessageBox.Show("Salesman Details NOT DELETED");
                }
                this.PopulateGridView();
                this.ClearAll();
                this.dgvSalesman.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invaild");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Fill the Fields Properly");
                    return;
                }
                var sql = "select * from Salesman where SalesmanId ='" + this.txtId.Text + "';";
                var dt = this.Da.ExecuteQueryTable(sql);
                if(dt.Rows.Count == 1)
                {
                    var query = "update Salesman set SalesmanName = '" + this.txtName.Text + @"', 
                    SalesmanPassword='" + this.txtPassword.Text + @"', 
                    SalesmanJoiningDate='" + this.dtpJoiningDate.Text + @"',
                    SalesmanSalary=" + this.txtSalary.Text + @",
                    SalesmanStatus='" + this.cmbStatus.Text + @"' 
                    where SalesmanId='" + this.txtId.Text + "';";

                    var count = this.Da.ExecuteDMLQuery(query);
                    if (count == 1)
                    {
                        MessageBox.Show("1 Row Updated!");
                    }
                    else
                    {
                        MessageBox.Show("Invalid!");
                    }
                }
                else
                {
                    var query = "insert into Salesman values('" + this.txtId.Text + "','" + this.txtName.Text + "', '" + this.txtPassword.Text + "'," + this.txtSalary.Text + ",'" + this.cmbStatus.Text + "', '" + this.dtpJoiningDate.Text + "','" + this.cmbRole.Text + "');";
                    var count = this.Da.ExecuteDMLQuery(query);
                    if(count == 1)
                    {
                        MessageBox.Show("1 Data Added");
                    }
                    else
                    {
                        MessageBox.Show("Not Added");
                    }
                }
                this.PopulateGridView();
                this.ClearAll();
                this.dgvSalesman.ClearSelection();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Exception");
            }
        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtId.Text) || string.IsNullOrEmpty(this.txtName.Text) ||
                string.IsNullOrEmpty(this.txtPassword.Text) || string.IsNullOrEmpty(this.txtSalary.Text) ||
                string.IsNullOrEmpty(this.dtpJoiningDate.Text) || string.IsNullOrEmpty(this.cmbStatus.Text) || string.IsNullOrEmpty(this.cmbRole.Text))
                return false;
            else
                return true;
        }
        private void AutoIdGenerate()
        {
            try
            {
                var query = "select max(salesmanId) from Salesman;";
                var dt = this.Da.ExecuteQueryTable(query);
                var oldId = dt.Rows[0][0].ToString();
                var s = oldId.Split('-');
                var temp = Convert.ToInt32(s[1]);
                var newId = "S-" + (++temp).ToString("d3");
                this.txtId.Text = newId;
            }
            catch(Exception ex)
            {
                MessageBox.Show("No Data available");
                var temp = 0;
                var newId = "S-" + (++temp).ToString("d3");
                this.txtId.Text = newId;

            }
        }

        private void dgvSalesman_DoubleClick(object sender, EventArgs e)
        {
            this.txtId.Text = this.dgvSalesman.CurrentRow.Cells[0].Value.ToString();
            this.txtName.Text = this.dgvSalesman.CurrentRow.Cells[1].Value.ToString();
            this.txtPassword.Text = this.dgvSalesman.CurrentRow.Cells[2].Value.ToString();
            this.txtSalary.Text = this.dgvSalesman.CurrentRow.Cells[3].Value.ToString();
            this.dtpJoiningDate.Text = this.dgvSalesman.CurrentRow.Cells[4].Value.ToString();
            this.cmbStatus.Text = this.dgvSalesman.CurrentRow.Cells[5].Value.ToString();
            this.cmbRole.Text = this.dgvSalesman.CurrentRow.Cells[6].Value.ToString();
        }
    }
}
