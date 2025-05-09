using System;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Siticone.Desktop.UI.WinForms; 

namespace BusTicketingSYSTEM
{
    public partial class ManageUControl : UserControl
    {
        private readonly AdminClass adminManager = new AdminClass();
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketingSYSTEM.accdb;";

        public ManageUControl()
        {
            InitializeComponent();
        }

        public void LoadBusesFromDatabase()
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT BusTable.BusID, BusTable.BusName, BusTable.Schedule, BusTable.Route, BusTable.Fare, Employees.Driver, Employees.Conductor, BusTable.ImagePath " +
                                   "FROM BusTable LEFT JOIN Employees ON BusTable.BusID = Employees.BusID";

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
                            string driver = reader.IsDBNull(5) ? "N/A" : reader.GetString(5);
                            string conductor = reader.IsDBNull(6) ? "N/A" : reader.GetString(6);

                            // Fetch image path
                            string imagePath = reader.IsDBNull(7) ? "" : reader.GetString(7);

                            // Determine which image to load
                            Image busImage = (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                                ? LoadImageSafely(imagePath)
                                : LoadImageSafely("bus.png"); // Default image

                            // Add the new bus panel
                            AddNewPanel(busId, route, busName, schedule, fare, busImage, driver, conductor);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading buses: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddNewPanel(int busId, string route, string busName, string schedule, decimal fare, Image img, string driver, string conductor)
        {
            try
            {
                SiticonePanel panel = new SiticonePanel
                {
                    Size = new Size(479, 224),
                    BorderRadius = 10, // Rounded corners 778AD5
                    BorderThickness = 2, // Border width
                    BorderColor = Color.White, // White border
                    FillColor = Color.FromArgb(0x77, 0x8a, 0xd5), // Background color
                    Padding = new Padding(5),
                    Margin = new Padding(59, 5, 4, 5),
                };

                // Fix: Set ShadowDecoration.Parent to the panel itself
                panel.ShadowDecoration.Parent = panel;
                panel.ShadowDecoration.Depth = 10; // Adds a soft shadow effect

                PictureBox pictureBox = new PictureBox
                {
                    Size = new Size(170, 170),
                    Location = new Point(1, 20), // Move right by 6 pixels
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = img,
                    BackColor = Color.Transparent, // Make it transparent
                };

                Label lblRoute = CreateLabel($"Route: {route}", new Point(166, 8), 10, FontStyle.Regular);
                Label lblBusName = CreateLabel($"Bus: {busName}", new Point(166, 35), 10, FontStyle.Regular);
                Label lblSchedule = CreateLabel($"Schedule: {schedule}", new Point(166, 60), 10, FontStyle.Regular);
                Label lblFare = CreateLabel($"Fare: ₱ {fare}", new Point(166, 85), 10, FontStyle.Bold, Color.Red);
                Label lblDriver = CreateLabel($"Driver: {driver}", new Point(166, 110), 10, FontStyle.Regular);
                Label lblConductor = CreateLabel($"Conductor: {conductor}", new Point(166, 135), 10, FontStyle.Regular);

                // Create Siticone Button
                SiticoneButton btnEdit = new SiticoneButton
                {
                    Text = "Edit",
                    Size = new Size(70, 38),
                    Location = new Point(397, 178), // Move right by 6 pixels
                    FillColor = Color.White,
                    ForeColor = Color.Black,
                    BorderRadius = 3,
                    Font = new Font("Century Gothic", 8, FontStyle.Regular),
                    Cursor = Cursors.Hand,
                    BackColor = Color.Transparent, // Make it transparent
                    PressedColor = ColorTranslator.FromHtml("#4a80eb")
                };
                btnEdit.Click += (sender, e) => EditBus(busId);

                SiticoneButton btnDelete = new SiticoneButton
                {
                    Text = "Delete",
                    Size = new Size(90, 38),
                    Location = new Point(300, 178), // Move right by 6 pixels
                    FillColor = ColorTranslator.FromHtml("#ea1b64"),
                    ForeColor = Color.Black,
                    BorderRadius = 3,
                    Font = new Font("Century Gothic", 8, FontStyle.Regular),
                    Cursor = Cursors.Hand,
                    BackColor = Color.Transparent, // Make it transparent
                    PressedColor = ColorTranslator.FromHtml("#4a80eb")
                };
                btnDelete.Click += (sender, e) => DeleteBus(busId);

                panel.Controls.AddRange(new Control[] { pictureBox, lblRoute, lblBusName, lblSchedule, lblFare, lblDriver, lblConductor, btnEdit, btnDelete });

                flpBuses?.Controls.Add(panel);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating panel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void RefreshBusList()
        {
            flpBuses.Controls.Clear();
            LoadBusesFromDatabase();
        }
        private void EditBus(int busId)
        {
            adminManager.AdminEditBus(busId, RefreshBusList);
        }
        private void DeleteBus(int busId)
        {
            adminManager.AdminDeleteBus(busId, RefreshBusList);
        }


        private Label CreateLabel(string text, Point location, int fontSize, FontStyle fontStyle, Color? foreColor = null)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Microsoft Sans Serif", fontSize, fontStyle),
                ForeColor = foreColor ?? ColorTranslator.FromHtml("#FEFEFE"),
                Location = location,
                AutoSize = true,
                BackColor = Color.Transparent, // Make it transparent
            };
        }

        private void addBusBtn_Click(object sender, EventArgs e)
        {
            using (AddBusForm form = new AddBusForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    int newBusId = SaveBusToDatabase(form.Route, form.BusName, form.Schedule, form.Fare, form.ImagePath, form.Driver, form.Conductor);

                    if (newBusId > 0)
                    {
                        // Load the new image if available
                        Image busImage = LoadImageSafely(form.ImagePath);

                        // Add new bus panel dynamically
                        AddNewPanel(newBusId, form.Route, form.BusName, form.Schedule, form.Fare, busImage, form.Driver, form.Conductor);

                        MessageBox.Show("Bus successfully added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        // Modify the SaveBusToDatabase method to include seat creation
        private int SaveBusToDatabase(string route, string busName, string schedule, decimal fare, string imagePath, string driver, string conductor)
        {
            OleDbConnection connection = null;
            OleDbTransaction transaction = null;

            try
            {
                connection = new OleDbConnection(connectionString);
                connection.Open();
                transaction = connection.BeginTransaction();

                // Insert bus record
                string insertBusQuery = "INSERT INTO BusTable (BusName, Schedule, Route, Fare, ImagePath) VALUES (@busName, @schedule, @route, @fare, @imagePath)";
                using (OleDbCommand busCommand = new OleDbCommand(insertBusQuery, connection, transaction))
                {
                    busCommand.Parameters.AddWithValue("@busName", busName);
                    busCommand.Parameters.AddWithValue("@schedule", schedule);
                    busCommand.Parameters.AddWithValue("@route", route);
                    busCommand.Parameters.AddWithValue("@fare", fare);
                    busCommand.Parameters.AddWithValue("@imagePath", string.IsNullOrEmpty(imagePath) ? DBNull.Value : (object)imagePath);
                    busCommand.ExecuteNonQuery();
                }

                // Get the new BusID
                int newBusId;
                using (OleDbCommand idCommand = new OleDbCommand("SELECT @@IDENTITY", connection, transaction))
                {
                    newBusId = Convert.ToInt32(idCommand.ExecuteScalar());
                }

                // Insert driver and conductor
                string insertEmployeeQuery = "INSERT INTO Employees (Driver, Conductor, BusID) VALUES (@driver, @conductor, @busId)";
                using (OleDbCommand employeeCommand = new OleDbCommand(insertEmployeeQuery, connection, transaction))
                {
                    employeeCommand.Parameters.AddWithValue("@driver", driver);
                    employeeCommand.Parameters.AddWithValue("@conductor", conductor);
                    employeeCommand.Parameters.AddWithValue("@busId", newBusId);
                    employeeCommand.ExecuteNonQuery();
                }

                // Create seats for the new bus using the same connection and transaction
                CreateBusSeats(newBusId, connection, transaction);

                transaction.Commit();
                return newBusId;
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                MessageBox.Show($"Error saving data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
            finally
            {
                connection?.Close();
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
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadBusesFromDatabase(); // Reload buses from the database
        }
        private void UpdateBusInDatabase(int busId, string route, string busName, string schedule, decimal fare, string busDriver, string conductor, string imagePath)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Update BusTable
                    string updateBusQuery = "UPDATE BusTable SET Route = @route, BusName = @busName, Schedule = @schedule, Fare = @fare, ImagePath = @imagePath WHERE BusID = @busId";
                    using (OleDbCommand busCommand = new OleDbCommand(updateBusQuery, connection))
                    {
                        busCommand.Parameters.AddWithValue("@route", route);
                        busCommand.Parameters.AddWithValue("@busName", busName);
                        busCommand.Parameters.AddWithValue("@schedule", schedule);
                        busCommand.Parameters.AddWithValue("@fare", fare);
                        busCommand.Parameters.AddWithValue("@imagePath", string.IsNullOrEmpty(imagePath) ? DBNull.Value.ToString() : imagePath);
                        busCommand.Parameters.AddWithValue("@busId", busId);
                        busCommand.ExecuteNonQuery();
                    }

                    // Update Employees Table
                    string updateEmployeesQuery = "UPDATE Employees SET Driver = @driver, Conductor = @conductor WHERE BusID = @busId";
                    using (OleDbCommand employeesCommand = new OleDbCommand(updateEmployeesQuery, connection))
                    {
                        employeesCommand.Parameters.AddWithValue("@driver", busDriver);
                        employeesCommand.Parameters.AddWithValue("@conductor", conductor);
                        employeesCommand.Parameters.AddWithValue("@busId", busId);
                        employeesCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating bus: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CreateBusSeats(int busId, OleDbConnection connection, OleDbTransaction transaction)
        {
            try
            {
                // Create 40 seats for the new bus
                for (int seatNumber = 1; seatNumber <= 40; seatNumber++)
                {
                    string insertSeatQuery = "INSERT INTO SeatsTable (BusID, SeatNumber, Status) VALUES (@busId, @seatNumber, 'Available')";
                    using (OleDbCommand command = new OleDbCommand(insertSeatQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@busId", busId);
                        command.Parameters.AddWithValue("@seatNumber", seatNumber);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create seats: " + ex.Message, ex);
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
        private void LoadBuses(string busName)
        {
            try
            {
                flpBuses.Controls.Clear(); // Clear previous results

                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT BusTable.BusID, BusTable.BusName, BusTable.Schedule, BusTable.Route, BusTable.Fare, Employees.Driver, Employees.Conductor, BusTable.ImagePath " +
                                   "FROM BusTable LEFT JOIN Employees ON BusTable.BusID = Employees.BusID " +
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
                                string driver = reader.IsDBNull(5) ? "N/A" : reader.GetString(5);
                                string conductor = reader.IsDBNull(6) ? "N/A" : reader.GetString(6);

                                // Fetch image path
                                string imagePath = reader.IsDBNull(7) ? "" : reader.GetString(7);

                                // Determine which image to load
                                Image busImage = (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                                    ? LoadImageSafely(imagePath)
                                    : LoadImageSafely("bus.png"); // Default image

                                // Add the new bus panel (same as in LoadBusesFromDatabase)
                                AddNewPanel(busId, route, currentBusName, schedule, fare, busImage, driver, conductor);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading {busName} buses: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void allBusBtn_Click(object sender, EventArgs e)
        {
            flpBuses.Controls.Clear();
            LoadBusesFromDatabase();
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

        private void searchTxtBox_Click(object sender, EventArgs e)
        {
        }

        private void searchTxtBox_KeyDown(object sender, KeyEventArgs e)
        {
            string searchText = searchTxtBox.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                flpBuses.Controls.Clear();
                LoadBusesFromDatabase();
                return;
            }

            var searcher = new AdminClass(); // or CustomerClass()
            searcher.SearchBuses(searchText, flpBuses,
                (busId, route, busName, schedule, fare, image, driver, conductor) =>
                {
                    AddNewPanel(busId, route, busName, schedule, fare, image, driver, conductor);
                });
        }
    }
}
