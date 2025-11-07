using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication4
{
    public partial class mainform : Form
    {
        public mainform()
        {
            InitializeComponent();
        }

        private void mainform_Load(object sender, EventArgs e)
        {
            loginform frm = new loginform();
            frm.ShowDialog();
            if (frm.succeeded)
            {
                label1.Text = frm.username;
                pictureBox1.ImageLocation = frm.pic;
            }
            else
                this.Close();
        }
    }
}
