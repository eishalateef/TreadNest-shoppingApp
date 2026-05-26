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
    public partial class AdminPage : Form
    {
        public AdminPage()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);

        }

        private void AdminPage_Load(object sender, EventArgs e)
        {

        }

        private void btnStoreLocations_Click(object sender, EventArgs e)
        {
            AdminStoreLocations asl = new AdminStoreLocations();
            asl.ShowDialog();
        }

        private void pbHome_Click(object sender, EventArgs e)
        {

            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void btnCategoriesSubcategories_Click(object sender, EventArgs e)
        {
            AdminCategoriesSubcategories cs = new AdminCategoriesSubcategories();
            cs.ShowDialog();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            AdminOrders ao = new AdminOrders();
            ao.ShowDialog();
        }
    }
}
