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
    public partial class UserForm : Form
    {
        private DashboardUserControl dashboardUserControl;
        public UserForm()
        {
            InitializeComponent();
            dashboardUserControl = new DashboardUserControl();
            LoadUserControl(dashboardUserControl);
        }
        private void LoadUserControl(UserControl control)
        {
            // Clear existing controls in the panel
            dashPanel.Controls.Clear();
            // Dock the new control to fill the panel
            control.Dock = DockStyle.Fill;
            // Add the control to the panel
            dashPanel.Controls.Add(control);
            control.BringToFront(); // Ensure the control is displayed properly
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            headerLabel.Text = "Dashboard";
            LoadUserControl(dashboardUserControl);
        }

        private void siticoneButton20_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }
    }
}
