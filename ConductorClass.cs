using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace BusTicketingSYSTEM
{
    internal class ConductorClass : TicketingSystem
    {
        private int _busId;
        private string _busName;
        private HashSet<int> _selectedSeats = new HashSet<int>();

        public ConductorClass(int busId, string busName)
        {
            _busId = busId;
            _busName = busName;
        }

        public void AddNewPanel(Panel seatsPanel, int busId, string route, string busName,
                   string schedule, decimal fare, Image img, bool keepSelections = false)
        {
            try
            {
                seatsPanel.Controls.Clear();
                if (!keepSelections)
                {
                    _selectedSeats.Clear();
                }

                int[] columnX = { 133, 211, 362, 440 };
                int startY = 7;
                int rowSpacing = 65;

                Dictionary<int, string> seatData = GetSeatStatus(busId);

                for (int i = 0; i < 40; i++)
                {
                    int columnIndex = i % 4;
                    int rowIndex = i / 4;
                    int currentSeatNumber = i + 1;

                    string seatStatus = seatData.ContainsKey(currentSeatNumber) ? seatData[currentSeatNumber] : "Available";
                    bool isSelected = _selectedSeats.Contains(currentSeatNumber);

                    Button seatButton = new Button
                    {
                        Size = new Size(55, 55),
                        Location = new Point(columnX[columnIndex], startY + (rowIndex * rowSpacing)),
                        BackColor = isSelected ? Color.Yellow : GetSeatColor(seatStatus),
                        FlatStyle = FlatStyle.Flat,
                        Text = currentSeatNumber.ToString(),
                        Font = new Font("Segoe UI", 9),
                        Enabled = seatStatus == "Available",
                        Tag = currentSeatNumber
                    };

                    seatButton.FlatAppearance.BorderSize = 1;
                    seatButton.FlatAppearance.BorderColor = Color.Black;

                    seatButton.Click += (sender, e) =>
                    {
                        Button clickedSeat = (Button)sender;
                        int seatNum = (int)clickedSeat.Tag;

                        if (_selectedSeats.Contains(seatNum))
                        {
                            _selectedSeats.Remove(seatNum);
                            clickedSeat.BackColor = GetSeatColor(seatStatus);
                        }
                        else
                        {
                            _selectedSeats.Add(seatNum);
                            clickedSeat.BackColor = Color.Yellow;
                        }
                    };

                    seatsPanel.Controls.Add(seatButton);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating panel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool SelectSeats()
        {
            // Check if any seats are selected
            if (_selectedSeats.Count == 0)
            {
                MessageBox.Show("Please select at least one seat.", "No Seat Selected",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Ask for confirmation
            DialogResult result = MessageBox.Show($"Confirm purchase of {_selectedSeats.Count} seat(s)?",
                                                "Confirm Purchase",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return false;
            }

            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Get bus details
                    string busQuery = "SELECT Route, Fare FROM BusTable WHERE BusID = @BusID";
                    string route = "";
                    decimal fare = 0;

                    using (OleDbCommand busCommand = new OleDbCommand(busQuery, connection))
                    {
                        busCommand.Parameters.AddWithValue("@BusID", _busId);
                        using (OleDbDataReader busReader = busCommand.ExecuteReader())
                        {
                            if (busReader.Read())
                            {
                                route = busReader["Route"].ToString();
                                fare = Convert.ToDecimal(busReader["Fare"]);
                            }
                        }
                    }

                    // Process each selected seat
                    foreach (int seatNumber in _selectedSeats)
                    {
                        string ticketQuery = @"INSERT INTO TicketTable 
                                  (SeatNumber, BusName, Fare, Status, Route, Code, TicketDate) 
                                  VALUES 
                                  (@SeatNumber, @BusName, @Fare, @Status, @Route, @Code, @TicketDate)";

                        using (OleDbCommand ticketCommand = new OleDbCommand(ticketQuery, connection))
                        {
                            string code = GenerateRandomCode();

                            ticketCommand.Parameters.AddWithValue("@SeatNumber", seatNumber);
                            ticketCommand.Parameters.AddWithValue("@BusName", _busName);
                            ticketCommand.Parameters.AddWithValue("@Fare", "$" + fare.ToString("0.00"));
                            ticketCommand.Parameters.AddWithValue("@Status", "Paid");
                            ticketCommand.Parameters.AddWithValue("@Route", route);
                            ticketCommand.Parameters.AddWithValue("@Code", code);
                            ticketCommand.Parameters.AddWithValue("@TicketDate", DateTime.Now.ToString("M/d/yyyy"));

                            ticketCommand.ExecuteNonQuery();

                            // Update seat status
                            string updateSeatQuery = "UPDATE SeatsTable SET Status = 'Occupied' WHERE BusID = @BusID AND SeatNumber = @SeatNumber";
                            using (OleDbCommand updateCommand = new OleDbCommand(updateSeatQuery, connection))
                            {
                                updateCommand.Parameters.AddWithValue("@BusID", _busId);
                                updateCommand.Parameters.AddWithValue("@SeatNumber", seatNumber);
                                updateCommand.ExecuteNonQuery();
                            }
                        }
                    }

                    MessageBox.Show($"{_selectedSeats.Count} ticket(s) successfully purchased! Seats are now occupied.",
                                  "Success",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing tickets: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public bool ResetSeats()
        {
            DialogResult result = MessageBox.Show("Are you sure you want to reset all occupied seats to Available?",
                                              "Confirm Seat Reset",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return false;
            }

            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    string updateQuery = "UPDATE SeatsTable SET Status = 'Available' WHERE BusID = @BusID AND Status = 'Occupied'";

                    using (OleDbCommand command = new OleDbCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@BusID", _busId);
                        int rowsAffected = command.ExecuteNonQuery();

                        MessageBox.Show($"Successfully reset {rowsAffected} seat(s) to Available status.",
                                      "Reset Successful",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resetting seats: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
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
    }
}