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
    public partial class SimplePOS : Form
    {
        public SimplePOS(string order_type)
        {
            InitializeComponent();
            lblType.Text = order_type;
		}

        private void SimplePOS_Load(object sender, EventArgs e)
        {

        }
    }
}
