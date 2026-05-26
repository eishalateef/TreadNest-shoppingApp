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
    public partial class AdminCategoriesSubcategories : Form
    {
        public AdminCategoriesSubcategories()
        {
            InitializeComponent();
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void pannelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pbHome_Click(object sender, EventArgs e)
        {

            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddCategoriesSubcategories acs = new AddCategoriesSubcategories();
            acs.ShowDialog();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteCategoriesSubcategories dcs = new DeleteCategoriesSubcategories();
           dcs.ShowDialog();
        }
    }
}
