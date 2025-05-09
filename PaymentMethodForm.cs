using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusTicketingSYSTEM
{
    public partial class PaymentMethodForm : Form
    {
        public PaymentMethodForm()
        {
            InitializeComponent();
        }

        private void doneBtn_Click(object sender, EventArgs e)
        {
            if(gcashRadbtn.Checked )
            {
                this.Hide();
            }
            if(paypalRadbtn.Checked)
            {
                this.Hide();
            }
            if(mayaRadbtn.Checked)
            {
                this.Hide();
            }
        }
    }
}
