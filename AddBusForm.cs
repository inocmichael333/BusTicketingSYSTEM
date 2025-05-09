using System;
using System.Drawing;
using System.Windows.Forms;

namespace BusTicketingSYSTEM
{
    public partial class AddBusForm : Form
    {
        public string Route { get; private set; }
        public string BusName { get; private set; }
        public string Schedule { get; private set; }
        public decimal Fare { get; private set; }
        public string ImagePath { get; private set; }
        public string Driver { get; private set; }
        public string Conductor { get; private set; }

        public AddBusForm()
        {
            // If using Designer, ensure 'InitializeComponent()' is present
            InitializeComponent();

            // Move UI setup code inside the constructor
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Add New Bus";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;

            upload.Click += (sender, e) =>
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        ImagePath = openFileDialog.FileName;
                        imageBox.Image = Image.FromFile(ImagePath);
                    }
                }
            };

            addBtn.Click += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(routeBox.Text) ||
                    string.IsNullOrWhiteSpace(busnameBox.Text) ||
                    string.IsNullOrWhiteSpace(operationtimeBox.Text) ||
                    string.IsNullOrWhiteSpace(driverBox.Text) || // Ensure Driver field is not empty
                    string.IsNullOrWhiteSpace(conductorBox.Text) || // Ensure Conductor field is not empty
                    !decimal.TryParse(fareBox.Text, out decimal fare))
                {
                    MessageBox.Show("Please fill in all fields correctly.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Route = routeBox.Text;
                BusName = busnameBox.Text;
                Schedule = operationtimeBox.Text;
                Fare = fare;
                Driver = driverBox.Text; // Assign driver name
                Conductor = conductorBox.Text; // Assign conductor name

                this.DialogResult = DialogResult.OK;
                this.Close();
            };


            cancelBtn.Click += (sender, e) => this.Close();

            //this.Controls.AddRange(new Control[] { lblRoute, txtRoute, lblBusName, txtBusName, lblSchedule, txtSchedule, lblFare, txtFare, btnBrowse, pictureBox, btnAdd, btnCancel });
        }
    }
}
