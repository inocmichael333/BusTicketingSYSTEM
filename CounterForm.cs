using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusTicketingSYSTEM
{
    public partial class CounterForm : Form
    {
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketingSYSTEM.accdb;";
        OleDbConnection? myConn;
        OleDbDataAdapter? da;
        OleDbCommand? cmd;
        DataSet? ds;
        int indexRow;

        public CounterForm()
        {
            InitializeComponent();
            myConn = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketingSYSTEM.accdb");

            da = new OleDbDataAdapter("SELECT * FROM TicketTable", myConn);



            ds = new DataSet();
            myConn.Open();
            da.Fill(ds, "TicketTable");
            dgvTickets.DataSource = ds.Tables["TicketTable"];
            myConn.Close();

            searchTxtBox.TextChanged += searchTxtBox_TextChanged;
        }
        private void confirmPayment_Click(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (dgvTickets.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dgvTickets.SelectedRows[0];

                // Use the CounterClass to confirm payment
                CounterClass counter = new CounterClass();
                bool success = counter.ConfirmPayment(selectedRow);

                if (success)
                {
                    // Update the DataGridView
                    selectedRow.Cells["Status"].Value = "Paid";
                    dgvTickets.Refresh();

                    MessageBox.Show("Payment confirmed and seat status updated successfully!",
                                   "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a ticket to confirm payment.",
                               "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void searchTxtBox_Click(object sender, EventArgs e)
        {

        }

        private void searchTxtBox_TextChanged(object sender, EventArgs e)
        {
            // Get the search text
            string searchText = searchTxtBox.Text.Trim();

            // Return if the DataSource is not set
            if (dgvTickets.DataSource == null) return;

            // Get the DataTable from the DataSet
            DataTable dt = ds.Tables["TicketTable"];

            // Create a filtered view
            DataView dv = dt.DefaultView;

            if (string.IsNullOrEmpty(searchText))
            {
                // If search box is empty, show all records
                dv.RowFilter = "";
            }
            else
            {
                // Search in both Code and TicketID columns (adjust column names as needed)
                // Using ToUpper() for case-insensitive search
                dv.RowFilter = $"Convert([Code], 'System.String') LIKE '%{searchText}%' OR " +
                               $"Convert([TicketID], 'System.String') LIKE '%{searchText}%'";
            }

            // Refresh the DataGridView
            dgvTickets.DataSource = dv.ToTable();
        }
    }
}
