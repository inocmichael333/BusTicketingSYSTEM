namespace BusTicketingSYSTEM
{
    partial class PaymentForm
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
            payCounterBtn = new SiticoneNetCoreUI.SiticoneButton();
            payOnlineBtn = new SiticoneNetCoreUI.SiticoneButton();
            panel1 = new Panel();
            ticketPanel = new SiticoneNetCoreUI.SiticonePanel();
            label1 = new Label();
            lblSeatNumber = new Label();
            lblFare = new Label();
            lblBusName = new Label();
            lblRoute = new Label();
            qrCodePictureBox = new PictureBox();
            paymentOptionPnl = new SiticoneNetCoreUI.SiticonePanel();
            qrCodePnl = new SiticoneNetCoreUI.SiticonePanel();
            qrCodePicBox = new PictureBox();
            doneBtn = new SiticoneNetCoreUI.SiticoneButton();
            proceedToPaybtn = new SiticoneNetCoreUI.SiticoneButton();
            panel2 = new Panel();
            label2 = new Label();
            ticketPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)qrCodePictureBox).BeginInit();
            paymentOptionPnl.SuspendLayout();
            qrCodePnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)qrCodePicBox).BeginInit();
            SuspendLayout();
            // 
            // payCounterBtn
            // 
            payCounterBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            payCounterBtn.AccessibleName = "Pay in Cash";
            payCounterBtn.AutoSizeBasedOnText = false;
            payCounterBtn.BackColor = Color.Transparent;
            payCounterBtn.BadgeBackColor = Color.Red;
            payCounterBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            payCounterBtn.BadgeValue = 0;
            payCounterBtn.BadgeValueForeColor = Color.White;
            payCounterBtn.BorderColor = Color.FromArgb(119, 138, 213);
            payCounterBtn.BorderWidth = 2;
            payCounterBtn.ButtonBackColor = Color.FromArgb(119, 138, 213);
            payCounterBtn.ButtonImage = null;
            payCounterBtn.CanBeep = true;
            payCounterBtn.CanGlow = false;
            payCounterBtn.CanShake = true;
            payCounterBtn.ContextMenuStripEx = null;
            payCounterBtn.CornerRadiusBottomLeft = 5;
            payCounterBtn.CornerRadiusBottomRight = 5;
            payCounterBtn.CornerRadiusTopLeft = 5;
            payCounterBtn.CornerRadiusTopRight = 5;
            payCounterBtn.CustomCursor = Cursors.Default;
            payCounterBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            payCounterBtn.EnableLongPress = false;
            payCounterBtn.EnablePressAnimation = true;
            payCounterBtn.EnableRippleEffect = true;
            payCounterBtn.EnableShadow = false;
            payCounterBtn.EnableTextWrapping = false;
            payCounterBtn.Font = new Font("Gill Sans Ultra Bold Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            payCounterBtn.ForeColor = Color.White;
            payCounterBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            payCounterBtn.GlowIntensity = 100;
            payCounterBtn.GlowRadius = 20F;
            payCounterBtn.GradientBackground = false;
            payCounterBtn.GradientColor = Color.FromArgb(114, 168, 255);
            payCounterBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            payCounterBtn.HintText = null;
            payCounterBtn.HoverBackColor = Color.FromArgb(114, 168, 255);
            payCounterBtn.HoverFontStyle = FontStyle.Regular;
            payCounterBtn.HoverTextColor = Color.White;
            payCounterBtn.HoverTransitionDuration = 250;
            payCounterBtn.ImageAlign = ContentAlignment.MiddleLeft;
            payCounterBtn.ImagePadding = 5;
            payCounterBtn.ImageSize = new Size(16, 16);
            payCounterBtn.IsRadial = false;
            payCounterBtn.IsReadOnly = false;
            payCounterBtn.IsToggleButton = false;
            payCounterBtn.IsToggled = false;
            payCounterBtn.Location = new Point(161, 219);
            payCounterBtn.LongPressDurationMS = 1000;
            payCounterBtn.Margin = new Padding(4, 5, 4, 5);
            payCounterBtn.Name = "payCounterBtn";
            payCounterBtn.NormalFontStyle = FontStyle.Regular;
            payCounterBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            payCounterBtn.ParticleCount = 15;
            payCounterBtn.PressAnimationScale = 0.97F;
            payCounterBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            payCounterBtn.PressedFontStyle = FontStyle.Regular;
            payCounterBtn.PressTransitionDuration = 150;
            payCounterBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            payCounterBtn.RippleColor = Color.FromArgb(255, 255, 255);
            payCounterBtn.RippleOpacity = 0.3F;
            payCounterBtn.RippleRadiusMultiplier = 0.6F;
            payCounterBtn.ShadowBlur = 5;
            payCounterBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            payCounterBtn.ShadowOffset = new Point(2, 2);
            payCounterBtn.ShakeDuration = 500;
            payCounterBtn.ShakeIntensity = 5;
            payCounterBtn.Size = new Size(240, 191);
            payCounterBtn.TabIndex = 20;
            payCounterBtn.Text = "Pay in Cash";
            payCounterBtn.TextAlign = ContentAlignment.MiddleCenter;
            payCounterBtn.TextColor = Color.White;
            payCounterBtn.TooltipText = null;
            payCounterBtn.UseAdvancedRendering = true;
            payCounterBtn.UseParticles = false;
            payCounterBtn.Click += payCounterBtn_Click;
            // 
            // payOnlineBtn
            // 
            payOnlineBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            payOnlineBtn.AccessibleName = "Pay Cashless";
            payOnlineBtn.AutoSizeBasedOnText = false;
            payOnlineBtn.BackColor = Color.Transparent;
            payOnlineBtn.BadgeBackColor = Color.Red;
            payOnlineBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            payOnlineBtn.BadgeValue = 0;
            payOnlineBtn.BadgeValueForeColor = Color.White;
            payOnlineBtn.BorderColor = Color.FromArgb(119, 138, 213);
            payOnlineBtn.BorderWidth = 2;
            payOnlineBtn.ButtonBackColor = Color.FromArgb(119, 138, 213);
            payOnlineBtn.ButtonImage = null;
            payOnlineBtn.CanBeep = true;
            payOnlineBtn.CanGlow = false;
            payOnlineBtn.CanShake = true;
            payOnlineBtn.ContextMenuStripEx = null;
            payOnlineBtn.CornerRadiusBottomLeft = 5;
            payOnlineBtn.CornerRadiusBottomRight = 5;
            payOnlineBtn.CornerRadiusTopLeft = 5;
            payOnlineBtn.CornerRadiusTopRight = 5;
            payOnlineBtn.CustomCursor = Cursors.Default;
            payOnlineBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            payOnlineBtn.EnableLongPress = false;
            payOnlineBtn.EnablePressAnimation = true;
            payOnlineBtn.EnableRippleEffect = true;
            payOnlineBtn.EnableShadow = false;
            payOnlineBtn.EnableTextWrapping = false;
            payOnlineBtn.Font = new Font("Gill Sans Ultra Bold Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            payOnlineBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            payOnlineBtn.GlowIntensity = 100;
            payOnlineBtn.GlowRadius = 20F;
            payOnlineBtn.GradientBackground = false;
            payOnlineBtn.GradientColor = Color.FromArgb(114, 168, 255);
            payOnlineBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            payOnlineBtn.HintText = null;
            payOnlineBtn.HoverBackColor = Color.FromArgb(114, 168, 255);
            payOnlineBtn.HoverFontStyle = FontStyle.Regular;
            payOnlineBtn.HoverTextColor = Color.White;
            payOnlineBtn.HoverTransitionDuration = 250;
            payOnlineBtn.ImageAlign = ContentAlignment.MiddleLeft;
            payOnlineBtn.ImagePadding = 5;
            payOnlineBtn.ImageSize = new Size(16, 16);
            payOnlineBtn.IsRadial = false;
            payOnlineBtn.IsReadOnly = false;
            payOnlineBtn.IsToggleButton = false;
            payOnlineBtn.IsToggled = false;
            payOnlineBtn.Location = new Point(459, 219);
            payOnlineBtn.LongPressDurationMS = 1000;
            payOnlineBtn.Margin = new Padding(4, 5, 4, 5);
            payOnlineBtn.Name = "payOnlineBtn";
            payOnlineBtn.NormalFontStyle = FontStyle.Regular;
            payOnlineBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            payOnlineBtn.ParticleCount = 15;
            payOnlineBtn.PressAnimationScale = 0.97F;
            payOnlineBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            payOnlineBtn.PressedFontStyle = FontStyle.Regular;
            payOnlineBtn.PressTransitionDuration = 150;
            payOnlineBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            payOnlineBtn.RippleColor = Color.FromArgb(255, 255, 255);
            payOnlineBtn.RippleOpacity = 0.3F;
            payOnlineBtn.RippleRadiusMultiplier = 0.6F;
            payOnlineBtn.ShadowBlur = 5;
            payOnlineBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            payOnlineBtn.ShadowOffset = new Point(2, 2);
            payOnlineBtn.ShakeDuration = 500;
            payOnlineBtn.ShakeIntensity = 5;
            payOnlineBtn.Size = new Size(240, 191);
            payOnlineBtn.TabIndex = 21;
            payOnlineBtn.Text = "Pay Cashless";
            payOnlineBtn.TextAlign = ContentAlignment.MiddleCenter;
            payOnlineBtn.TextColor = Color.White;
            payOnlineBtn.TooltipText = null;
            payOnlineBtn.UseAdvancedRendering = true;
            payOnlineBtn.UseParticles = false;
            payOnlineBtn.Click += payOnlineBtn_Click;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(10, 739);
            panel1.TabIndex = 23;
            panel1.Visible = false;
            // 
            // ticketPanel
            // 
            ticketPanel.AcrylicTintColor = Color.FromArgb(128, 255, 255, 255);
            ticketPanel.BackColor = Color.Transparent;
            ticketPanel.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            ticketPanel.BorderDashPattern = null;
            ticketPanel.BorderGradientEndColor = Color.Purple;
            ticketPanel.BorderGradientStartColor = Color.Blue;
            ticketPanel.BorderThickness = 2F;
            ticketPanel.Controls.Add(label1);
            ticketPanel.Controls.Add(lblSeatNumber);
            ticketPanel.Controls.Add(lblFare);
            ticketPanel.Controls.Add(lblBusName);
            ticketPanel.Controls.Add(lblRoute);
            ticketPanel.Controls.Add(qrCodePictureBox);
            ticketPanel.CornerRadiusBottomLeft = 10F;
            ticketPanel.CornerRadiusBottomRight = 10F;
            ticketPanel.CornerRadiusTopLeft = 10F;
            ticketPanel.CornerRadiusTopRight = 10F;
            ticketPanel.EnableAcrylicEffect = false;
            ticketPanel.EnableMicaEffect = false;
            ticketPanel.EnableRippleEffect = false;
            ticketPanel.FillColor = Color.White;
            ticketPanel.GradientColors = new Color[]
    {
    Color.White,
    Color.LightGray,
    Color.Gray
    };
            ticketPanel.GradientPositions = new float[]
    {
    0F,
    0.5F,
    1F
    };
            ticketPanel.Location = new Point(39, 206);
            ticketPanel.Margin = new Padding(43, 50, 43, 5);
            ticketPanel.Name = "ticketPanel";
            ticketPanel.PatternStyle = System.Drawing.Drawing2D.HatchStyle.Max;
            ticketPanel.RippleAlpha = 50;
            ticketPanel.RippleAlphaDecrement = 3;
            ticketPanel.RippleColor = Color.FromArgb(50, 255, 255, 255);
            ticketPanel.RippleMaxSize = 600F;
            ticketPanel.RippleSpeed = 15F;
            ticketPanel.ShowBorder = true;
            ticketPanel.Size = new Size(797, 215);
            ticketPanel.TabIndex = 0;
            ticketPanel.TabStop = true;
            ticketPanel.UseBorderGradient = false;
            ticketPanel.UseMultiGradient = false;
            ticketPanel.UsePatternTexture = false;
            ticketPanel.UseRadialGradient = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(20, 10);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(134, 29);
            label1.TabIndex = 20;
            label1.Text = "Bus Ticket";
            // 
            // lblSeatNumber
            // 
            lblSeatNumber.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblSeatNumber.AutoSize = true;
            lblSeatNumber.Font = new Font("Arial Narrow", 12F);
            lblSeatNumber.ForeColor = Color.Black;
            lblSeatNumber.Location = new Point(19, 82);
            lblSeatNumber.Margin = new Padding(4, 0, 4, 0);
            lblSeatNumber.Name = "lblSeatNumber";
            lblSeatNumber.Size = new Size(128, 29);
            lblSeatNumber.TabIndex = 19;
            lblSeatNumber.Text = "SeatNumebr:";
            // 
            // lblFare
            // 
            lblFare.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblFare.AutoSize = true;
            lblFare.Font = new Font("Arial Narrow", 12F);
            lblFare.ForeColor = Color.Red;
            lblFare.Location = new Point(20, 165);
            lblFare.Margin = new Padding(4, 0, 4, 0);
            lblFare.Name = "lblFare";
            lblFare.Size = new Size(67, 29);
            lblFare.TabIndex = 18;
            lblFare.Text = "₱ 120";
            // 
            // lblBusName
            // 
            lblBusName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblBusName.AutoSize = true;
            lblBusName.Font = new Font("Arial Narrow", 12F);
            lblBusName.ForeColor = Color.Black;
            lblBusName.Location = new Point(20, 43);
            lblBusName.Margin = new Padding(4, 0, 4, 0);
            lblBusName.Name = "lblBusName";
            lblBusName.Size = new Size(102, 29);
            lblBusName.TabIndex = 17;
            lblBusName.Text = "busName:";
            // 
            // lblRoute
            // 
            lblRoute.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblRoute.AutoSize = true;
            lblRoute.Font = new Font("Arial Narrow", 12F);
            lblRoute.ForeColor = Color.Black;
            lblRoute.Location = new Point(20, 118);
            lblRoute.Margin = new Padding(4, 0, 4, 0);
            lblRoute.Name = "lblRoute";
            lblRoute.Size = new Size(272, 29);
            lblRoute.TabIndex = 16;
            lblRoute.Text = "Balamban    ⟶    Cebu CSBT";
            // 
            // qrCodePictureBox
            // 
            qrCodePictureBox.Location = new Point(613, 18);
            qrCodePictureBox.Margin = new Padding(4, 5, 4, 5);
            qrCodePictureBox.Name = "qrCodePictureBox";
            qrCodePictureBox.Size = new Size(163, 178);
            qrCodePictureBox.TabIndex = 0;
            qrCodePictureBox.TabStop = false;
            // 
            // paymentOptionPnl
            // 
            paymentOptionPnl.AcrylicTintColor = Color.FromArgb(128, 255, 255, 255);
            paymentOptionPnl.BackColor = Color.Transparent;
            paymentOptionPnl.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            paymentOptionPnl.BorderDashPattern = null;
            paymentOptionPnl.BorderGradientEndColor = Color.Purple;
            paymentOptionPnl.BorderGradientStartColor = Color.Blue;
            paymentOptionPnl.BorderThickness = 2F;
            paymentOptionPnl.Controls.Add(qrCodePnl);
            paymentOptionPnl.Controls.Add(payCounterBtn);
            paymentOptionPnl.Controls.Add(payOnlineBtn);
            paymentOptionPnl.CornerRadiusBottomLeft = 10F;
            paymentOptionPnl.CornerRadiusBottomRight = 10F;
            paymentOptionPnl.CornerRadiusTopLeft = 10F;
            paymentOptionPnl.CornerRadiusTopRight = 10F;
            paymentOptionPnl.Dock = DockStyle.Fill;
            paymentOptionPnl.EnableAcrylicEffect = false;
            paymentOptionPnl.EnableMicaEffect = false;
            paymentOptionPnl.EnableRippleEffect = false;
            paymentOptionPnl.FillColor = Color.Transparent;
            paymentOptionPnl.GradientColors = new Color[]
    {
    Color.White,
    Color.LightGray,
    Color.Gray
    };
            paymentOptionPnl.GradientPositions = new float[]
    {
    0F,
    0.5F,
    1F
    };
            paymentOptionPnl.Location = new Point(10, 0);
            paymentOptionPnl.Name = "paymentOptionPnl";
            paymentOptionPnl.PatternStyle = System.Drawing.Drawing2D.HatchStyle.Max;
            paymentOptionPnl.RippleAlpha = 50;
            paymentOptionPnl.RippleAlphaDecrement = 3;
            paymentOptionPnl.RippleColor = Color.FromArgb(50, 255, 255, 255);
            paymentOptionPnl.RippleMaxSize = 600F;
            paymentOptionPnl.RippleSpeed = 15F;
            paymentOptionPnl.ShowBorder = true;
            paymentOptionPnl.Size = new Size(861, 729);
            paymentOptionPnl.TabIndex = 22;
            paymentOptionPnl.TabStop = true;
            paymentOptionPnl.UseBorderGradient = false;
            paymentOptionPnl.UseMultiGradient = false;
            paymentOptionPnl.UsePatternTexture = false;
            paymentOptionPnl.UseRadialGradient = false;
            // 
            // qrCodePnl
            // 
            qrCodePnl.AcrylicTintColor = Color.FromArgb(128, 255, 255, 255);
            qrCodePnl.BackColor = Color.Transparent;
            qrCodePnl.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            qrCodePnl.BorderDashPattern = null;
            qrCodePnl.BorderGradientEndColor = Color.Purple;
            qrCodePnl.BorderGradientStartColor = Color.Blue;
            qrCodePnl.BorderThickness = 2F;
            qrCodePnl.Controls.Add(label2);
            qrCodePnl.Controls.Add(qrCodePicBox);
            qrCodePnl.Controls.Add(doneBtn);
            qrCodePnl.CornerRadiusBottomLeft = 10F;
            qrCodePnl.CornerRadiusBottomRight = 10F;
            qrCodePnl.CornerRadiusTopLeft = 10F;
            qrCodePnl.CornerRadiusTopRight = 10F;
            qrCodePnl.EnableAcrylicEffect = false;
            qrCodePnl.EnableMicaEffect = false;
            qrCodePnl.EnableRippleEffect = false;
            qrCodePnl.FillColor = Color.FromArgb(119, 138, 213);
            qrCodePnl.GradientColors = new Color[]
    {
    Color.White,
    Color.LightGray,
    Color.Gray
    };
            qrCodePnl.GradientPositions = new float[]
    {
    0F,
    0.5F,
    1F
    };
            qrCodePnl.Location = new Point(289, 144);
            qrCodePnl.Name = "qrCodePnl";
            qrCodePnl.PatternStyle = System.Drawing.Drawing2D.HatchStyle.Max;
            qrCodePnl.RippleAlpha = 50;
            qrCodePnl.RippleAlphaDecrement = 3;
            qrCodePnl.RippleColor = Color.FromArgb(50, 255, 255, 255);
            qrCodePnl.RippleMaxSize = 600F;
            qrCodePnl.RippleSpeed = 15F;
            qrCodePnl.ShowBorder = true;
            qrCodePnl.Size = new Size(304, 349);
            qrCodePnl.TabIndex = 23;
            qrCodePnl.TabStop = true;
            qrCodePnl.UseBorderGradient = false;
            qrCodePnl.UseMultiGradient = false;
            qrCodePnl.UsePatternTexture = false;
            qrCodePnl.UseRadialGradient = false;
            // 
            // qrCodePicBox
            // 
            qrCodePicBox.Location = new Point(17, 15);
            qrCodePicBox.Name = "qrCodePicBox";
            qrCodePicBox.Size = new Size(272, 238);
            qrCodePicBox.TabIndex = 0;
            qrCodePicBox.TabStop = false;
            qrCodePicBox.Click += qrCodePicBox_Click;
            // 
            // doneBtn
            // 
            doneBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            doneBtn.AccessibleName = "Done";
            doneBtn.AutoSizeBasedOnText = false;
            doneBtn.BackColor = Color.Transparent;
            doneBtn.BadgeBackColor = Color.Red;
            doneBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            doneBtn.BadgeValue = 0;
            doneBtn.BadgeValueForeColor = Color.White;
            doneBtn.BorderColor = Color.FromArgb(119, 138, 213);
            doneBtn.BorderWidth = 2;
            doneBtn.ButtonBackColor = Color.White;
            doneBtn.ButtonImage = null;
            doneBtn.CanBeep = true;
            doneBtn.CanGlow = false;
            doneBtn.CanShake = true;
            doneBtn.ContextMenuStripEx = null;
            doneBtn.CornerRadiusBottomLeft = 5;
            doneBtn.CornerRadiusBottomRight = 5;
            doneBtn.CornerRadiusTopLeft = 5;
            doneBtn.CornerRadiusTopRight = 5;
            doneBtn.CustomCursor = Cursors.Default;
            doneBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            doneBtn.EnableLongPress = false;
            doneBtn.EnablePressAnimation = true;
            doneBtn.EnableRippleEffect = true;
            doneBtn.EnableShadow = false;
            doneBtn.EnableTextWrapping = false;
            doneBtn.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            doneBtn.ForeColor = Color.White;
            doneBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            doneBtn.GlowIntensity = 100;
            doneBtn.GlowRadius = 20F;
            doneBtn.GradientBackground = false;
            doneBtn.GradientColor = Color.FromArgb(114, 168, 255);
            doneBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            doneBtn.HintText = null;
            doneBtn.HoverBackColor = Color.FromArgb(114, 168, 255);
            doneBtn.HoverFontStyle = FontStyle.Regular;
            doneBtn.HoverTextColor = Color.White;
            doneBtn.HoverTransitionDuration = 250;
            doneBtn.ImageAlign = ContentAlignment.MiddleLeft;
            doneBtn.ImagePadding = 5;
            doneBtn.ImageSize = new Size(16, 16);
            doneBtn.IsRadial = false;
            doneBtn.IsReadOnly = false;
            doneBtn.IsToggleButton = false;
            doneBtn.IsToggled = false;
            doneBtn.Location = new Point(182, 302);
            doneBtn.LongPressDurationMS = 1000;
            doneBtn.Margin = new Padding(4, 5, 4, 5);
            doneBtn.Name = "doneBtn";
            doneBtn.NormalFontStyle = FontStyle.Regular;
            doneBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            doneBtn.ParticleCount = 15;
            doneBtn.PressAnimationScale = 0.97F;
            doneBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            doneBtn.PressedFontStyle = FontStyle.Regular;
            doneBtn.PressTransitionDuration = 150;
            doneBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            doneBtn.RippleColor = Color.FromArgb(255, 255, 255);
            doneBtn.RippleOpacity = 0.3F;
            doneBtn.RippleRadiusMultiplier = 0.6F;
            doneBtn.ShadowBlur = 5;
            doneBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            doneBtn.ShadowOffset = new Point(2, 2);
            doneBtn.ShakeDuration = 500;
            doneBtn.ShakeIntensity = 5;
            doneBtn.Size = new Size(107, 42);
            doneBtn.TabIndex = 21;
            doneBtn.Text = "Done";
            doneBtn.TextAlign = ContentAlignment.MiddleCenter;
            doneBtn.TextColor = Color.FromArgb(119, 138, 213);
            doneBtn.TooltipText = null;
            doneBtn.UseAdvancedRendering = true;
            doneBtn.UseParticles = false;
            doneBtn.Click += doneBtn_Click;
            // 
            // proceedToPaybtn
            // 
            proceedToPaybtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            proceedToPaybtn.AccessibleName = "Proceed to Payment";
            proceedToPaybtn.AutoSizeBasedOnText = false;
            proceedToPaybtn.BackColor = Color.Transparent;
            proceedToPaybtn.BadgeBackColor = Color.Red;
            proceedToPaybtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            proceedToPaybtn.BadgeValue = 0;
            proceedToPaybtn.BadgeValueForeColor = Color.White;
            proceedToPaybtn.BorderColor = Color.FromArgb(119, 138, 213);
            proceedToPaybtn.BorderWidth = 2;
            proceedToPaybtn.ButtonBackColor = Color.FromArgb(119, 138, 213);
            proceedToPaybtn.ButtonImage = null;
            proceedToPaybtn.CanBeep = true;
            proceedToPaybtn.CanGlow = false;
            proceedToPaybtn.CanShake = true;
            proceedToPaybtn.ContextMenuStripEx = null;
            proceedToPaybtn.CornerRadiusBottomLeft = 5;
            proceedToPaybtn.CornerRadiusBottomRight = 5;
            proceedToPaybtn.CornerRadiusTopLeft = 5;
            proceedToPaybtn.CornerRadiusTopRight = 5;
            proceedToPaybtn.CustomCursor = Cursors.Default;
            proceedToPaybtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            proceedToPaybtn.EnableLongPress = false;
            proceedToPaybtn.EnablePressAnimation = true;
            proceedToPaybtn.EnableRippleEffect = true;
            proceedToPaybtn.EnableShadow = false;
            proceedToPaybtn.EnableTextWrapping = false;
            proceedToPaybtn.Font = new Font("Century Gothic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            proceedToPaybtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            proceedToPaybtn.GlowIntensity = 100;
            proceedToPaybtn.GlowRadius = 20F;
            proceedToPaybtn.GradientBackground = false;
            proceedToPaybtn.GradientColor = Color.FromArgb(114, 168, 255);
            proceedToPaybtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            proceedToPaybtn.HintText = null;
            proceedToPaybtn.HoverBackColor = Color.FromArgb(114, 168, 255);
            proceedToPaybtn.HoverFontStyle = FontStyle.Regular;
            proceedToPaybtn.HoverTextColor = Color.White;
            proceedToPaybtn.HoverTransitionDuration = 250;
            proceedToPaybtn.ImageAlign = ContentAlignment.MiddleLeft;
            proceedToPaybtn.ImagePadding = 5;
            proceedToPaybtn.ImageSize = new Size(16, 16);
            proceedToPaybtn.IsRadial = false;
            proceedToPaybtn.IsReadOnly = false;
            proceedToPaybtn.IsToggleButton = false;
            proceedToPaybtn.IsToggled = false;
            proceedToPaybtn.Location = new Point(657, 675);
            proceedToPaybtn.LongPressDurationMS = 1000;
            proceedToPaybtn.Margin = new Padding(4, 5, 4, 5);
            proceedToPaybtn.Name = "proceedToPaybtn";
            proceedToPaybtn.NormalFontStyle = FontStyle.Regular;
            proceedToPaybtn.ParticleColor = Color.FromArgb(200, 200, 200);
            proceedToPaybtn.ParticleCount = 15;
            proceedToPaybtn.PressAnimationScale = 0.97F;
            proceedToPaybtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            proceedToPaybtn.PressedFontStyle = FontStyle.Regular;
            proceedToPaybtn.PressTransitionDuration = 150;
            proceedToPaybtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            proceedToPaybtn.RippleColor = Color.FromArgb(255, 255, 255);
            proceedToPaybtn.RippleOpacity = 0.3F;
            proceedToPaybtn.RippleRadiusMultiplier = 0.6F;
            proceedToPaybtn.ShadowBlur = 5;
            proceedToPaybtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            proceedToPaybtn.ShadowOffset = new Point(2, 2);
            proceedToPaybtn.ShakeDuration = 500;
            proceedToPaybtn.ShakeIntensity = 5;
            proceedToPaybtn.Size = new Size(202, 47);
            proceedToPaybtn.TabIndex = 21;
            proceedToPaybtn.Text = "Proceed to Payment";
            proceedToPaybtn.TextAlign = ContentAlignment.MiddleCenter;
            proceedToPaybtn.TextColor = Color.Black;
            proceedToPaybtn.TooltipText = null;
            proceedToPaybtn.UseAdvancedRendering = true;
            proceedToPaybtn.UseParticles = false;
            proceedToPaybtn.Click += proceedToPaybtn_Click;
            // 
            // panel2
            // 
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(10, 729);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(861, 10);
            panel2.TabIndex = 25;
            panel2.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(100, 271);
            label2.Name = "label2";
            label2.Size = new Size(102, 21);
            label2.TabIndex = 22;
            label2.Text = "09******361";
            // 
            // PaymentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 231, 250);
            ClientSize = new Size(871, 739);
            Controls.Add(paymentOptionPnl);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(ticketPanel);
            Controls.Add(proceedToPaybtn);
            Margin = new Padding(4, 5, 4, 5);
            Name = "PaymentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PaymentForm";
            ticketPanel.ResumeLayout(false);
            ticketPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)qrCodePictureBox).EndInit();
            paymentOptionPnl.ResumeLayout(false);
            qrCodePnl.ResumeLayout(false);
            qrCodePnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)qrCodePicBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SiticoneNetCoreUI.SiticoneButton payCounterBtn;
        private SiticoneNetCoreUI.SiticoneButton payOnlineBtn;
        private Panel panel1;
        private SiticoneNetCoreUI.SiticonePanel ticketPanel;
        private PictureBox qrCodePictureBox;
        private Label lblFare;
        private Label lblBusName;
        private Label lblRoute;
        private Label lblSeatNumber;
        private Panel panel2;
        private Label label1;
        private SiticoneNetCoreUI.SiticonePanel paymentOptionPnl;
        private SiticoneNetCoreUI.SiticoneButton proceedToPaybtn;
        private PictureBox qrCodePicBox;
        private SiticoneNetCoreUI.SiticoneButton doneBtn;
        private SiticoneNetCoreUI.SiticonePanel qrCodePnl;
        private Label label2;
    }
}