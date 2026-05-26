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
    public partial class AdminOrders : Form
    {
        public AdminOrders()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);
        }

        private void pbHome_Click(object sender, EventArgs e)
        {

            AdminPage ap = new AdminPage();
            ap.ShowDialog();
        }

        private void btnCheckOrders_Click(object sender, EventArgs e)
        {
            CheckOrders co = new CheckOrders();
            co.ShowDialog();
        }

        private void btnCheckOrderDetail_Click(object sender, EventArgs e)
        {
            CheckOrderDetail cod = new CheckOrderDetail();
            cod.ShowDialog();
        }
    }
}
