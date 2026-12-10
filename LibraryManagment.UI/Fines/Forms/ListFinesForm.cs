using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Fines.Forms
{
    public partial class ListFinesForm : Form
    {
        public ListFinesForm()
        {
            InitializeComponent();
            var headerMovementHelper = new Global.HeaderMovmentHelper(this);
            this.pnlHeader.MouseDown += headerMovementHelper.pnlContent_MouseDown;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ListFinesForm_Load(object sender, EventArgs e)
        {
            dgvFines.DataSource = BLL.FineService.GetAllFines();

            if (dgvFines.Rows.Count <= 0)
            {
                dgvFines.Visible = false;
                lblNoFines.Visible = true;
                lblTotalRecords.Visible = false;
                lblCount.Visible = false;
            }

            lblCount.Text = dgvFines.RowCount.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (FineEditorForm frm=new FineEditorForm())
            {
                frm.ShowDialog();
                ListFinesForm_Load(this, null);
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FineEditorForm frm = new FineEditorForm((int)dgvFines.SelectedRows[0].Cells[0].Value))
            {
                frm.ShowDialog();
                ListFinesForm_Load(this, null);
            }
        }

        private void informationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FineInformationForm frm = new FineInformationForm((int)dgvFines.SelectedRows[0].Cells[0].Value))
                     frm.ShowDialog();
            
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("This Fine Will Be Deleted Are You Sure?","Confirm",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            {
                if (BLL.FineService.DeleteFine((int)dgvFines.SelectedRows[0].Cells[0].Value))
                {
                    MessageBox.Show("Fine Deleted Successfully", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListFinesForm_Load(this,null);
                }
                else
                {
                    MessageBox.Show("Faild To Delete Fine","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
