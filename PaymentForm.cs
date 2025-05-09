using System;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QRCoder;
using System.Diagnostics;

namespace BusTicketingSYSTEM
{
    public partial class PaymentForm : Form
    {
        private int busID;

        public PaymentForm(int busID, string seatNumbers, string busName, string route, decimal fare)
        {
            InitializeComponent();
            this.busID = busID;

            // Set values directly
            lblBusName.Text = $"Bus Name: {busName}";
            lblRoute.Text = $"Route: {route}";
            lblFare.Text = $"Fare: ₱{fare}";
            lblSeatNumber.Text = $"Seat No. {seatNumbers}";

            // Generate and display QR code
            GenerateAndDisplayQRCode(GenerateQRContent(busID, seatNumbers, busName, route, fare));
            paymentOptionPnl.Hide();
            qrCodePnl.Hide();
        }

        private string GenerateQRContent(int busId, string seatNumbers, string busName, string route, decimal fare)
        {
            string ticketId = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            return $"BUS TICKET\nID: {ticketId}\nBus: {busName}\nRoute: {route}\nSeats: {seatNumbers}\nFare: ₱{fare}\nDate: {DateTime.Now:yyyy-MM-dd HH:mm}";
        }

        private void GenerateAndDisplayQRCode(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Error generating QR code: No content provided",
                              "QR Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
                    using (QRCode qrCode = new QRCode(qrCodeData))
                    {
                        // Generate QR code with appropriate size
                        int qrSize = Math.Min(qrCodePictureBox.Width, qrCodePictureBox.Height) - 20; // 10px padding on each side
                        Bitmap qrBitmap = qrCode.GetGraphic(
                            pixelsPerModule: 5, // Reduced from 10 to make QR code smaller
                            darkColor: Color.Black,
                            lightColor: Color.White,
                            drawQuietZones: true);

                        // Set the image and display properties
                        qrCodePictureBox.Image = qrBitmap;
                        qrCodePictureBox.SizeMode = PictureBoxSizeMode.Zoom; // Changed from CenterImage to Zoom
                        qrCodePictureBox.BorderStyle = BorderStyle.FixedSingle;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating QR code: {ex.Message}",
                              "QR Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveQR_Click(object sender, EventArgs e)
        {
            if (qrCodePictureBox.Image != null)
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "PNG Image|*.png",
                    Title = "Save QR Code",
                    FileName = $"BusTicket_{DateTime.Now:yyyyMMddHHmmss}.png"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        qrCodePictureBox.Image.Save(saveDialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
                        MessageBox.Show("QR code saved successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving QR code: {ex.Message}",
                                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void payOnlineBtn_Click(object sender, EventArgs e)
        {
            // Get the fare amount from the label
            decimal fareAmount = decimal.Parse(lblFare.Text.Replace("Fare: ₱", ""));

            // Generate QR code content with payment information
            string qrContent = $"BUS PAYMENT\nAmount: ₱{fareAmount}\nBus: {lblBusName.Text.Replace("Bus Name: ", "")}\n" +
                              $"Route: {lblRoute.Text.Replace("Route: ", "")}\nSeat: {lblSeatNumber.Text.Replace("Seat No. ", "")}\n" +
                              $"Date: {DateTime.Now:yyyy-MM-dd HH:mm}";

            // Generate and display the QR code
            GeneratePaymentQRCode(qrContent);

            // Show the done button
            doneBtn.Visible = true;
            doneBtn.Enabled = true;

            // Show the QR code panel
            qrCodePnl.Show();
            qrCodePnl.BringToFront();
            PaymentMethodForm paymentMethodForm = new PaymentMethodForm();
            paymentMethodForm.ShowDialog();
            qrCodePnl.Show();
            qrCodePnl.BringToFront();
        }

        private void payCounterBtn_Click(object sender, EventArgs e)
        {
            // Generate a ticket code (similar to the QR code ID)
            string ticketCode = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            decimal fareAmount = decimal.Parse(lblFare.Text.Replace("Fare: ₱", ""));

            // Create and show the counter ticket form
            using (Form counterTicketForm = new Form())
            {
                counterTicketForm.Text = "Counter Payment Ticket";
                counterTicketForm.StartPosition = FormStartPosition.CenterScreen;
                counterTicketForm.Size = new Size(600, 350); // Increased height to fit all text
                counterTicketForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                counterTicketForm.MaximizeBox = false;
                counterTicketForm.MinimizeBox = false;

                // Create panel to hold everything
                Panel mainPanel = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    AutoScroll = true // Add scrolling if content is too long
                };

                // Create label for ticket header
                Label lblHeader = new Label
                {
                    Text = "PAY AT COUNTER TICKET",
                    Font = new Font("Century Gothic", 14, FontStyle.Bold),
                    AutoSize = true,
                    Top = 20,
                    Left = 20
                };

                // Create label for ticket code
                Label lblCode = new Label
                {
                    Text = $"Ticket Code: {ticketCode}",
                    Font = new Font("Century Gothic", 12, FontStyle.Bold),
                    AutoSize = true,
                    Top = 60,
                    Left = 20 // Center the code
                };

                // Create label for amount
                Label lblAmount = new Label
                {
                    Text = $"Amount to Pay: ₱{fareAmount}",
                    Font = new Font("Century Gothic", 12, FontStyle.Bold),
                    AutoSize = true,
                    Top = 90,
                    Left = 20 // Center the amount
                };

                // Create label for bus info
                Label lblBusInfo = new Label
                {
                    Text = $"Bus: {lblBusName.Text.Replace("Bus Name: ", "")}",
                    Font = new Font("Century Gothic", 10),
                    AutoSize = true,
                    Top = 130,
                    Left = 20
                };

                // Create label for route info
                Label lblRouteInfo = new Label
                {
                    Text = $"Route: {lblRoute.Text.Replace("Route: ", "")}",
                    Font = new Font("Century Gothic", 10),
                    AutoSize = true,
                    Top = 150,
                    Left = 20
                };

                // Create label for seat info
                Label lblSeatInfo = new Label
                {
                    Text = lblSeatNumber.Text,
                    Font = new Font("Century Gothic", 10),
                    AutoSize = true,
                    Top = 170,
                    Left = 20
                };

                // Create label for instructions - now properly sized
                Label lblInstructions = new Label
                {
                    Text = "Present this ticket code at the counter to complete your payment.",
                    Font = new Font("Century Gothic", 10, FontStyle.Regular),
                    AutoSize = false,
                    Width = 400, // Wider to fit the text
                    Height = 40, // Enough height for two lines
                    Top = 200,
                    Left = 20
                };

                // Add controls to panel
                mainPanel.Controls.Add(lblHeader);
                mainPanel.Controls.Add(lblCode);
                mainPanel.Controls.Add(lblAmount);
                mainPanel.Controls.Add(lblBusInfo);
                mainPanel.Controls.Add(lblRouteInfo);
                mainPanel.Controls.Add(lblSeatInfo);
                mainPanel.Controls.Add(lblInstructions);

                // Add panel to form
                counterTicketForm.Controls.Add(mainPanel);

                // Show the form as a dialog
                counterTicketForm.ShowDialog();
            }
            var customer = new CustomerClass(busID);
            customer.PayCounter(
                lblSeatNumber.Text.Replace("Seat No. ", "").Trim(),
                lblBusName.Text.Replace("Bus Name: ", "").Trim(),
                lblRoute.Text.Replace("Route: ", "").Trim(),
                decimal.Parse(lblFare.Text.Replace("Fare: ₱", ""))
            );
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void proceedToPaybtn_Click(object sender, EventArgs e)
        {
            paymentOptionPnl.Show();
            paymentOptionPnl.BringToFront();
        }

        private void doneBtn_Click(object sender, EventArgs e)
        {
            var customer = new CustomerClass(busID, qrCodePictureBox);
            customer.PayOnline(
                lblSeatNumber.Text.Replace("Seat No. ", "").Trim(),
                lblBusName.Text.Replace("Bus Name: ", "").Trim(),
                lblRoute.Text.Replace("Route: ", "").Trim(),
                decimal.Parse(lblFare.Text.Replace("Fare: ₱", ""))
            );
            this.DialogResult = DialogResult.OK;
            // Generate receipt
            GenerateReceipt();
        }

        private void qrCodePicBox_Click(object sender, EventArgs e)
        {
        }
        private void GeneratePaymentQRCode(string text)
        {
            try
            {
                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
                    using (QRCode qrCode = new QRCode(qrCodeData))
                    {
                        Bitmap qrBitmap = qrCode.GetGraphic(
                            pixelsPerModule: 5,
                            darkColor: Color.Black,
                            lightColor: Color.White,
                            drawQuietZones: true);

                        qrCodePicBox.Image = qrBitmap;
                        qrCodePicBox.SizeMode = PictureBoxSizeMode.Zoom;
                        qrCodePicBox.BorderStyle = BorderStyle.FixedSingle;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating payment QR code: {ex.Message}",
                              "QR Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void GenerateReceipt()
        {
            try
            {
                Bitmap receiptImage = GenerateReceiptImage();

                // Create a form to display the receipt with download button
                using (Form receiptForm = new Form())
                {
                    receiptForm.Text = "Payment Receipt";
                    receiptForm.StartPosition = FormStartPosition.CenterScreen;
                    receiptForm.Size = new Size(700, 410); // Increased height for button

                    // Create panel to hold everything
                    Panel mainPanel = new Panel
                    {
                        Dock = DockStyle.Fill,
                        AutoScroll = true
                    };

                    // PictureBox for receipt image
                    PictureBox pb = new PictureBox
                    {
                        Image = receiptImage,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Width = 600,
                        Height = 260,
                        Top = 20,
                        Left = (receiptForm.ClientSize.Width - 600) / 2
                    };

                    // Download button
                    Button downloadBtn = new Button
                    {
                        Text = "Download",
                        Width = 160,
                        Height = 45,
                        Top = pb.Bottom + 20,
                        Left = (receiptForm.ClientSize.Width - 150) / 2,
                        Font = new Font("Arial", 10, FontStyle.Regular),
                        BackColor = Color.LightBlue
                    };

                    downloadBtn.Click += (sender, e) =>
                    {
                        SaveFileDialog saveDialog = new SaveFileDialog
                        {
                            Filter = "PNG Image|*.png",
                            Title = "Save Receipt",
                            FileName = $"BusReceipt_{DateTime.Now:yyyyMMddHHmmss}.png"
                        };

                        if (saveDialog.ShowDialog() == DialogResult.OK)
                        {
                            try
                            {
                                receiptImage.Save(saveDialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
                                MessageBox.Show("Receipt saved successfully!", "Success",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error saving receipt: {ex.Message}",
                                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    };

                    // Add controls to form
                    mainPanel.Controls.Add(pb);
                    mainPanel.Controls.Add(downloadBtn);
                    receiptForm.Controls.Add(mainPanel);

                    receiptForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating receipt: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Bitmap GenerateReceiptImage()
        {
            decimal fareAmount = decimal.Parse(lblFare.Text.Replace("Fare: ₱", ""));

            // Create a bitmap with the specified dimensions
            int width = 600;
            int height = 270; // Slightly taller for receipt
            Bitmap receiptImage = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(receiptImage))
            {
                g.Clear(Color.White);

                // Set up fonts
                Font headerFont = new Font("Arial", 14, FontStyle.Bold);
                Font titleFont = new Font("Arial", 12, FontStyle.Bold);
                Font infoFont = new Font("Arial", 10);
                Font amountFont = new Font("Arial", 16, FontStyle.Bold);
                Font footerFont = new Font("Arial", 9);

                // Draw border
                g.DrawRectangle(Pens.Black, 0, 0, width - 1, height - 1);

                // Draw header (centered)
                g.DrawString("PAYMENT RECEIPT", headerFont, Brushes.Black,
                            new PointF((width - g.MeasureString("PAYMENT RECEIPT", headerFont).Width) / 2, 15));

                // Draw receipt details
                float leftCol = 30;
                float yPos = 50;

                // Transaction info
                g.DrawString($"Transaction ID: {Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}", infoFont, Brushes.Black, new PointF(leftCol, yPos));
                yPos += 20;
                g.DrawString($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}", infoFont, Brushes.Black, new PointF(leftCol, yPos));
                yPos += 30;

                // Payment details
                g.DrawString("Payment Details:", titleFont, Brushes.Black, new PointF(leftCol, yPos));
                yPos += 25;
                g.DrawString($"Bus: {lblBusName.Text.Replace("Bus Name: ", "")}", infoFont, Brushes.Black, new PointF(leftCol, yPos));
                yPos += 20;
                g.DrawString($"Route: {lblRoute.Text.Replace("Route: ", "")}", infoFont, Brushes.Black, new PointF(leftCol, yPos));
                yPos += 20;
                g.DrawString($"Seat: {lblSeatNumber.Text.Replace("Seat No. ", "")}", infoFont, Brushes.Black, new PointF(leftCol, yPos));
                yPos += 30;

                // Amount paid
                string amountText = $"Amount Paid: ₱{fareAmount}";
                g.DrawString(amountText, amountFont, Brushes.Black,
                            new PointF((width - g.MeasureString(amountText, amountFont).Width) / 2, yPos));
                yPos += 40;

                // Footer text
                g.DrawString("Thank you for your payment!", footerFont, Brushes.Black,
                            new PointF((width - g.MeasureString("Thank you for your payment!", footerFont).Width) / 2, yPos));
                yPos += 20;
            }

            return receiptImage;
        }
    }
}