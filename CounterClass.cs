using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Windows.Forms;

namespace BusTicketingSYSTEM
{
    internal class CounterClass : TicketingSystem
    {
        public bool ConfirmPayment(DataGridViewRow selectedRow)
        {
            // Get the ticket details with proper null checks
            string ticketCode = selectedRow.Cells["Code"].Value?.ToString() ?? "";
            string seatNumbers = selectedRow.Cells["SeatNumber"].Value?.ToString() ?? "";
            string currentStatus = selectedRow.Cells["Status"].Value?.ToString() ?? "";
            string busName = selectedRow.Cells["BusName"].Value?.ToString() ?? "";
            int ticketID = Convert.ToInt32(selectedRow.Cells["TicketID"].Value);

            // Validate required fields
            if (string.IsNullOrEmpty(ticketCode) || string.IsNullOrEmpty(seatNumbers) || ticketID == 0)
            {
                MessageBox.Show("Missing required ticket information.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Only process if status is Pending
            if (currentStatus != "Pending")
            {
                MessageBox.Show("Only tickets with 'Pending' status can be confirmed.", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            // Update the database
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                connection.Open();

                // Start a transaction to ensure both updates succeed or fail together
                using (OleDbTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. First get the BusID for this ticket
                        int busID = 0;
                        string getBusSql = "SELECT BusID FROM BusTable WHERE BusName = ?";
                        using (OleDbCommand busCommand = new OleDbCommand(getBusSql, connection, transaction))
                        {
                            busCommand.Parameters.AddWithValue("@BusName", busName);
                            object busResult = busCommand.ExecuteScalar();
                            if (busResult != null)
                            {
                                busID = Convert.ToInt32(busResult);
                            }
                            else
                            {
                                throw new Exception("Could not find BusID for this ticket.");
                            }
                        }

                        // 2. Update ticket status to Paid
                        string updateTicketSql = @"UPDATE TicketTable 
                                     SET Status = 'Paid' 
                                     WHERE TicketID = ?";

                        using (OleDbCommand ticketCommand = new OleDbCommand(updateTicketSql, connection, transaction))
                        {
                            ticketCommand.Parameters.AddWithValue("@TicketID", ticketID);
                            int ticketRowsAffected = ticketCommand.ExecuteNonQuery();

                            if (ticketRowsAffected == 0)
                            {
                                throw new Exception("Ticket update failed - no matching ticket found.");
                            }
                        }

                        // 3. Update seat status to Occupied
                        string[] seats = seatNumbers.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        List<string> failedSeats = new List<string>();

                        foreach (string seat in seats)
                        {
                            string trimmedSeat = seat.Trim();
                            if (string.IsNullOrEmpty(trimmedSeat)) continue;

                            string updateSeatSql = @"UPDATE SeatsTable 
                                       SET Status = 'Occupied' 
                                       WHERE BusID = ? AND SeatNumber = ? AND Status = 'Reserved'";

                            using (OleDbCommand seatCommand = new OleDbCommand(updateSeatSql, connection, transaction))
                            {
                                seatCommand.Parameters.AddWithValue("@BusID", busID);
                                seatCommand.Parameters.AddWithValue("@SeatNumber", trimmedSeat);
                                int seatRowsAffected = seatCommand.ExecuteNonQuery();

                                if (seatRowsAffected == 0)
                                {
                                    // Check why the seat update failed
                                    string checkSql = @"SELECT Status FROM SeatsTable 
                                           WHERE BusID = ? AND SeatNumber = ?";
                                    using (OleDbCommand checkCmd = new OleDbCommand(checkSql, connection, transaction))
                                    {
                                        checkCmd.Parameters.AddWithValue("@BusID", busID);
                                        checkCmd.Parameters.AddWithValue("@SeatNumber", trimmedSeat);
                                        object seatStatus = checkCmd.ExecuteScalar();

                                        if (seatStatus == null)
                                        {
                                            failedSeats.Add($"{trimmedSeat} (seat not found)");
                                        }
                                        else if (seatStatus.ToString() != "Reserved")
                                        {
                                            failedSeats.Add($"{trimmedSeat} (current status: {seatStatus})");
                                        }
                                        else
                                        {
                                            failedSeats.Add($"{trimmedSeat} (unknown error)");
                                        }
                                    }
                                }
                            }
                        }

                        if (failedSeats.Count > 0)
                        {
                            throw new Exception($"Could not update the following seats:\n{string.Join("\n", failedSeats)}");
                        }

                        // Commit transaction if all updates succeeded
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        // Rollback transaction if any error occurs
                        try { transaction.Rollback(); } catch { }
                        MessageBox.Show($"Failed to complete payment confirmation: {ex.Message}",
                                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
        }
    }
}