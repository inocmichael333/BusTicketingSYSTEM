namespace BusTicketingSYSTEM
{
    partial class CounterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CounterForm));
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            dgvTickets = new DataGridView();
            confirmPayment = new SiticoneNetCoreUI.SiticoneButton();
            panel1 = new Panel();
            exitBtn = new SiticoneNetCoreUI.SiticoneButton();
            searchTxtBox = new SiticoneNetCoreUI.SiticoneTextBox();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTickets
            // 
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(119, 138, 213);
            dgvTickets.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTickets.BackgroundColor = Color.White;
            dgvTickets.BorderStyle = BorderStyle.None;
            dgvTickets.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvTickets.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(119, 138, 213);
            dataGridViewCellStyle7.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle7.Padding = new Padding(20, 0, 0, 0);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(119, 138, 213);
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvTickets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            resources.ApplyResources(dgvTickets, "dgvTickets");
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dgvTickets.DefaultCellStyle = dataGridViewCellStyle8;
            dgvTickets.GridColor = Color.White;
            dgvTickets.Name = "dgvTickets";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(119, 138, 213);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvTickets.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvTickets.RowHeadersVisible = false;
            dataGridViewCellStyle10.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(119, 138, 213);
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            dgvTickets.RowsDefaultCellStyle = dataGridViewCellStyle10;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // confirmPayment
            // 
            resources.ApplyResources(confirmPayment, "confirmPayment");
            confirmPayment.AutoSizeBasedOnText = false;
            confirmPayment.BackColor = Color.Transparent;
            confirmPayment.BadgeBackColor = Color.Red;
            confirmPayment.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            confirmPayment.BadgeValue = 0;
            confirmPayment.BadgeValueForeColor = Color.White;
            confirmPayment.BorderColor = Color.FromArgb(119, 138, 213);
            confirmPayment.BorderWidth = 2;
            confirmPayment.ButtonBackColor = Color.FromArgb(119, 138, 213);
            confirmPayment.ButtonImage = null;
            confirmPayment.CanBeep = true;
            confirmPayment.CanGlow = false;
            confirmPayment.CanShake = true;
            confirmPayment.ContextMenuStripEx = null;
            confirmPayment.CornerRadiusBottomLeft = 5;
            confirmPayment.CornerRadiusBottomRight = 5;
            confirmPayment.CornerRadiusTopLeft = 5;
            confirmPayment.CornerRadiusTopRight = 5;
            confirmPayment.CustomCursor = Cursors.Default;
            confirmPayment.DisabledTextColor = Color.FromArgb(150, 150, 150);
            confirmPayment.EnableLongPress = false;
            confirmPayment.EnablePressAnimation = true;
            confirmPayment.EnableRippleEffect = true;
            confirmPayment.EnableShadow = false;
            confirmPayment.EnableTextWrapping = false;
            confirmPayment.GlowColor = Color.FromArgb(100, 255, 255, 255);
            confirmPayment.GlowIntensity = 100;
            confirmPayment.GlowRadius = 20F;
            confirmPayment.GradientBackground = false;
            confirmPayment.GradientColor = Color.FromArgb(114, 168, 255);
            confirmPayment.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            confirmPayment.HintText = null;
            confirmPayment.HoverBackColor = Color.FromArgb(114, 168, 255);
            confirmPayment.HoverFontStyle = FontStyle.Regular;
            confirmPayment.HoverTextColor = Color.White;
            confirmPayment.HoverTransitionDuration = 250;
            confirmPayment.ImageAlign = ContentAlignment.MiddleLeft;
            confirmPayment.ImagePadding = 5;
            confirmPayment.ImageSize = new Size(16, 16);
            confirmPayment.IsRadial = false;
            confirmPayment.IsReadOnly = false;
            confirmPayment.IsToggleButton = false;
            confirmPayment.IsToggled = false;
            confirmPayment.LongPressDurationMS = 1000;
            confirmPayment.Name = "confirmPayment";
            confirmPayment.NormalFontStyle = FontStyle.Regular;
            confirmPayment.ParticleColor = Color.FromArgb(200, 200, 200);
            confirmPayment.ParticleCount = 15;
            confirmPayment.PressAnimationScale = 0.97F;
            confirmPayment.PressedBackColor = Color.FromArgb(74, 128, 235);
            confirmPayment.PressedFontStyle = FontStyle.Regular;
            confirmPayment.PressTransitionDuration = 150;
            confirmPayment.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            confirmPayment.RippleColor = Color.FromArgb(255, 255, 255);
            confirmPayment.RippleOpacity = 0.3F;
            confirmPayment.RippleRadiusMultiplier = 0.6F;
            confirmPayment.ShadowBlur = 5;
            confirmPayment.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            confirmPayment.ShadowOffset = new Point(2, 2);
            confirmPayment.ShakeDuration = 500;
            confirmPayment.ShakeIntensity = 5;
            confirmPayment.TextAlign = ContentAlignment.MiddleCenter;
            confirmPayment.TextColor = Color.Black;
            confirmPayment.TooltipText = null;
            confirmPayment.UseAdvancedRendering = true;
            confirmPayment.UseParticles = false;
            confirmPayment.Click += confirmPayment_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(119, 138, 213);
            panel1.Controls.Add(searchTxtBox);
            panel1.Controls.Add(exitBtn);
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            // 
            // exitBtn
            // 
            resources.ApplyResources(exitBtn, "exitBtn");
            exitBtn.AutoSizeBasedOnText = false;
            exitBtn.BackColor = Color.Transparent;
            exitBtn.BadgeBackColor = Color.Red;
            exitBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            exitBtn.BadgeValue = 0;
            exitBtn.BadgeValueForeColor = Color.White;
            exitBtn.BorderColor = Color.Transparent;
            exitBtn.BorderWidth = 2;
            exitBtn.ButtonBackColor = Color.Transparent;
            exitBtn.ButtonImage = (Image)resources.GetObject("exitBtn.ButtonImage");
            exitBtn.CanBeep = true;
            exitBtn.CanGlow = false;
            exitBtn.CanShake = true;
            exitBtn.ContextMenuStripEx = null;
            exitBtn.CornerRadiusBottomLeft = 14;
            exitBtn.CornerRadiusBottomRight = 14;
            exitBtn.CornerRadiusTopLeft = 14;
            exitBtn.CornerRadiusTopRight = 14;
            exitBtn.CustomCursor = Cursors.Default;
            exitBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            exitBtn.EnableLongPress = false;
            exitBtn.EnablePressAnimation = true;
            exitBtn.EnableRippleEffect = true;
            exitBtn.EnableShadow = false;
            exitBtn.EnableTextWrapping = false;
            exitBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            exitBtn.GlowIntensity = 100;
            exitBtn.GlowRadius = 20F;
            exitBtn.GradientBackground = false;
            exitBtn.GradientColor = Color.FromArgb(114, 168, 255);
            exitBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            exitBtn.HintText = null;
            exitBtn.HoverBackColor = Color.FromArgb(114, 168, 255);
            exitBtn.HoverFontStyle = FontStyle.Regular;
            exitBtn.HoverTextColor = Color.White;
            exitBtn.HoverTransitionDuration = 250;
            exitBtn.ImageAlign = ContentAlignment.MiddleCenter;
            exitBtn.ImagePadding = 5;
            exitBtn.ImageSize = new Size(25, 25);
            exitBtn.IsRadial = false;
            exitBtn.IsReadOnly = false;
            exitBtn.IsToggleButton = false;
            exitBtn.IsToggled = false;
            exitBtn.LongPressDurationMS = 1000;
            exitBtn.Name = "exitBtn";
            exitBtn.NormalFontStyle = FontStyle.Regular;
            exitBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            exitBtn.ParticleCount = 15;
            exitBtn.PressAnimationScale = 0.97F;
            exitBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            exitBtn.PressedFontStyle = FontStyle.Regular;
            exitBtn.PressTransitionDuration = 150;
            exitBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            exitBtn.RippleColor = Color.FromArgb(255, 255, 255);
            exitBtn.RippleOpacity = 0.3F;
            exitBtn.RippleRadiusMultiplier = 0.6F;
            exitBtn.ShadowBlur = 5;
            exitBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            exitBtn.ShadowOffset = new Point(2, 2);
            exitBtn.ShakeDuration = 500;
            exitBtn.ShakeIntensity = 5;
            exitBtn.TextAlign = ContentAlignment.MiddleLeft;
            exitBtn.TextColor = Color.Black;
            exitBtn.TooltipText = null;
            exitBtn.UseAdvancedRendering = true;
            exitBtn.UseParticles = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // searchTxtBox
            // 
            resources.ApplyResources(searchTxtBox, "searchTxtBox");
            searchTxtBox.AccessibleRole = AccessibleRole.Text;
            searchTxtBox.BackColor = Color.Transparent;
            searchTxtBox.BlinkCount = 3;
            searchTxtBox.BlinkShadow = false;
            searchTxtBox.BorderColor1 = Color.FromArgb(119, 138, 213);
            searchTxtBox.BorderColor2 = Color.FromArgb(119, 138, 213);
            searchTxtBox.BorderFocusColor1 = Color.FromArgb(119, 138, 213);
            searchTxtBox.BorderFocusColor2 = Color.FromArgb(119, 138, 213);
            searchTxtBox.BorderSize = 2;
            searchTxtBox.CanShake = true;
            searchTxtBox.ContinuousBlink = false;
            searchTxtBox.CornerRadiusBottomLeft = 20;
            searchTxtBox.CornerRadiusBottomRight = 20;
            searchTxtBox.CornerRadiusTopLeft = 20;
            searchTxtBox.CornerRadiusTopRight = 20;
            searchTxtBox.CursorBlinkRate = 500;
            searchTxtBox.CursorColor = Color.Black;
            searchTxtBox.CursorHeight = 26;
            searchTxtBox.CursorOffset = 0;
            searchTxtBox.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            searchTxtBox.CursorWidth = 1;
            searchTxtBox.DisabledBackColor = Color.WhiteSmoke;
            searchTxtBox.DisabledBorderColor = Color.LightGray;
            searchTxtBox.DisabledTextColor = Color.Gray;
            searchTxtBox.EnableDropShadow = false;
            searchTxtBox.FillColor1 = Color.FromArgb(239, 231, 250);
            searchTxtBox.FillColor2 = Color.FromArgb(239, 231, 250);
            searchTxtBox.ForeColor = Color.Black;
            searchTxtBox.HoverBorderColor1 = Color.Gray;
            searchTxtBox.HoverBorderColor2 = Color.Gray;
            searchTxtBox.IsEnabled = true;
            searchTxtBox.Name = "searchTxtBox";
            searchTxtBox.PlaceholderColor = Color.Gray;
            searchTxtBox.PlaceholderText = "Search here...";
            searchTxtBox.ReadOnlyBorderColor1 = Color.FromArgb(119, 138, 213);
            searchTxtBox.ReadOnlyBorderColor2 = Color.FromArgb(119, 138, 213);
            searchTxtBox.ReadOnlyFillColor1 = Color.WhiteSmoke;
            searchTxtBox.ReadOnlyFillColor2 = Color.WhiteSmoke;
            searchTxtBox.ReadOnlyPlaceholderColor = Color.DarkGray;
            searchTxtBox.SelectionBackColor = Color.FromArgb(77, 77, 255);
            searchTxtBox.ShadowAnimationDuration = 1;
            searchTxtBox.ShadowBlur = 10;
            searchTxtBox.ShadowColor = Color.FromArgb(15, 0, 0, 0);
            searchTxtBox.SolidBorderColor = Color.FromArgb(119, 138, 213);
            searchTxtBox.SolidBorderFocusColor = Color.FromArgb(77, 77, 255);
            searchTxtBox.SolidBorderHoverColor = Color.Gray;
            searchTxtBox.SolidFillColor = Color.White;
            searchTxtBox.TextPadding = new Padding(11, 2, 11, 2);
            searchTxtBox.ValidationErrorMessage = "Invalid input.";
            searchTxtBox.ValidationFunction = null;
            searchTxtBox.TextChanged += searchTxtBox_TextChanged;
            searchTxtBox.Click += searchTxtBox_Click;
            // 
            // CounterForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(dgvTickets);
            Controls.Add(panel1);
            Controls.Add(confirmPayment);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CounterForm";
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvTickets;
        private SiticoneNetCoreUI.SiticoneButton confirmPayment;
        private Panel panel1;
        private SiticoneNetCoreUI.SiticoneButton exitBtn;
        private SiticoneNetCoreUI.SiticoneTextBox searchTxtBox;
    }
}