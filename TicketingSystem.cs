using System;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using Siticone.Desktop.UI.WinForms;
using System.Diagnostics;

namespace BusTicketingSYSTEM
{
    public class TicketingSystem
    {
        protected readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketingSYSTEM.accdb;";

        public void EditBus(int busId, Action refreshCallback)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT BusTable.Route, BusTable.BusName, BusTable.Schedule, BusTable.Fare, 
                                   Employees.Driver, Employees.Conductor, BusTable.ImagePath 
                            FROM BusTable 
                            LEFT JOIN Employees ON BusTable.BusID = Employees.BusID
                            WHERE BusTable.BusID = @busId";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@busId", busId);
                        using (OleDbDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string route = reader.GetString(0);
                                string busName = reader.GetString(1);
                                string schedule = reader.GetString(2);
                                decimal fare = reader.GetDecimal(3);
                                string busDriver = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                string conductor = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                string imagePath = reader.IsDBNull(6) ? "" : reader.GetString(6);

                                using (EditBusForm editForm = new EditBusForm(busId, route, busName, schedule, fare, busDriver, conductor, imagePath))
                                {
                                    if (editForm.ShowDialog() == DialogResult.OK)
                                    {
                                        UpdateBusInDatabase(
                                            busId,
                                            editForm.Route,
                                            editForm.BusName,
                                            editForm.OperationTimePeriod,
                                            editForm.Fare,
                                            editForm.BusDriver,
                                            editForm.Conductor,
                                            editForm.ImagePath
                                        );

                                        MessageBox.Show("Bus details updated successfully!",
                                            "Success",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);

                                        refreshCallback?.Invoke();
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Bus not found!",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing bus: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public void DeleteBus(int busId, Action refreshCallback)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this bus? This will also delete all associated seats and employee records.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    using (OleDbConnection connection = new OleDbConnection(connectionString))
                    {
                        connection.Open();

                        using (OleDbTransaction transaction = connection.BeginTransaction())
                        {
                            try
                            {
                                // Delete associated seats
                                string deleteSeatsQuery = "DELETE FROM SeatsTable WHERE BusID = @busId";
                                using (OleDbCommand deleteSeatsCmd = new OleDbCommand(deleteSeatsQuery, connection, transaction))
                                {
                                    deleteSeatsCmd.Parameters.AddWithValue("@busId", busId);
                                    deleteSeatsCmd.ExecuteNonQuery();
                                }

                                // Delete associated employees
                                string deleteEmployeesQuery = "DELETE FROM Employees WHERE BusID = @busId";
                                using (OleDbCommand deleteEmployeesCmd = new OleDbCommand(deleteEmployeesQuery, connection, transaction))
                                {
                                    deleteEmployeesCmd.Parameters.AddWithValue("@busId", busId);
                                    deleteEmployeesCmd.ExecuteNonQuery();
                                }

                                // Delete the bus
                                string deleteBusQuery = "DELETE FROM BusTable WHERE BusID = @busId";
                                using (OleDbCommand deleteBusCmd = new OleDbCommand(deleteBusQuery, connection, transaction))
                                {
                                    deleteBusCmd.Parameters.AddWithValue("@busId", busId);
                                    int rowsAffected = deleteBusCmd.ExecuteNonQuery();

                                    if (rowsAffected > 0)
                                    {
                                        transaction.Commit();
                                        MessageBox.Show("Bus and all associated records deleted successfully!",
                                            "Success",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);
                                        refreshCallback?.Invoke();
                                    }
                                    else
                                    {
                                        transaction.Rollback();
                                        MessageBox.Show("Bus ID not found. No records deleted.",
                                            "Error",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                MessageBox.Show($"Error during deletion: {ex.Message}",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting bus: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        protected void UpdateBusInDatabase(int busId, string route, string busName, string schedule,
                                         decimal fare, string busDriver, string conductor, string imagePath)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Update BusTable
                    string updateBusQuery = @"UPDATE BusTable 
                                           SET Route = @route, 
                                               BusName = @busName, 
                                               Schedule = @schedule, 
                                               Fare = @fare, 
                                               ImagePath = @imagePath 
                                           WHERE BusID = @busId";

                    using (OleDbCommand busCommand = new OleDbCommand(updateBusQuery, connection))
                    {
                        busCommand.Parameters.AddWithValue("@route", route);
                        busCommand.Parameters.AddWithValue("@busName", busName);
                        busCommand.Parameters.AddWithValue("@schedule", schedule);
                        busCommand.Parameters.AddWithValue("@fare", fare);
                        busCommand.Parameters.AddWithValue("@imagePath", string.IsNullOrEmpty(imagePath) ? DBNull.Value : (object)imagePath);
                        busCommand.Parameters.AddWithValue("@busId", busId);
                        busCommand.ExecuteNonQuery();
                    }

                    // Update Employees Table
                    string updateEmployeesQuery = @"UPDATE Employees 
                                                 SET Driver = @driver, 
                                                     Conductor = @conductor 
                                                 WHERE BusID = @busId";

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
                MessageBox.Show($"Error updating bus: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }
        protected bool ProcessPayment()
        {
            Thread.Sleep(2000); // Simulate payment processing
            return true; // Always succeeds for testing
        }

        protected bool InsertTicket(string code, string busName, string route, string seatNumbers, decimal fare, string status, DateTime ticketDate)
        {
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
                        command.Parameters.AddWithValue("@Code", code);
                        command.Parameters.AddWithValue("@BusName", busName);
                        command.Parameters.AddWithValue("@Route", route);
                        command.Parameters.AddWithValue("@SeatNumber", seatNumbers);
                        command.Parameters.AddWithValue("@Fare", fare);
                        command.Parameters.AddWithValue("@Status", status);
                        command.Parameters.AddWithValue("@TicketDate", ticketDate);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save ticket: {ex.Message}", "Database Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        protected bool UpdateSeatStatus(int busId, string seatNumbers, string status)
        {
            string[] seats = seatNumbers.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (seats.Length == 0) return false;

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                connection.Open();
                using (OleDbTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (string seat in seats)
                        {
                            string sql = @"UPDATE SeatsTable SET [Status] = ? 
                                           WHERE BusID = ? AND SeatNumber = ?";

                            using (OleDbCommand command = new OleDbCommand(sql, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@Status", status);
                                command.Parameters.AddWithValue("@BusID", busId);
                                command.Parameters.AddWithValue("@SeatNumber", seat.Trim());

                                if (command.ExecuteNonQuery() == 0)
                                {
                                    transaction.Rollback();
                                    return false;
                                }
                            }
                        }
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        protected void CheckAndReleaseSeat(int busId, string ticketCode, string seatNumbers)
        {
            Debug.WriteLine($"Checking seat release for ticket {ticketCode}");

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (OleDbTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Check status
                            string query = "SELECT Status FROM TicketTable WHERE Code = ?";
                            string status = null;

                            using (OleDbCommand command = new OleDbCommand(query, connection, transaction))
                            {
                                command.Parameters.Add("@Code", OleDbType.VarChar, 50).Value = ticketCode;
                                status = command.ExecuteScalar()?.ToString();
                                Debug.WriteLine($"Current status: {status}");
                            }

                            if (status == "Pending")
                            {
                                // 2. Delete ticket
                                string deleteQuery = "DELETE FROM TicketTable WHERE Code = ?";
                                using (OleDbCommand deleteCmd = new OleDbCommand(deleteQuery, connection, transaction))
                                {
                                    deleteCmd.Parameters.Add("@Code", OleDbType.VarChar, 50).Value = ticketCode;
                                    int deleted = deleteCmd.ExecuteNonQuery();
                                    Debug.WriteLine($"Deleted {deleted} ticket records");
                                }

                                // 3. Release seat
                                if (UpdateSeatStatus(busId, seatNumbers, "Available"))
                                {
                                    Debug.WriteLine($"Seat {seatNumbers} released successfully");
                                }
                                else
                                {
                                    Debug.WriteLine("Failed to update seat status");
                                }
                            }
                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            Debug.WriteLine($"Transaction failed: {ex.Message}");
                            throw;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Database error: {ex.Message}");
                }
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
                          FROM BusTable LEFT JOIN Employees ON BusTable.BusID = Employees.BusID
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

        protected Image LoadImageSafely(string imagePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    return Image.FromFile(imagePath);
                }
                return Image.FromFile("bus.png"); // Default image
            }
            catch
            {
                return Image.FromFile("bus.png"); // Fallback to default image
            }
        }
    }
}