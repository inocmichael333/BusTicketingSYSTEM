using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketingSYSTEM
{
    internal class CustomerClass : TicketingSystem
    {
        private int busID;
        private PictureBox qrCodePictureBox;
        public CustomerClass(int busId, PictureBox qrPictureBox = null)
        {
            this.busID = busId;
            this.qrCodePictureBox = qrPictureBox;
        }
        public void PayOnline(string seatNumbers, string busName, string route, decimal fare)
        {
            try
            {
                // Process payment (now always returns true)
                if (!ProcessPayment()) return;

                string qrContent = GenerateQRContent(busID, seatNumbers, busName, route, fare);
                string ticketCode = qrContent.Split('\n')[1].Replace("ID: ", "").Trim();

                // First update seat status to Occupied
                if (!UpdateSeatStatus(busID, seatNumbers, "Occupied"))
                {
                    MessageBox.Show("Failed to update seat status. Contact support.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Insert "Paid" ticket record
                try
                {
                    using (OleDbConnection connection = new OleDbConnection(connectionString))
                    {
                        connection.Open();
                        string sql = @"INSERT INTO TicketTable 
                        (Code, BusName, Route, seatNumber, Fare, Status, TicketDate)
                        VALUES (@Code, @BusName, @Route, @SeatNumber, @Fare, @Status, @TicketDate)";

                        using (OleDbCommand command = new OleDbCommand(sql, connection))
                        {
                            command.Parameters.Add("@Code", OleDbType.VarChar, 50).Value = ticketCode;
                            command.Parameters.Add("@BusName", OleDbType.VarChar, 100).Value = busName;
                            command.Parameters.Add("@Route", OleDbType.VarChar, 100).Value = route;
                            command.Parameters.Add("@SeatNumber", OleDbType.VarChar, 50).Value = seatNumbers;
                            command.Parameters.Add("@Fare", OleDbType.Currency).Value = fare;
                            command.Parameters.Add("@Status", OleDbType.VarChar, 20).Value = "Paid";
                            command.Parameters.Add("@TicketDate", OleDbType.DBDate).Value = DateTime.Now.Date;

                            command.ExecuteNonQuery();
                        }
                    }

                    // Save the ticket image if we have a QR code picture box
                    if (qrCodePictureBox != null && qrCodePictureBox.Image != null)
                    {
                        SaveCompactTicket(busID, seatNumbers, busName, route, fare, qrCodePictureBox.Image);
                    }

                    MessageBox.Show("Payment successful! Ticket saved.", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (OleDbException dbEx)
                {
                    // If ticket creation fails, revert seat status
                    UpdateSeatStatus(busID, seatNumbers, "Available");

                    string errorDetails = "Database Error:\n";
                    foreach (OleDbError error in dbEx.Errors)
                    {
                        errorDetails += $"{error.Message}\n";
                    }

                    MessageBox.Show($"Payment succeeded but ticket not saved.\n\nError details:\n{errorDetails}\n\nKeep your QR code!",
                                  "Warning",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    UpdateSeatStatus(busID, seatNumbers, "Available");
                    MessageBox.Show($"Payment succeeded but ticket not saved. Error: {ex.Message}",
                                  "Warning",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                UpdateSeatStatus(busID, seatNumbers, "Available");
                MessageBox.Show($"Payment succeeded but ticket not saved. Error: {ex.Message}",
                              "Warning",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
            }
        }

        public void PayCounter(string seatNumbers, string busName, string route, decimal fare)
        {
            string qrContent = GenerateQRContent(busID, seatNumbers, busName, route, fare);
            string ticketCode = qrContent.Split('\n')[1].Replace("ID: ", "").Trim();

            // First reserve the seat before creating the ticket
            if (!UpdateSeatStatus(busID, seatNumbers, "Reserved"))
            {
                MessageBox.Show("Failed to reserve the seat. Please try again or select another seat.",
                              "Reservation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Insert "Pending" ticket record
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"INSERT INTO TicketTable 
                                 (Code, BusName, Route, seatNumber, Fare, Status, TicketDate)
                                 VALUES (?, ?, ?, ?, ?, ?, ?)";

                    using (OleDbCommand command = new OleDbCommand(sql, connection))
                    {
                        command.Parameters.Add("@Code", OleDbType.VarChar, 50).Value = ticketCode;
                        command.Parameters.Add("@BusName", OleDbType.VarChar, 100).Value = busName;
                        command.Parameters.Add("@Route", OleDbType.VarChar, 100).Value = route;
                        command.Parameters.Add("@seatNumber", OleDbType.VarChar, 50).Value = seatNumbers;
                        command.Parameters.Add("@Fare", OleDbType.Currency).Value = fare;
                        command.Parameters.Add("@Status", OleDbType.VarChar, 20).Value = "Pending";
                        command.Parameters.Add("@TicketDate", OleDbType.Date).Value = DateTime.Now;

                        command.ExecuteNonQuery();
                    }
                }

                System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
                timer.Interval = 600000; // 10 minutes in milliseconds
                timer.Tick += (s, ev) =>
                {
                    Debug.WriteLine($"Timer fired at {DateTime.Now}");
                    CheckAndReleaseSeat(busID, ticketCode, seatNumbers);
                    timer.Stop();
                };
                timer.Start();

                MessageBox.Show("Your seat has been reserved for 10 minutes. Please complete the payment at the counter.",
                                "Reservation Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // If ticket creation fails, release the seat
                UpdateSeatStatus(busID, seatNumbers, "Available");

                MessageBox.Show($"Error processing counter payment: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateQRContent(int busId, string seatNumbers, string busName, string route, decimal fare)
        {
            string ticketId = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            return $"BUS TICKET\nID: {ticketId}\nBus: {busName}\nRoute: {route}\nSeats: {seatNumbers}\nFare: ₱{fare}\nDate: {DateTime.Now:yyyy-MM-dd HH:mm}";
        }
        private void SaveCompactTicket(int busId, string seatNumbers, string busName, string route, decimal fare, Image qrCodeImage)
        {
            try
            {
                string qrContent = GenerateQRContent(busId, seatNumbers, busName, route, fare);
                string ticketId = qrContent.Split('\n')[1].Replace("ID: ", "").Trim();

                // Create a bitmap with the specified dimensions
                int width = 600;
                int height = 200;
                Bitmap ticketImage = new Bitmap(width, height);

                using (Graphics g = Graphics.FromImage(ticketImage))
                {
                    g.Clear(Color.White);

                    // Set up fonts
                    Font headerFont = new Font("Arial", 12, FontStyle.Bold);
                    Font infoFont = new Font("Arial", 9);
                    Font smallFont = new Font("Arial", 8);
                    Font idFont = new Font("Arial", 10, FontStyle.Bold);

                    // Draw border
                    g.DrawRectangle(Pens.Black, 0, 0, width - 1, height - 1);

                    // Draw header (centered)
                    g.DrawString("BUS TICKET", headerFont, Brushes.Black,
                                new PointF((width - g.MeasureString("BUS TICKET", headerFont).Width) / 2, 10));

                    // Draw ticket information in left column
                    float leftCol = 20;
                    float yPos = 40;

                    g.DrawString($"Bus: {busName}", infoFont, Brushes.Black, new PointF(leftCol, yPos));
                    yPos += 20;
                    g.DrawString($"Route: {route}", infoFont, Brushes.Black, new PointF(leftCol, yPos));
                    yPos += 20;
                    g.DrawString($"Seat: {seatNumbers}", infoFont, Brushes.Black, new PointF(leftCol, yPos));
                    yPos += 20;
                    g.DrawString($"Fare: ₱{fare}", infoFont, Brushes.Black, new PointF(leftCol, yPos));
                    yPos += 20;
                    g.DrawString($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}", infoFont, Brushes.Black, new PointF(leftCol, yPos));

                    // Right column - QR code
                    int qrSize = 120;
                    int qrX = width - qrSize - 30;
                    g.DrawImage(qrCodeImage, qrX, (height - qrSize) / 2, qrSize, qrSize);

                    // Add only the ID below QR code (centered)
                    float idX = qrX + (qrSize - g.MeasureString(ticketId, idFont).Width) / 2;
                    g.DrawString(ticketId, idFont, Brushes.Black, idX, (height - qrSize) / 2 + qrSize + 10);

                    // Footer text
                    g.DrawString("Present this ticket to board the bus", smallFont, Brushes.Black,
                                new PointF((width - g.MeasureString("Present this ticket to board the bus", smallFont).Width) / 2,
                                height - 25));
                }

                // Save to downloads folder
                string downloadsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Downloads");
                string fileName = $"Ticket_{busId}_{DateTime.Now:yyyyMMddHHmmss}.png";
                string fullPath = Path.Combine(downloadsPath, fileName);

                ticketImage.Save(fullPath, System.Drawing.Imaging.ImageFormat.Png);

                // Open the image
                try
                {
                    Process.Start(fullPath);
                }
                catch { /* Ignore if opening fails */ }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating ticket: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void SearchBuses(string searchText, FlowLayoutPanel dashboardFlp,
                          Action<int, string, string, string, decimal, Image, string, string> addPanelCallback)
        {
            try
            {
                dashboardFlp.Controls.Clear();

                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT BusTable.BusID, BusTable.BusName, BusTable.Schedule, BusTable.Route, 
                              BusTable.Fare, Employees.Driver, Employees.Conductor, BusTable.ImagePath 
                              FROM BusTable 
                              LEFT JOIN Employees ON BusTable.BusID = Employees.BusID
                              WHERE BusTable.BusName LIKE @searchText OR BusTable.Route LIKE @searchText";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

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
                                string imagePath = reader.IsDBNull(7) ? "" : reader.GetString(7);

                                Image busImage = LoadImageSafely(!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath)
                                    ? imagePath
                                    : "bus.png");

                                addPanelCallback(busId, route, busName, schedule, fare, busImage, driver, conductor);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching buses: {ex.Message}", "Search Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

