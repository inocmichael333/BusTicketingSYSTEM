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
    public partial class AdminForm : Form
    {
        private ManageUControl manageUControl;
        private DashboardUControl dashboardUControl;
        private AnalyticsUControl analyticsUControl;
        private SettingsUControl settingsUControl;
        private ProfileUControl profileUControl;
        public AdminForm()
        {
            InitializeComponent();
            dashboardUControl = new DashboardUControl();
            manageUControl = new ManageUControl();
            analyticsUControl = new AnalyticsUControl();
            settingsUControl = new SettingsUControl();
            profileUControl = new ProfileUControl();
            LoadUserControl(dashboardUControl);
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
        private void manageBtn_Click(object sender, EventArgs e)
        {
            headerLabel.Text = "Manage";
            LoadUserControl(manageUControl);
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            headerLabel.Text = "Dashboard";
            LoadUserControl(dashboardUControl);
        }

        private void analyticsBtn_Click(object sender, EventArgs e)
        {
            headerLabel.Text = "Analytics";
            LoadUserControl(analyticsUControl);
        }

        private void settingsBtn_Click(object sender, EventArgs e)
        {
            headerLabel.Text = "Settings";
            LoadUserControl(settingsUControl);
        }

        private void profileBtn_Click(object sender, EventArgs e)
        {
            headerLabel.Text = "Admin Profile";
            LoadUserControl(profileUControl);
        }

        private void siticoneButton20_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void siticoneButton21_Click(object sender, EventArgs e)
        {
            headerLabel.Text = "Admin Profile";
            LoadUserControl(profileUControl);
        }
    }
}
