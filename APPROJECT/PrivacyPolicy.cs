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
    public partial class PrivacyPolicy : Form
    {
        public PrivacyPolicy()
        {
            InitializeComponent();
            this.Size = new Size(820, 1100);


        }
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pannelFooter_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Draw a horizontal line
            // (x1, y1, x2, y2)
            g.DrawLine(Pens.Black, 0, 3, this.ClientSize.Width, 3); // (x1, y1, x2, y2)

        }

        private void pannelHeader_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            // Draw a horizontal line
            // (x1, y1, x2, y2)
            g.DrawLine(Pens.Black, 0, 60, this.ClientSize.Width, 60); // (x1, y1, x2, y2)

            g.DrawLine(Pens.Black, 0, 100, this.ClientSize.Width, 100); // (x1, y1, x2, y2)

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void lbAboutUS_Click(object sender, EventArgs e)
        {
            AboutUs au = new AboutUs();

            au.ShowDialog();
        }

        private void lbContactUS_Click(object sender, EventArgs e)
        {
            ContactUs cu = new ContactUs();
            cu.ShowDialog();
        }

        private void lbReturnExchangePolicy_Click(object sender, EventArgs e)
        {
            ReturnExchangePolicy rep = new ReturnExchangePolicy();
            rep.ShowDialog();
        }

        private void lbStoreLocator_Click(object sender, EventArgs e)
        {
            StoreLocator sl = new StoreLocator();
            sl.ShowDialog();
        }

        private void lbPrivacyPolicy_Click(object sender, EventArgs e)
        {
            PrivacyPolicy pp = new PrivacyPolicy();

            pp.ShowDialog();
        }

        private void lbTermsConditions_Click(object sender, EventArgs e)
        {
            TermsConditions tc = new TermsConditions();
            tc.ShowDialog();
        }

        private void pbUser_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            l.ShowDialog();
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            HomePage h = new HomePage();
            h.ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pbTrolley_Click(object sender, EventArgs e)
        {
            int loggedInUserId = UserSession.LoggedInUserId;
            if (loggedInUserId == 0)
            {
                MessageBox.Show("Please sign in to continue.", "Sign In Required", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            Cart c = new Cart();
            c.ShowDialog();
        }

        private void pbSearch_Click(object sender, EventArgs e)
        {
            Search s = new Search();
            s.ShowDialog();
        }

        private void lbMen_Click(object sender, EventArgs e)
        {

            Search searchForm = new Search();
            searchForm.PerformSearch("Men");
            searchForm.ShowDialog();
        }

        private void lbWomen_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Women");
            searchForm.ShowDialog();
        }

        private void lbAccessories_Click(object sender, EventArgs e)
        {
            Search searchForm = new Search();
            searchForm.PerformSearch("Accessories");
            searchForm.ShowDialog();
        }
    }


}
