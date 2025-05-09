using System;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace BusTicketingSYSTEM
{
    public partial class DashboardUControl : UserControl
    {
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketingSYSTEM.accdb;Mode=Share Deny None;";
        public DashboardUControl()
        {
            InitializeComponent();
            LoadTodaysSalesData();
            UpdateTotalTicketsSold();
            UpdateTicketSalesChart();
            // Initialize dropdown
            dropdown.Items.AddRange(new string[] { "Daily", "Weekly", "Monthly" });
            dropdown.SelectedIndex = 0; // default to Daily
            dropdown.SelectedIndexChanged += dropdown_SelectedIndexChanged;

            // Load initial bar chart data
            UpdateBusRevenueBarChart("Daily", barChart);
            UpdateTopRoutesToday();
        }

        private void SalechartPnl_Paint(object sender, PaintEventArgs e)
        {
        }

        private void PiechartPnl_Paint(object sender, PaintEventArgs e)
        {
        }

        private void DrawTrendLineChart(Graphics g, Panel panel, string title, int[] values)
        {

        }

        private void DrawPieChart(Graphics g, Panel panel, string title, int[] values)
        {
        }
        private void LoadTodaysSalesData()
        {
            decimal todayTotal = 0;
            decimal yesterdayTotal = 0;

            DateTime today = DateTime.Today;
            DateTime yesterday = today.AddDays(-1);

            string formattedToday = $"#{today:MM/dd/yyyy}#";
            string formattedYesterday = $"#{yesterday:MM/dd/yyyy}#";

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                // Today's Total
                string todayQuery = $"SELECT SUM(Fare) FROM TicketTable WHERE Status = 'Paid' AND TicketDate = {formattedToday}";
                using (OleDbCommand cmd = new OleDbCommand(todayQuery, conn))
                {
                    var result = cmd.ExecuteScalar();
                    todayTotal = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }

                // Yesterday's Total
                string yesterdayQuery = $"SELECT SUM(Fare) FROM TicketTable WHERE Status = 'Paid' AND TicketDate = {formattedYesterday}";
                using (OleDbCommand cmd = new OleDbCommand(yesterdayQuery, conn))
                {
                    var result = cmd.ExecuteScalar();
                    yesterdayTotal = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }
            }

            // Display revenue
            totalRevLabel.Text = $"${todayTotal:N2}";

            // Show the correct arrow
            arrowUpLabel.Visible = todayTotal > yesterdayTotal;
            arrowDownLabel.Visible = !arrowUpLabel.Visible;
        }
        private void UpdateTotalTicketsSold()
        {
            int todayTotal = 0;
            int yesterdayTotal = 0;

            DateTime today = DateTime.Today;
            DateTime yesterday = today.AddDays(-1);

            string formattedToday = $"#{today:MM/dd/yyyy}#";
            string formattedYesterday = $"#{yesterday:MM/dd/yyyy}#";

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                // Today's total tickets sold
                string todayQuery = $"SELECT COUNT(*) FROM TicketTable WHERE Status = 'Paid' AND TicketDate = {formattedToday}";
                using (OleDbCommand cmd = new OleDbCommand(todayQuery, conn))
                {
                    var result = cmd.ExecuteScalar();
                    todayTotal = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }

                // Yesterday's total tickets sold
                string yesterdayQuery = $"SELECT COUNT(*) FROM TicketTable WHERE Status = 'Paid' AND TicketDate = {formattedYesterday}";
                using (OleDbCommand cmd = new OleDbCommand(yesterdayQuery, conn))
                {
                    var result = cmd.ExecuteScalar();
                    yesterdayTotal = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }

            // Show total tickets sold today
            totalTicketLabel.Text = $"Ticket Sales: {todayTotal}";

            // Compare and show appropriate arrow
            arrUp.Visible = todayTotal > yesterdayTotal;
            arrDown.Visible = todayTotal < yesterdayTotal;
        }
        public void UpdateTicketSalesChart()
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT TicketDate, COUNT(*) AS TotalCount FROM TicketTable WHERE Status = 'Paid' GROUP BY TicketDate ORDER BY TicketDate ASC";

                using (OleDbDataAdapter da = new OleDbDataAdapter(query, conn))
                {
                    DataTable dataTable = new DataTable();
                    da.Fill(dataTable);

                    lineChart.Series.Clear();
                    lineChart.Legends.Clear();
                    lineChart.Titles.Clear();
                    lineChart.Titles.Add("Ticket Sales Over Time");

                    Series series = new Series
                    {
                        ChartType = SeriesChartType.Spline,  // Changed from Line to Spline
                        BorderWidth = 1,
                        Color = System.Drawing.Color.Blue
                    };

                    DateTime? firstDate = null;
                    DateTime? lastDate = null;

                    foreach (DataRow row in dataTable.Rows)
                    {
                        if (row["TicketDate"] != DBNull.Value)
                        {
                            DateTime ticketDate = Convert.ToDateTime(row["TicketDate"]);
                            int ticketCount = row["TotalCount"] != DBNull.Value ? Convert.ToInt32(row["TotalCount"]) : 0;

                            series.Points.AddXY(ticketDate, ticketCount);

                            if (firstDate == null) firstDate = ticketDate;
                            lastDate = ticketDate; // lastDate will end up being the last one in the loop
                        }
                    }

                    lineChart.Series.Add(series);

                    // Fix the X axis range to remove unnecessary extra space
                    if (firstDate.HasValue && lastDate.HasValue)
                    {
                        var xAxis = lineChart.ChartAreas[0].AxisX;
                        xAxis.Minimum = firstDate.Value.ToOADate();
                        xAxis.Maximum = lastDate.Value.ToOADate();
                    }
                }
            }

            var area = lineChart.ChartAreas[0];
            area.AxisX.Title = "Date";
            area.AxisY.Title = "Number of Tickets Sold";
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Format = "MM/dd/yyyy";

            Color gridColor = Color.FromArgb(119, 138, 213);

            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = true;
            area.AxisY.MajorGrid.LineColor = gridColor;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Solid;
        }


        private void LoadRevenueChart(string mode)
        {
            UpdateBusRevenueBarChart(mode, barChart);
        }
        private void dropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedMode = dropdown.SelectedItem.ToString(); // Daily, Weekly, Monthly
            LoadRevenueChart(selectedMode);
        }
        private void barChart_Click(object sender, EventArgs e)
        {

        }
        private void UpdateBusRevenueBarChart(string mode, Chart chart)
        {
            chart.Series.Clear();
            chart.Titles.Clear();
            chart.Legends.Clear();
            chart.Titles.Add($"{mode} Revenue per Bus");

            Series series = new Series("Revenue")
            {
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = true,
                ["PointWidth"] = "0.6", // Shrinks the bar width for spacing
                IsXValueIndexed = true,
                Color = Color.FromArgb(119, 138, 213)
            };

            DateTime today = DateTime.Today;
            DateTime startDate = today;

            switch (mode)
            {
                case "Daily":
                    startDate = today;
                    break;
                case "Weekly":
                    int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                    startDate = today.AddDays(-diff);
                    break;
                case "Monthly":
                    startDate = new DateTime(today.Year, today.Month, 1);
                    break;
            }

            string formattedStartDate = $"#{startDate:MM/dd/yyyy}#";

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT BusName, SUM(Fare) AS TotalFare
                         FROM TicketTable
                         WHERE Status = 'Paid' AND TicketDate >= " + formattedStartDate + @"
                         GROUP BY BusName";

                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string busName = reader["BusName"].ToString();
                        double totalFare = Convert.ToDouble(reader["TotalFare"]);
                        series.Points.AddXY(busName, totalFare);
                    }
                }
            }

            chart.Series.Add(series);

            var area = chart.ChartAreas[0];
            area.AxisY.Title = "Total Revenue ($)";
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45; // Optional: tilt labels if names are long

            // Set gridline color
            Color gridColor = Color.FromArgb(119, 138, 213);

            // Enable and style gridlines
            area.AxisX.MajorGrid.Enabled = true;
            area.AxisX.MajorGrid.LineColor = gridColor;
            area.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Solid;

        }
        private void UpdateTopRoutesToday()
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                // Simple query to get top 3 routes
                string query = @"
            SELECT TOP 3 Route 
            FROM TicketTable 
            WHERE Status = 'Paid' 
            GROUP BY Route 
            ORDER BY COUNT(*) DESC";

                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) pop1lbl.Text = reader["Route"].ToString();
                    if (reader.Read()) pop2lbl.Text = reader["Route"].ToString();
                    if (reader.Read()) pop3lbl.Text = reader["Route"].ToString();
                }
            }
        }
    }
}
