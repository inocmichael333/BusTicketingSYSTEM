using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace BusTicketingSYSTEM
{
    public partial class ConductorForm : Form
    {
        private int _busId;
        private string _busName;
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketingSYSTEM.accdb;Mode=Share Deny None;";
        private List<int> selectedSeats = new List<int>();
        private ConductorClass _conductor;

        public ConductorForm(int busId, string busName)
        {
            InitializeComponent();
            _busId = busId;
            _busName = busName;
            _conductor = new ConductorClass(busId, busName);
            busNameLabel.Text = $"{_busName} - Bus ID: {_busId}";
            // Optional mock data if route/schedule/fare not yet available
            _conductor.AddNewPanel(seatsPanel, _busId, "Sample Route", _busName, "Sample Schedule", 50m, null);
            selectSeatBtn.BringToFront();
        }

        private void AddNewPanel(int busId, string route, string busName, string schedule, decimal fare, Image img)
        {
            try
            {
                seatsPanel.Controls.Clear();

                int[] columnX = { 133, 211, 362, 440 };
                int startY = 7;
                int rowSpacing = 65;

                Dictionary<int, string> seatData = GetSeatStatus(busId);

                // Load seat icons with better error handling
                Image availableSeatImage = null;
                Image occupiedSeatImage = null;
                Image selectedSeatImage = CreateColoredImage(Color.Yellow); // Optional yellow for selected

                try
                {
                    string appPath = Application.StartupPath;
                    string greenPath = Path.Combine(appPath, "Images", "green.png");
                    string redPath = Path.Combine(appPath, "Images", "red.png");

                    // Debug: Show image path
                    // MessageBox.Show("Looking for green.png at: " + greenPath);

                    availableSeatImage = Image.FromFile(greenPath);  // Green = available
                    occupiedSeatImage = Image.FromFile(redPath);     // Red = occupied
                }
                catch (Exception imgEx)
                {
                    MessageBox.Show($"Error loading seat images: {imgEx.Message}");
                    availableSeatImage = CreateColoredImage(Color.LimeGreen);
                    occupiedSeatImage = CreateColoredImage(Color.Red);
                }

                for (int i = 0; i < 40; i++)
                {
                    int columnIndex = i % 4;
                    int rowIndex = i / 4;
                    int currentSeatNumber = i + 1;

                    string seatStatus = seatData.ContainsKey(currentSeatNumber) ? seatData[currentSeatNumber] : "Available";

                    PictureBox seatPictureBox = new PictureBox
                    {
                        Size = new Size(55, 55),
                        Location = new Point(columnX[columnIndex], startY + (rowIndex * rowSpacing)),
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        Tag = new { BusID = busId, SeatNumber = currentSeatNumber }
                    };

                    if (seatStatus == "Available")
                    {
                        seatPictureBox.Image = availableSeatImage;
                        seatPictureBox.Cursor = Cursors.Hand;

                        seatPictureBox.Click += (sender, e) =>
                        {
                            PictureBox clickedSeat = (PictureBox)sender;
                            dynamic seatInfo = clickedSeat.Tag;

                            if (clickedSeat.Image == availableSeatImage)
                            {
                                clickedSeat.Image = selectedSeatImage;
                                selectedSeats.Add(seatInfo.SeatNumber);
                            }
                            else
                            {
                                clickedSeat.Image = availableSeatImage;
                                selectedSeats.Remove(seatInfo.SeatNumber);
                            }
                        };
                    }
                    else if (seatStatus == "Occupied")
                    {
                        seatPictureBox.Image = occupiedSeatImage;
                        seatPictureBox.Enabled = false;
                    }

                    seatsPanel.Controls.Add(seatPictureBox);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating panel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Helper method to create colored images if real images fail to load
        private Image CreateColoredImage(Color color)
        {
            Bitmap bmp = new Bitmap(55, 55);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(color);
            }
            return bmp;
        }

        private Dictionary<int, string> GetSeatStatus(int busId)
        {
            Dictionary<int, string> seatData = new Dictionary<int, string>();

            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT SeatNumber, Status FROM SeatsTable WHERE BusID = @BusID";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BusID", busId);
                        using (OleDbDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int seatNumber = reader.GetInt32(0);
                                string status = reader.GetString(1);
                                seatData[seatNumber] = status;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching seat status: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return seatData;
        }

        private Color GetSeatColor(string status)
        {
            return status switch
            {
                "Available" => Color.LimeGreen,
                "Reserved" => Color.Red,
                "Selected" => Color.Yellow,
                _ => Color.Red
            };
        }

        private void selectSeatBtn_Click(object sender, EventArgs e)
        {
            // First get the fare and calculate amount
            decimal farePerSeat = GetBusFare(_busId);
            decimal totalAmount = farePerSeat * selectedSeats.Count;

            // Keep your existing code exactly as-is
            if (_conductor.SelectSeats())
            {
                // Refresh panel by calling AddNewPanel from ConductorClass
                _conductor.AddNewPanel(seatsPanel, _busId, "", _busName, "", 0m, null);
            }


            // Add receipt generation after your existing code
            ShowSimpleReceipt(totalAmount);
        }

        // Helper method to generate random code
        private string GenerateRandomCode()
        {
            Random random = new Random();
            const string chars = "0123456789ABCDEF";
            char[] code = new char[8];

            for (int i = 0; i < 8; i++)
            {
                code[i] = chars[random.Next(chars.Length)];
            }

            return new string(code);
        }
        private void ShowSimpleReceipt(decimal amount)
        {
            MessageBox.Show($"TICKET RECEIPT\n\nBus: {_busName}\nTotal Amount: {amount:C}",
                           "Receipt",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Information);
        }
        private void siticoneButton20_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
        private void resetSeats_Click(object sender, EventArgs e)
        {
            if (_conductor.ResetSeats())
            {
                // Refresh the panel if seats were successfully reset
                _conductor.AddNewPanel(seatsPanel, _busId, "", _busName, "", 0m, null);
            }
        }
        private decimal GetBusFare(int busId)
        {
            decimal fare = 0m;
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Fare FROM BusTable WHERE BusID = @BusID";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BusID", busId);
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            fare = Convert.ToDecimal(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching bus fare: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return fare;
        }
        private void standingBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the base fare from BusTable first
                decimal baseFare = GetBusFare(_busId);
                if (baseFare <= 0)
                {
                    MessageBox.Show("Could not determine base fare for this bus.", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Ask for number of passengers
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter number of standing passengers:",
                    "Standing Passengers",
                    "1",
                    -1,
                    -1);

                if (string.IsNullOrWhiteSpace(input))
                {
                    return; // User cancelled
                }

                if (!int.TryParse(input, out int passengerCount) || passengerCount <= 0)
                {
                    MessageBox.Show("Please enter a valid number greater than 0.", "Invalid Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Calculate standing fare (typically less than seated fare)
                decimal standingFare = baseFare * 0.8m; // 20% discount for standing

                // Confirm before saving
                DialogResult confirm = MessageBox.Show(
                    $"Confirm {passengerCount} standing passenger(s) at {standingFare:C} each?\nTotal: {standingFare * passengerCount:C}",
                    "Confirm Standing Tickets",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                // Save to database
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    for (int i = 0; i < passengerCount; i++)
                    {
                        string ticketCode = GenerateRandomCode();
                        string query = @"INSERT INTO TicketTable 
                                (BusName, Fare, Status, Route, SeatNumber, Code, TicketDate) 
                                VALUES 
                                (@BusName, @Fare, 'Paid', @Route, 'N/A', @Code, @TicketDate)";

                        using (OleDbCommand cmd = new OleDbCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@BusName", _busName);
                            cmd.Parameters.AddWithValue("@Fare", standingFare.ToString("0.00"));
                            cmd.Parameters.AddWithValue("@Route", "Standing Passenger");
                            cmd.Parameters.AddWithValue("@Code", ticketCode);
                            cmd.Parameters.AddWithValue("@TicketDate", DateTime.Now.ToString("MM/dd/yyyy"));

                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                // Show receipt
                ShowSimpleReceipt(standingFare * passengerCount);

                MessageBox.Show($"{passengerCount} standing passenger ticket(s) saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving standing tickets: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
