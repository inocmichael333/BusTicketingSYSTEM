namespace BusTicketingSYSTEM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void siticoneButton1_Click(object sender, EventArgs e)
        {
            AdminForm adminForm = new AdminForm();
            adminForm.Show();
            this.Hide();
        }

        private void siticonePanel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void siticoneButton2_Click(object sender, EventArgs e)
        {
            /*UserForm userForm = new UserForm();
            userForm.Show();
            this.Hide();*/
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Prevent closing when clicking X - only allow logout button
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
            base.OnFormClosing(e);
        }
    }
}
