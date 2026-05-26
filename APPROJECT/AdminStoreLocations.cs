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
    public partial class AdminStoreLocations : Form
    {
        public AdminStoreLocations()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void AdminStoreLocations_Load(object sender, EventArgs e)
        {

        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddLocation al = new AddLocation();
            al.ShowDialog();
        }

        private void btnStoreLocations_Click(object sender, EventArgs e)
        {
            UpdateLocation ul = new UpdateLocation();
            ul.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteLocation dl = new DeleteLocation();
            dl.ShowDialog();
        }

      
    }
}
