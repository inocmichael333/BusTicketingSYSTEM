using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusTicketingSYSTEM
{
    public partial class LoginForm : Form
    {
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketingSYSTEM.accdb;Mode=Share Deny None;";
        private const string AdminUsername = "admin";
        private const string AdminPassword = "admin123";
        private const string CounterUsername = "counter";
        private const string CounterPassword = "counter123";
        public LoginForm()
        {
            InitializeComponent();
            optionsPanel.Hide();
            passwordTxtBox.PasswordChar = '*';
            showPassword.Text = "Show Password";
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string username = usernameTxtBox.Text.Trim();
            string password = passwordTxtBox.Text;

            // Validate empty fields
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check admin credentials
            if (username.Equals(AdminUsername, StringComparison.OrdinalIgnoreCase) &&
                password == AdminPassword)
            {
                AdminForm adminForm = new AdminForm();
                adminForm.Show();
                this.Hide();
                return;
            }
            // Check counter credentials
            else if (username.Equals(CounterUsername, StringComparison.OrdinalIgnoreCase) &&
                     password == CounterPassword)
            {
                CounterForm counterForm = new CounterForm();
                counterForm.Show();
                this.Hide();
                return;
            }
            // Check conductor credentials
            else
            {
                try
                {
                    using (OleDbConnection connection = new OleDbConnection(connectionString))
                    {
                        connection.Open();
                        string query = "SELECT BusID, Conductor FROM Employees WHERE Conductor = @Username";

                        using (OleDbCommand command = new OleDbCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            using (OleDbDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    int busId = reader.GetInt32(0);
                                    string conductorName = reader.GetString(1);
                                    string expectedPassword = $"{busId}asd";

                                    if (password == expectedPassword)
                                    {
                                        // Get the bus name from BusTable
                                        string busName = GetBusName(busId);

                                        // Directly open the conductor form with the correct bus
                                        ConductorForm conductorForm = new ConductorForm(busId, busName);
                                        conductorForm.Show();
                                        this.Hide();
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // If we get here, credentials were invalid
            MessageBox.Show("Invalid username or password", "Login Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            passwordTxtBox.Text = "";
            passwordTxtBox.Focus();
        }

        private string GetBusName(int busId)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT BusName FROM BusTable WHERE BusID = @BusID";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BusID", busId);
                        object result = command.ExecuteScalar();
                        return result?.ToString() ?? "Unknown Bus";
                    }
                }
            }
            catch
            {
                return "Unknown Bus";
            }
        }

        private void signupBtn_Click(object sender, EventArgs e)
        {
            // Clear the fields
            usernameTxtBox.Text = "";
            passwordTxtBox.Text = "";
        }
        private void CreateOptionsPanel()
        {
            Panel optionsPanel = new Panel
            {
                Size = new Size(350, 350),
                Location = new Point(10, 10),
                BackColor = Color.SlateBlue,
                Dock = DockStyle.Fill
            };
            this.Controls.Add(optionsPanel);
            optionsPanel.BringToFront();

            Label selectLabel = new Label
            {
                Text = "Select Options",
                Size = new Size(178, 28),
                Location = new Point(70, 87),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            optionsPanel.Controls.Add(selectLabel);

            List<(string BusName, int BusID)> busOptions = new List<(string, int)>
    {
        ("Gabe", 21),
        ("Metro Link", 22),
        ("Ceres Liner", 23),
        ("Gabe", 25)
    };

            List<RadioButton> radioButtons = new List<RadioButton>();
            int radioStartY = 130;

            for (int i = 0; i < busOptions.Count; i++)
            {
                var (busName, busID) = busOptions[i];

                RadioButton rb = new RadioButton
                {
                    Text = $"{busName} - ({busID})",
                    Location = new Point(90, radioStartY + i * 30),
                    ForeColor = Color.White,
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10),
                    Name = $"radio_{busID}"
                };

                optionsPanel.Controls.Add(rb);
                radioButtons.Add(rb);
            }

            Button selectButton = new Button
            {
                Text = "Select",
                Size = new Size(75, 30),
                Location = new Point(230, 280),
                BackColor = Color.Lavender,
                FlatStyle = FlatStyle.Flat
            };
            optionsPanel.Controls.Add(selectButton);

            selectButton.Click += (sender, e) =>
            {
                var selectedRadio = radioButtons.FirstOrDefault(rb => rb.Checked);
                if (selectedRadio == null)
                {
                    MessageBox.Show("Please select a bus.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string selectedText = selectedRadio.Text;
                int openParen = selectedText.LastIndexOf('(');
                int closeParen = selectedText.LastIndexOf(')');
                string name = selectedText.Substring(0, openParen).Trim();
                string idStr = selectedText.Substring(openParen + 1, closeParen - openParen - 1);
                int busId = int.Parse(idStr);

                ConductorForm conductorForm = new ConductorForm(busId, name);
                conductorForm.Show();
                this.Hide();
            };
        }
        private void showPassword_Click(object sender, EventArgs e)
        {
            // Store current password text
            string currentPassword = passwordTxtBox.Text;

            // Toggle password visibility
            if (passwordTxtBox.UseSystemPasswordChar)
            {
                passwordTxtBox.UseSystemPasswordChar = false; // Show password
                showPassword.Text = "Hide Password";
            }
            else
            {
                passwordTxtBox.UseSystemPasswordChar = true; // Hide password
                showPassword.Text = "Show Password";
            }

            // Restore the password text
            passwordTxtBox.Text = currentPassword;

            // For SiticoneTextBox, focus and cursor position are handled automatically
        }

        private void returnBtn_Click(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm();
            userForm.Show();
            this.Close();
        }
    }
}
