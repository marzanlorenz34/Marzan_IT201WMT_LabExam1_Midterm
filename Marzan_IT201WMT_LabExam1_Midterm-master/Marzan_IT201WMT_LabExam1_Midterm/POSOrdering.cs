using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Marzan_IT201WMT_LabExam1_Midterm
{
    public partial class POSOrdering : Form
    {
        public POSOrdering()
        {
            InitializeComponent();
        }

        private void POSOrdering_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string order_type = "DINE IN";
            SimplePOS s = new SimplePOS(order_type);
            s.Show();
		}

        private void button3_Click(object sender, EventArgs e)
        {
			string order_type = "TAKE-OUT";
			SimplePOS s = new SimplePOS(order_type);
			s.Show();
		}
    }
}
