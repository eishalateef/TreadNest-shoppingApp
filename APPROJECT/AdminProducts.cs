using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPROJECT
{
    public partial class AdminProducts : Form
    {
        public AdminProducts()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void pbHome_Click(object sender, EventArgs e)
        {

            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            UpdateProduct up = new UpdateProduct();
            up.ShowDialog();
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            DeleteProduct dp = new DeleteProduct();
            dp.ShowDialog();
        }
    }
}
