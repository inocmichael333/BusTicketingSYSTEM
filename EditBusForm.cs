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
    public partial class EditBusForm : Form
    {
        public int BusId { get; private set; }
        public string Route { get; private set; }
        public string BusName { get; private set; }
        public string OperationTimePeriod { get; private set; }
        public decimal Fare { get; private set; }
        public string BusDriver { get; private set; }
        public string Conductor { get; private set; }
        public string ImagePath { get; private set; }
        public EditBusForm(int busId, string route, string busName, string schedule, decimal fare, string busDriver, string conductor, string imagePath)
        {
            InitializeComponent();
            BusId = busId;

            // Populate form fields with default values
            routeBox.Text = route;
            busnameBox.Text = busName;
            operationtimeBox.Text = schedule;
            fareBox.Text = fare.ToString();
            driverBox.Text = busDriver;
            conductorBox.Text = conductor;

            // Load image if exists
            if (!string.IsNullOrEmpty(imagePath))
            {
                imageBox.Image = Image.FromFile(imagePath);
                ImagePath = imagePath;
            }
        }
        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Select Bus Image"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                ImagePath = openFileDialog.FileName;
                imageBox.Image = Image.FromFile(ImagePath);
            }
        }
        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(routeBox.Text) ||
         string.IsNullOrWhiteSpace(busnameBox.Text) ||
         string.IsNullOrWhiteSpace(operationtimeBox.Text) ||
         !decimal.TryParse(fareBox.Text, out decimal parsedFare))
            {
                MessageBox.Show("Please fill all required fields with valid values", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Route = routeBox.Text;
            BusName = busnameBox.Text;
            OperationTimePeriod = operationtimeBox.Text;
            Fare = parsedFare;
            BusDriver = driverBox.Text;
            Conductor = conductorBox.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void upload_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                ImagePath = openFile.FileName;
                imageBox.Image = Image.FromFile(ImagePath);
            }
        }
    }
}
