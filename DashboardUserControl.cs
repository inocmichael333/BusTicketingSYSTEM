using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Siticone.Desktop.UI.WinForms;

namespace BusTicketingSYSTEM
{
    public partial class DashboardUserControl : UserControl
    {
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketingSYSTEM.accdb;Mode=Share Deny None;";
        private System.Windows.Forms.Timer panelAnimationTimer;
        private Panel targetPanel;
        private bool isExpanding;
        private const int panelSpeed = 15; // Speed of expansion


        public DashboardUserControl()
        {
            InitializeComponent();
            searchTxtBox.KeyDown += searchTxtBox_KeyDown;
            // Initialize timer
            panelAnimationTimer = new System.Windows.Forms.Timer();
            panelAnimationTimer.Interval = 10; // Adjust for smoothness
            panelAnimationTimer.Tick += panelAnimationTimer_Tick;
            LoadBusesFromDatabase();

        }

        private void DashboardUserControl_Load(object sender, EventArgs e)
        {

        }
        private void TogglePanelExpansion(Panel panel)
        {
            if (panelAnimationTimer.Enabled) return; // Prevent multiple animations

            targetPanel = panel;
            isExpanding = panel.Height == panel.MinimumSize.Height;
            panelAnimationTimer.Start();
        }

        private void panelAnimationTimer_Tick(object sender, EventArgs e)
        {
            if (targetPanel == null) return;

            int minHeight = targetPanel.MinimumSize.Height;
            int maxHeight = targetPanel.MaximumSize.Height;

            if (isExpanding)
            {
                targetPanel.Height += panelSpeed;
                if (targetPanel.Height >= maxHeight)
                {
                    targetPanel.Height = maxHeight;
                    panelAnimationTimer.Stop();
                }
            }
            else
            {
                targetPanel.Height -= panelSpeed;
                if (targetPanel.Height <= minHeight)
                {
                    targetPanel.Height = minHeight;
                    panelAnimationTimer.Stop();
                }
            }
        }

        private void siticoneButton1_Click(object sender, EventArgs e)
        {
            TogglePanelExpansion(gabe1Pnl);
        }

        private void AddNewPanel(int busId, string route, string busName, string schedule, decimal fare, Image img)
        {
            try
            {
                // Main container panel
                SiticonePanel panel = new SiticonePanel
                {
                    Size = new Size(545, 121),
                    MinimumSize = new Size(545, 121),
                    MaximumSize = new Size(545, 585),
                    BorderRadius = 10,
                    BorderThickness = 2,
                    BorderColor = Color.White,
                    FillColor = Color.FromArgb(0x77, 0x8a, 0xd5),
                    Padding = new Padding(5),
                    Margin = new Padding(17, 5, 5, 5),
                };

                panel.ShadowDecoration.Parent = panel;
                panel.ShadowDecoration.Depth = 10;

                // Store bus info in panel's Tag
                panel.Tag = new
                {
                    BusID = busId,
                    BusName = busName,
                    Route = route,
                    Fare = fare
                };

                // Track selected seats
                List<int> selectedSeats = new List<int>();

                // **New Panels**
                SiticonePanel panel2 = new SiticonePanel
                {
                    Size = new Size(183, 437),
                    Location = new Point(16, 133),
                    BorderRadius = 10,
                    BorderThickness = 1,
                    BorderColor = Color.FromArgb(0x77, 0x8a, 0xd5),
                    FillColor = Color.White,
                    BackColor = Color.Transparent
                };

                SiticonePanel panel3 = new SiticonePanel
                {
                    Size = new Size(230, 437),
                    Location = new Point(207, 133),
                    BorderRadius = 10,
                    BorderThickness = 1,
                    BorderColor = Color.FromArgb(0x77, 0x8a, 0xd5),
                    FillColor = Color.White,
                    BackColor = Color.Transparent
                };

                // Bus Image
                PictureBox pictureBox = new PictureBox
                {
                    Size = new Size(93, 71),
                    Location = new Point(7, 30),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = img,
                    BackColor = Color.Transparent,
                };

                // Labels
                Label lblRoute = CreateLabel($"{route}", new Point(108, 48), 10, FontStyle.Regular);
                Label lblBusName = CreateLabel($"{busName}", new Point(11, 10), 8, FontStyle.Regular);
                Label lblSchedule = CreateLabel($"{schedule}", new Point(200, 11), 8, FontStyle.Regular);
                Label lblFare = CreateLabel($"₱{fare}", new Point(381, 45), 11, FontStyle.Bold, Color.Red);

                // Select Button
                SiticoneButton btnSelect = new SiticoneButton
                {
                    Text = "Select",
                    Size = new Size(75, 38),
                    Location = new Point(455, 39),
                    FillColor = Color.White,
                    ForeColor = Color.Black,
                    BorderRadius = 5,
                    Font = new Font("Century Gothic", 7, FontStyle.Regular),
                    Cursor = Cursors.Hand,
                    BackColor = Color.Transparent,
                    PressedColor = ColorTranslator.FromHtml("#4a80eb")
                };

                // Confirm Button
                SiticoneButton btnConfirm = new SiticoneButton
                {
                    Text = "Confirm",
                    Size = new Size(85, 40),
                    Location = new Point(450, 532),
                    FillColor = Color.White,
                    ForeColor = Color.Black,
                    BorderRadius = 5,
                    Font = new Font("Century Gothic", 7, FontStyle.Regular),
                    Cursor = Cursors.Hand,
                    BackColor = Color.Transparent,
                    PressedColor = ColorTranslator.FromHtml("#4a80eb"),
                };

                // Attach event to toggle panel expansion
                btnSelect.Click += (sender, e) => TogglePanelExpansion(panel);

                // **Seat Selection UI in Panel2**
                Label lblSelectSeat = CreateLabel("Select Seat", new Point(15, 16), 10, FontStyle.Bold);
                Label lblVacant = CreateLabel("Vacant", new Point(59, 58), 10, FontStyle.Regular);
                Label lblOccupied = CreateLabel("Occupied", new Point(59, 95), 10, FontStyle.Regular);
                Label lblReserved = CreateLabel("Reserved", new Point(59, 133), 10, FontStyle.Regular);

                Button btnVacant = new Button
                {
                    Size = new Size(23, 24),
                    Location = new Point(18, 58),
                    BackColor = Color.LimeGreen,
                    Enabled = false,
                    FlatStyle = FlatStyle.Flat
                };
                btnVacant.FlatAppearance.BorderSize = 1;
                btnVacant.FlatAppearance.BorderColor = Color.Black;

                Button btnOccupied = new Button
                {
                    Size = new Size(23, 24),
                    Location = new Point(18, 95),
                    BackColor = Color.Red,
                    Enabled = false,
                    FlatStyle = FlatStyle.Flat
                };
                btnOccupied.FlatAppearance.BorderSize = 1;
                btnOccupied.FlatAppearance.BorderColor = Color.Black;

                Button btnReserved = new Button
                {
                    Size = new Size(23, 24),
                    Location = new Point(18, 133),
                    BackColor = Color.Gray,
                    Enabled = false,
                    FlatStyle = FlatStyle.Flat
                };
                btnReserved.FlatAppearance.BorderSize = 1;
                btnReserved.FlatAppearance.BorderColor = Color.Black;

                // Add elements to panel2
                panel2.Controls.Add(lblSelectSeat);
                panel2.Controls.Add(lblVacant);
                panel2.Controls.Add(btnVacant);
                panel2.Controls.Add(lblOccupied);
                panel2.Controls.Add(btnOccupied);
                panel2.Controls.Add(lblReserved);
                panel2.Controls.Add(btnReserved);

                int seatNumber = 1;
                int[] columnX = { 13, 55, 143, 185 }; // X positions for 4 columns
                int startY = 7; // First row Y position
                int rowSpacing = 42; // Space between rows

                Dictionary<int, string> seatData = GetSeatStatus(busId); // Changed to get status strings

                for (int i = 0; i < 40; i++)
                {
                    int columnIndex = i % 4;
                    int rowIndex = i / 4;
                    int currentSeatNumber = i + 1; // Seats 1-40

                    // Check seat status from database
                    string seatStatus = seatData.ContainsKey(currentSeatNumber) ?
                                       seatData[currentSeatNumber] : "Available";

                    Button seatButton = new Button
                    {
                        Size = new Size(35, 35),
                        Location = new Point(columnX[columnIndex], startY + (rowIndex * rowSpacing)),
                        BackColor = GetSeatColor(seatStatus),
                        FlatStyle = FlatStyle.Flat,
                        Text = currentSeatNumber.ToString(),
                        Font = new Font("Segoe UI", 6, FontStyle.Regular),
                        Enabled = seatStatus == "Available", // Only enable if available
                        Tag = new { BusID = busId, SeatNumber = currentSeatNumber }
                    };

                    seatButton.FlatAppearance.BorderSize = 1;
                    seatButton.FlatAppearance.BorderColor = Color.Black;

                    seatButton.Click += (sender, e) =>
                    {
                        Button clickedSeat = (Button)sender;
                        dynamic seatInfo = clickedSeat.Tag;

                        if (clickedSeat.BackColor == Color.LimeGreen)
                        {
                            clickedSeat.BackColor = Color.Yellow;
                            selectedSeats.Add(seatInfo.SeatNumber);
                        }
                        else if (clickedSeat.BackColor == Color.Yellow)
                        {
                            clickedSeat.BackColor = Color.LimeGreen;
                            selectedSeats.Remove(seatInfo.SeatNumber);
                        }

                        btnConfirm.Visible = selectedSeats.Count > 0;
                    };

                    panel3.Controls.Add(seatButton);
                }

                // Confirm button click handler
                btnConfirm.Click += (sender, e) =>
                {
                    if (selectedSeats.Count == 0)
                    {
                        MessageBox.Show("Please select at least one seat", "Selection Required",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    dynamic busInfo = panel.Tag;
                    PaymentForm paymentForm = new PaymentForm(
                        busInfo.BusID,
                        string.Join(", ", selectedSeats),
                        busInfo.BusName,
                        busInfo.Route,
                        busInfo.Fare
                    );

                    paymentForm.ShowDialog();
                    dashboardFlp.Controls.Clear();
                    LoadBusesFromDatabase();
                };

                // Add components to the main panel
                panel.Controls.AddRange(new Control[]
                {
            pictureBox, lblRoute, lblBusName, lblSchedule, lblFare,
            btnSelect, panel2, panel3, btnConfirm
                });

                // Add the panel to the flow layout container
                dashboardFlp?.Controls.Add(panel);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating panel: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                MessageBox.Show($"Error fetching seat status: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return seatData;
        }

        private Color GetSeatColor(string status)
        {
            switch (status)
            {
                case "Occupied": return Color.Red;
                case "Reserved": return Color.Gray;
                case "Available": return Color.LimeGreen;
                default: return Color.LimeGreen; // Default to available
            }
        }
        private Label CreateLabel(string text, Point location, int fontSize, FontStyle fontStyle, Color? foreColor = null)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Microsoft Sans Serif", fontSize, fontStyle),
                ForeColor = foreColor ?? Color.Black,
                Location = location,
                AutoSize = true,
                BackColor = Color.Transparent, // Make it transparent
            };
        }

        public void LoadBusesFromDatabase()
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT BusTable.BusID, BusTable.BusName, BusTable.Schedule, BusTable.Route, BusTable.Fare, BusTable.ImagePath FROM BusTable";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int busId = reader.GetInt32(0);
                            string busName = reader.GetString(1);
                            string schedule = reader.GetString(2);
                            string route = reader.GetString(3);
                            decimal fare = reader.GetDecimal(4);

                            // Fetch image path
                            string imagePath = reader.IsDBNull(5) ? "" : reader.GetString(5);

                            // Determine which image to load
                            Image busImage = (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                                ? LoadImageSafely(imagePath)
                                : LoadImageSafely("bus.png"); // Default image

                            // Add the new bus panel
                            AddNewPanel(busId, route, busName, schedule, fare, busImage);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading buses: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Image LoadImageSafely(string imagePath)
        {
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                try
                {
                    return Image.FromFile(imagePath); // Use Image.FromFile instead of FileStream
                }
                catch (Exception)
                {
                    return LoadImageSafely("bus.png"); // Return default image if error occurs
                }
            }
            return LoadImageSafely("bus.png");
        }
        private Dictionary<int, bool> GetSeatAvailability(int busId)
        {
            Dictionary<int, bool> seatData = new Dictionary<int, bool>();

            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    // Open connection with retry logic
                    int retryCount = 0;
                    while (retryCount < 3)
                    {
                        try
                        {
                            connection.Open();
                            break;
                        }
                        catch (OleDbException)
                        {
                            retryCount++;
                            if (retryCount == 3) throw;
                            System.Threading.Thread.Sleep(100);
                        }
                    }

                    string query = "SELECT SeatNumber, Status FROM SeatsTable WHERE BusID = @BusID";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BusID", busId);
                        using (OleDbDataReader reader = command.ExecuteReader(CommandBehavior.CloseConnection))
                        {
                            while (reader.Read())
                            {
                                int seatNumber = reader.GetInt32(0);
                                string status = reader.GetString(1);
                                bool isOccupied = (status == "Occupied");
                                seatData[seatNumber] = isOccupied;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching seats: {ex.Message}", "Database Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return seatData;
        }

        private void UpdateSeatStatus(int busId, int seatNumber, string status)
        {
            OleDbConnection connection = null;
            OleDbTransaction transaction = null;

            try
            {
                connection = new OleDbConnection(connectionString);

                // Open connection with retry
                int retryCount = 0;
                while (retryCount < 3)
                {
                    try
                    {
                        connection.Open();
                        break;
                    }
                    catch (OleDbException)
                    {
                        retryCount++;
                        if (retryCount == 3) throw;
                        System.Threading.Thread.Sleep(100);
                    }
                }

                transaction = connection.BeginTransaction();

                // [Existing seat update/insert logic...]

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                MessageBox.Show($"Error updating seat status: {ex.Message}", "Database Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void LogErrorToFile(Exception ex, int busId, int seatNumber, bool isOccupied)
        {
            string logPath = Path.Combine(Application.StartupPath, "seat_errors.log");
            string logMessage = $"[{DateTime.Now}] Error updating seat:\n" +
                               $"BusID: {busId}, Seat: {seatNumber}, Status: {(isOccupied ? "occupied" : "available")}\n" +
                               $"Error: {ex.Message}\n" +
                               $"Stack Trace: {ex.StackTrace}\n\n";

            File.AppendAllText(logPath, logMessage);
        }
        private void VerifyDatabaseConnection()
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    MessageBox.Show("Database connection successful!", "Connection Test",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection failed: {ex.Message}", "Connection Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void siticoneButton15_Click(object sender, EventArgs e)
        {

        }
        private void VerifySeatStatus(int busId, int seatNumber)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Status FROM SeatsTable WHERE BusID = @BusID AND SeatNumber = @SeatNumber";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BusID", busId);
                        command.Parameters.AddWithValue("@SeatNumber", seatNumber);
                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            MessageBox.Show($"Seat {seatNumber} status: {result}",
                                          "Verification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error verifying seat: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadBuses(string busName)
        {
            try
            {
                dashboardFlp.Controls.Clear(); // Clear previous results

                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT BusTable.BusID, BusTable.BusName, BusTable.Schedule, BusTable.Route, BusTable.Fare, BusTable.ImagePath " +
                                   "FROM BusTable " +
                                   "WHERE BusTable.BusName = @busName";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@busName", busName);

                        using (OleDbDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int busId = reader.GetInt32(0);
                                string currentBusName = reader.GetString(1);
                                string schedule = reader.GetString(2);
                                string route = reader.GetString(3);
                                decimal fare = reader.GetDecimal(4);

                                // Fetch image path
                                string imagePath = reader.IsDBNull(5) ? "" : reader.GetString(5);

                                // Determine which image to load
                                Image busImage = (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                                    ? LoadImageSafely(imagePath)
                                    : LoadImageSafely("bus.png"); // Default image

                                // Add the new bus panel
                                AddNewPanel(busId, route, currentBusName, schedule, fare, busImage);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading {busName} buses: {ex.Message}", "Database Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gabeBtn_Click(object sender, EventArgs e)
        {
            LoadBuses("Gabe");
        }

        private void corominasBtn_Click(object sender, EventArgs e)
        {
            LoadBuses("Corominas");
        }

        private void calvoBtn_Click(object sender, EventArgs e)
        {
            LoadBuses("Calvo");
        }

        private void ceresLinerBtn_Click(object sender, EventArgs e)
        {
            LoadBuses("Ceres Liner");
        }

        private void metroLinkBtn_Click(object sender, EventArgs e)
        {
            LoadBuses("Metro Link");
        }

        private void sunraysBtn_Click(object sender, EventArgs e)
        {
            LoadBuses("Sunrays");
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            dashboardFlp.Controls.Clear();
            LoadBusesFromDatabase();
        }

        private void siticonePanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void searchTxtBox_Click(object sender, EventArgs e)
        {
        }
        private void SearchBuses(string searchTerm)  // Keep the parameter here
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                // If search box is empty, reload all buses
                dashboardFlp.Controls.Clear();
                LoadBusesFromDatabase();
                return;
            }

            try
            {
                dashboardFlp.Controls.Clear(); // Clear previous results

                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT BusTable.BusID, BusTable.BusName, BusTable.Schedule, BusTable.Route, BusTable.Fare, BusTable.ImagePath " +
                                 "FROM BusTable " +
                                 "WHERE BusTable.BusName LIKE @searchTerm OR BusTable.Route LIKE @searchTerm";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");

                        using (OleDbDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int busId = reader.GetInt32(0);
                                string busName = reader.GetString(1);
                                string schedule = reader.GetString(2);
                                string route = reader.GetString(3);
                                decimal fare = reader.GetDecimal(4);

                                // Fetch image path
                                string imagePath = reader.IsDBNull(5) ? "" : reader.GetString(5);

                                // Determine which image to load
                                Image busImage = (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                                    ? LoadImageSafely(imagePath)
                                    : LoadImageSafely("bus.png"); // Default image

                                // Add the new bus panel
                                AddNewPanel(busId, route, busName, schedule, fare, busImage);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching buses: {ex.Message}", "Database Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void searchTxtBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Prevent the 'ding' sound
                SearchBuses(searchTxtBox.Text.Trim());
            }
        }
    }
}
