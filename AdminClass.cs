using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace BusTicketingSYSTEM
{
    public class AdminClass : TicketingSystem
    {
        // Enhanced Edit method with admin-specific validation
        public void AdminEditBus(int busId, Action refreshCallback)
        {
            try
            {
                // Add any admin-specific pre-validation here
                if (!IsAdminOperationAllowed())
                {
                    MessageBox.Show("Admin privileges required for this operation",
                        "Access Denied",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Call base edit functionality
                base.EditBus(busId, refreshCallback);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Admin-level error during edit: {ex.Message}",
                    "Admin Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Enhanced Delete method with admin-specific validation
        public void AdminDeleteBus(int busId, Action refreshCallback)
        {
            try
            {
                // Add any admin-specific pre-validation here
                if (!IsAdminOperationAllowed())
                {
                    MessageBox.Show("Admin privileges required for this operation",
                        "Access Denied",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Additional confirmation for admin
                DialogResult adminConfirm = MessageBox.Show(
                    "WARNING: This is an administrative deletion. Are you absolutely sure?",
                    "Admin Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (adminConfirm == DialogResult.Yes)
                {
                    base.DeleteBus(busId, refreshCallback);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Admin-level error during deletion: {ex.Message}",
                    "Admin Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool IsAdminOperationAllowed()
        {
            // Add your admin validation logic here
            // For example, check current user permissions
            return true; // Placeholder - implement actual validation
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