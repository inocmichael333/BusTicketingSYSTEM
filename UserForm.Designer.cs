namespace BusTicketingSYSTEM
{
    partial class UserForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserForm));
            tableLayoutPanel1 = new TableLayoutPanel();
            siticonePanel1 = new SiticoneNetCoreUI.SiticonePanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            profileBtn = new SiticoneNetCoreUI.SiticoneButton();
            bookticketBtn = new SiticoneNetCoreUI.SiticoneButton();
            homeBtn = new SiticoneNetCoreUI.SiticoneButton();
            historyBtn = new SiticoneNetCoreUI.SiticoneButton();
            settingsBtn = new SiticoneNetCoreUI.SiticoneButton();
            panel2 = new Panel();
            headerLabel = new SiticoneNetCoreUI.SiticoneShimmerLabel();
            siticoneButton20 = new SiticoneNetCoreUI.SiticoneButton();
            pictureBox6 = new PictureBox();
            siticoneButton21 = new SiticoneNetCoreUI.SiticoneButton();
            dashPanel = new Panel();
            tableLayoutPanel1.SuspendLayout();
            siticonePanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(siticonePanel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 647);
            tableLayoutPanel1.Margin = new Padding(4, 5, 4, 5);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1170, 103);
            tableLayoutPanel1.TabIndex = 4;
            tableLayoutPanel1.Visible = false;
            // 
            // siticonePanel1
            // 
            siticonePanel1.AcrylicTintColor = Color.FromArgb(128, 255, 255, 255);
            siticonePanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            siticonePanel1.BackColor = Color.Transparent;
            siticonePanel1.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            siticonePanel1.BorderDashPattern = null;
            siticonePanel1.BorderGradientEndColor = Color.FromArgb(84, 202, 242);
            siticonePanel1.BorderGradientStartColor = Color.FromArgb(84, 202, 242);
            siticonePanel1.BorderThickness = 2F;
            siticonePanel1.Controls.Add(tableLayoutPanel2);
            siticonePanel1.CornerRadiusBottomLeft = 30F;
            siticonePanel1.CornerRadiusBottomRight = 30F;
            siticonePanel1.CornerRadiusTopLeft = 30F;
            siticonePanel1.CornerRadiusTopRight = 30F;
            siticonePanel1.EnableAcrylicEffect = false;
            siticonePanel1.EnableMicaEffect = false;
            siticonePanel1.EnableRippleEffect = false;
            siticonePanel1.FillColor = Color.FromArgb(119, 138, 213);
            siticonePanel1.GradientColors = new Color[]
    {
    Color.White,
    Color.LightGray,
    Color.Gray
    };
            siticonePanel1.GradientPositions = new float[]
    {
    0F,
    0.5F,
    1F
    };
            siticonePanel1.Location = new Point(214, 5);
            siticonePanel1.Margin = new Padding(214, 5, 214, 5);
            siticonePanel1.Name = "siticonePanel1";
            siticonePanel1.PatternStyle = System.Drawing.Drawing2D.HatchStyle.Max;
            siticonePanel1.RippleAlpha = 50;
            siticonePanel1.RippleAlphaDecrement = 3;
            siticonePanel1.RippleColor = Color.FromArgb(50, 255, 255, 255);
            siticonePanel1.RippleMaxSize = 600F;
            siticonePanel1.RippleSpeed = 15F;
            siticonePanel1.ShowBorder = false;
            siticonePanel1.Size = new Size(742, 93);
            siticonePanel1.TabIndex = 1;
            siticonePanel1.TabStop = true;
            siticonePanel1.UseBorderGradient = false;
            siticonePanel1.UseMultiGradient = false;
            siticonePanel1.UsePatternTexture = false;
            siticonePanel1.UseRadialGradient = false;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.Transparent;
            tableLayoutPanel2.ColumnCount = 5;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.Controls.Add(profileBtn, 4, 0);
            tableLayoutPanel2.Controls.Add(bookticketBtn, 3, 0);
            tableLayoutPanel2.Controls.Add(homeBtn, 2, 0);
            tableLayoutPanel2.Controls.Add(historyBtn, 1, 0);
            tableLayoutPanel2.Controls.Add(settingsBtn, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Margin = new Padding(386, 5, 386, 5);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(742, 93);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // profileBtn
            // 
            profileBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            profileBtn.AccessibleName = "";
            profileBtn.AutoSizeBasedOnText = false;
            profileBtn.BackColor = Color.Transparent;
            profileBtn.BadgeBackColor = Color.Red;
            profileBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            profileBtn.BadgeValue = 0;
            profileBtn.BadgeValueForeColor = Color.White;
            profileBtn.BorderColor = Color.Transparent;
            profileBtn.BorderWidth = 2;
            profileBtn.ButtonBackColor = Color.Transparent;
            profileBtn.ButtonImage = Properties.Resources.person_35dp_000000_FILL0_wght300_GRAD0_opsz40;
            profileBtn.CanBeep = true;
            profileBtn.CanGlow = false;
            profileBtn.CanShake = true;
            profileBtn.ContextMenuStripEx = null;
            profileBtn.CornerRadiusBottomLeft = 10;
            profileBtn.CornerRadiusBottomRight = 10;
            profileBtn.CornerRadiusTopLeft = 10;
            profileBtn.CornerRadiusTopRight = 10;
            profileBtn.CustomCursor = Cursors.Default;
            profileBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            profileBtn.Dock = DockStyle.Fill;
            profileBtn.EnableLongPress = false;
            profileBtn.EnablePressAnimation = true;
            profileBtn.EnableRippleEffect = true;
            profileBtn.EnableShadow = false;
            profileBtn.EnableTextWrapping = false;
            profileBtn.Font = new Font("Segoe UI", 9F);
            profileBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            profileBtn.GlowIntensity = 100;
            profileBtn.GlowRadius = 20F;
            profileBtn.GradientBackground = false;
            profileBtn.GradientColor = Color.FromArgb(114, 168, 255);
            profileBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            profileBtn.HintText = null;
            profileBtn.HoverBackColor = Color.White;
            profileBtn.HoverFontStyle = FontStyle.Regular;
            profileBtn.HoverTextColor = Color.White;
            profileBtn.HoverTransitionDuration = 250;
            profileBtn.ImageAlign = ContentAlignment.MiddleCenter;
            profileBtn.ImagePadding = 5;
            profileBtn.ImageSize = new Size(30, 30);
            profileBtn.IsRadial = false;
            profileBtn.IsReadOnly = false;
            profileBtn.IsToggleButton = false;
            profileBtn.IsToggled = false;
            profileBtn.Location = new Point(595, 25);
            profileBtn.LongPressDurationMS = 1000;
            profileBtn.Margin = new Padding(3, 25, 14, 25);
            profileBtn.Name = "profileBtn";
            profileBtn.NormalFontStyle = FontStyle.Regular;
            profileBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            profileBtn.ParticleCount = 15;
            profileBtn.PressAnimationScale = 0.97F;
            profileBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            profileBtn.PressedFontStyle = FontStyle.Regular;
            profileBtn.PressTransitionDuration = 150;
            profileBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            profileBtn.RippleColor = Color.FromArgb(255, 255, 255);
            profileBtn.RippleOpacity = 0.3F;
            profileBtn.RippleRadiusMultiplier = 0.6F;
            profileBtn.ShadowBlur = 5;
            profileBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            profileBtn.ShadowOffset = new Point(2, 2);
            profileBtn.ShakeDuration = 500;
            profileBtn.ShakeIntensity = 5;
            profileBtn.Size = new Size(133, 43);
            profileBtn.TabIndex = 4;
            profileBtn.TextAlign = ContentAlignment.MiddleCenter;
            profileBtn.TextColor = Color.Black;
            profileBtn.TooltipText = null;
            profileBtn.UseAdvancedRendering = true;
            profileBtn.UseParticles = false;
            // 
            // bookticketBtn
            // 
            bookticketBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            bookticketBtn.AccessibleName = "";
            bookticketBtn.AutoSizeBasedOnText = false;
            bookticketBtn.BackColor = Color.Transparent;
            bookticketBtn.BadgeBackColor = Color.Red;
            bookticketBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            bookticketBtn.BadgeValue = 0;
            bookticketBtn.BadgeValueForeColor = Color.White;
            bookticketBtn.BorderColor = Color.Transparent;
            bookticketBtn.BorderWidth = 2;
            bookticketBtn.ButtonBackColor = Color.Transparent;
            bookticketBtn.ButtonImage = (Image)resources.GetObject("bookticketBtn.ButtonImage");
            bookticketBtn.CanBeep = true;
            bookticketBtn.CanGlow = false;
            bookticketBtn.CanShake = true;
            bookticketBtn.ContextMenuStripEx = null;
            bookticketBtn.CornerRadiusBottomLeft = 10;
            bookticketBtn.CornerRadiusBottomRight = 10;
            bookticketBtn.CornerRadiusTopLeft = 10;
            bookticketBtn.CornerRadiusTopRight = 10;
            bookticketBtn.CustomCursor = Cursors.Default;
            bookticketBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            bookticketBtn.Dock = DockStyle.Fill;
            bookticketBtn.EnableLongPress = false;
            bookticketBtn.EnablePressAnimation = true;
            bookticketBtn.EnableRippleEffect = true;
            bookticketBtn.EnableShadow = false;
            bookticketBtn.EnableTextWrapping = false;
            bookticketBtn.Font = new Font("Segoe UI", 9F);
            bookticketBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            bookticketBtn.GlowIntensity = 100;
            bookticketBtn.GlowRadius = 20F;
            bookticketBtn.GradientBackground = false;
            bookticketBtn.GradientColor = Color.FromArgb(114, 168, 255);
            bookticketBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            bookticketBtn.HintText = null;
            bookticketBtn.HoverBackColor = Color.White;
            bookticketBtn.HoverFontStyle = FontStyle.Regular;
            bookticketBtn.HoverTextColor = Color.White;
            bookticketBtn.HoverTransitionDuration = 250;
            bookticketBtn.ImageAlign = ContentAlignment.MiddleCenter;
            bookticketBtn.ImagePadding = 5;
            bookticketBtn.ImageSize = new Size(30, 30);
            bookticketBtn.IsRadial = false;
            bookticketBtn.IsReadOnly = false;
            bookticketBtn.IsToggleButton = false;
            bookticketBtn.IsToggled = false;
            bookticketBtn.Location = new Point(447, 25);
            bookticketBtn.LongPressDurationMS = 1000;
            bookticketBtn.Margin = new Padding(3, 25, 3, 25);
            bookticketBtn.Name = "bookticketBtn";
            bookticketBtn.NormalFontStyle = FontStyle.Regular;
            bookticketBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            bookticketBtn.ParticleCount = 15;
            bookticketBtn.PressAnimationScale = 0.97F;
            bookticketBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            bookticketBtn.PressedFontStyle = FontStyle.Regular;
            bookticketBtn.PressTransitionDuration = 150;
            bookticketBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            bookticketBtn.RippleColor = Color.FromArgb(255, 255, 255);
            bookticketBtn.RippleOpacity = 0.3F;
            bookticketBtn.RippleRadiusMultiplier = 0.6F;
            bookticketBtn.ShadowBlur = 5;
            bookticketBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            bookticketBtn.ShadowOffset = new Point(2, 2);
            bookticketBtn.ShakeDuration = 500;
            bookticketBtn.ShakeIntensity = 5;
            bookticketBtn.Size = new Size(142, 43);
            bookticketBtn.TabIndex = 3;
            bookticketBtn.TextAlign = ContentAlignment.MiddleCenter;
            bookticketBtn.TextColor = Color.Black;
            bookticketBtn.TooltipText = null;
            bookticketBtn.UseAdvancedRendering = true;
            bookticketBtn.UseParticles = false;
            // 
            // homeBtn
            // 
            homeBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            homeBtn.AccessibleName = "";
            homeBtn.AutoSizeBasedOnText = false;
            homeBtn.BackColor = Color.Transparent;
            homeBtn.BadgeBackColor = Color.Red;
            homeBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            homeBtn.BadgeValue = 0;
            homeBtn.BadgeValueForeColor = Color.White;
            homeBtn.BorderColor = Color.Transparent;
            homeBtn.BorderWidth = 2;
            homeBtn.ButtonBackColor = Color.Transparent;
            homeBtn.ButtonImage = (Image)resources.GetObject("homeBtn.ButtonImage");
            homeBtn.CanBeep = true;
            homeBtn.CanGlow = false;
            homeBtn.CanShake = true;
            homeBtn.ContextMenuStripEx = null;
            homeBtn.CornerRadiusBottomLeft = 10;
            homeBtn.CornerRadiusBottomRight = 10;
            homeBtn.CornerRadiusTopLeft = 10;
            homeBtn.CornerRadiusTopRight = 10;
            homeBtn.CustomCursor = Cursors.Default;
            homeBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            homeBtn.Dock = DockStyle.Fill;
            homeBtn.EnableLongPress = false;
            homeBtn.EnablePressAnimation = true;
            homeBtn.EnableRippleEffect = true;
            homeBtn.EnableShadow = false;
            homeBtn.EnableTextWrapping = false;
            homeBtn.Font = new Font("Segoe UI", 9F);
            homeBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            homeBtn.GlowIntensity = 100;
            homeBtn.GlowRadius = 20F;
            homeBtn.GradientBackground = false;
            homeBtn.GradientColor = Color.FromArgb(114, 168, 255);
            homeBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            homeBtn.HintText = null;
            homeBtn.HoverBackColor = Color.White;
            homeBtn.HoverFontStyle = FontStyle.Regular;
            homeBtn.HoverTextColor = Color.White;
            homeBtn.HoverTransitionDuration = 250;
            homeBtn.ImageAlign = ContentAlignment.MiddleCenter;
            homeBtn.ImagePadding = 5;
            homeBtn.ImageSize = new Size(30, 30);
            homeBtn.IsRadial = false;
            homeBtn.IsReadOnly = false;
            homeBtn.IsToggleButton = false;
            homeBtn.IsToggled = false;
            homeBtn.Location = new Point(299, 25);
            homeBtn.LongPressDurationMS = 1000;
            homeBtn.Margin = new Padding(3, 25, 3, 25);
            homeBtn.Name = "homeBtn";
            homeBtn.NormalFontStyle = FontStyle.Regular;
            homeBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            homeBtn.ParticleCount = 15;
            homeBtn.PressAnimationScale = 0.97F;
            homeBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            homeBtn.PressedFontStyle = FontStyle.Regular;
            homeBtn.PressTransitionDuration = 150;
            homeBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            homeBtn.RippleColor = Color.FromArgb(255, 255, 255);
            homeBtn.RippleOpacity = 0.3F;
            homeBtn.RippleRadiusMultiplier = 0.6F;
            homeBtn.ShadowBlur = 5;
            homeBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            homeBtn.ShadowOffset = new Point(2, 2);
            homeBtn.ShakeDuration = 500;
            homeBtn.ShakeIntensity = 5;
            homeBtn.Size = new Size(142, 43);
            homeBtn.TabIndex = 2;
            homeBtn.TextAlign = ContentAlignment.MiddleCenter;
            homeBtn.TextColor = Color.Black;
            homeBtn.TooltipText = null;
            homeBtn.UseAdvancedRendering = true;
            homeBtn.UseParticles = false;
            homeBtn.Click += homeBtn_Click;
            // 
            // historyBtn
            // 
            historyBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            historyBtn.AccessibleName = "";
            historyBtn.AutoSizeBasedOnText = false;
            historyBtn.BackColor = Color.Transparent;
            historyBtn.BadgeBackColor = Color.Red;
            historyBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            historyBtn.BadgeValue = 0;
            historyBtn.BadgeValueForeColor = Color.White;
            historyBtn.BorderColor = Color.Transparent;
            historyBtn.BorderWidth = 2;
            historyBtn.ButtonBackColor = Color.Transparent;
            historyBtn.ButtonImage = (Image)resources.GetObject("historyBtn.ButtonImage");
            historyBtn.CanBeep = true;
            historyBtn.CanGlow = false;
            historyBtn.CanShake = true;
            historyBtn.ContextMenuStripEx = null;
            historyBtn.CornerRadiusBottomLeft = 10;
            historyBtn.CornerRadiusBottomRight = 10;
            historyBtn.CornerRadiusTopLeft = 10;
            historyBtn.CornerRadiusTopRight = 10;
            historyBtn.CustomCursor = Cursors.Default;
            historyBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            historyBtn.Dock = DockStyle.Fill;
            historyBtn.EnableLongPress = false;
            historyBtn.EnablePressAnimation = true;
            historyBtn.EnableRippleEffect = true;
            historyBtn.EnableShadow = false;
            historyBtn.EnableTextWrapping = false;
            historyBtn.Font = new Font("Segoe UI", 9F);
            historyBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            historyBtn.GlowIntensity = 100;
            historyBtn.GlowRadius = 20F;
            historyBtn.GradientBackground = false;
            historyBtn.GradientColor = Color.FromArgb(114, 168, 255);
            historyBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            historyBtn.HintText = null;
            historyBtn.HoverBackColor = Color.White;
            historyBtn.HoverFontStyle = FontStyle.Regular;
            historyBtn.HoverTextColor = Color.White;
            historyBtn.HoverTransitionDuration = 250;
            historyBtn.ImageAlign = ContentAlignment.MiddleCenter;
            historyBtn.ImagePadding = 5;
            historyBtn.ImageSize = new Size(30, 30);
            historyBtn.IsRadial = false;
            historyBtn.IsReadOnly = false;
            historyBtn.IsToggleButton = false;
            historyBtn.IsToggled = false;
            historyBtn.Location = new Point(151, 25);
            historyBtn.LongPressDurationMS = 1000;
            historyBtn.Margin = new Padding(3, 25, 3, 25);
            historyBtn.Name = "historyBtn";
            historyBtn.NormalFontStyle = FontStyle.Regular;
            historyBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            historyBtn.ParticleCount = 15;
            historyBtn.PressAnimationScale = 0.97F;
            historyBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            historyBtn.PressedFontStyle = FontStyle.Regular;
            historyBtn.PressTransitionDuration = 150;
            historyBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            historyBtn.RippleColor = Color.FromArgb(255, 255, 255);
            historyBtn.RippleOpacity = 0.3F;
            historyBtn.RippleRadiusMultiplier = 0.6F;
            historyBtn.ShadowBlur = 5;
            historyBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            historyBtn.ShadowOffset = new Point(2, 2);
            historyBtn.ShakeDuration = 500;
            historyBtn.ShakeIntensity = 5;
            historyBtn.Size = new Size(142, 43);
            historyBtn.TabIndex = 1;
            historyBtn.TextAlign = ContentAlignment.MiddleCenter;
            historyBtn.TextColor = Color.Black;
            historyBtn.TooltipText = null;
            historyBtn.UseAdvancedRendering = true;
            historyBtn.UseParticles = false;
            // 
            // settingsBtn
            // 
            settingsBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            settingsBtn.AccessibleName = "";
            settingsBtn.AutoSizeBasedOnText = false;
            settingsBtn.BackColor = Color.Transparent;
            settingsBtn.BadgeBackColor = Color.Red;
            settingsBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            settingsBtn.BadgeValue = 0;
            settingsBtn.BadgeValueForeColor = Color.White;
            settingsBtn.BorderColor = Color.Transparent;
            settingsBtn.BorderWidth = 2;
            settingsBtn.ButtonBackColor = Color.Transparent;
            settingsBtn.ButtonImage = Properties.Resources.settings_35dp_000000_FILL0_wght300_GRAD0_opsz40;
            settingsBtn.CanBeep = true;
            settingsBtn.CanGlow = false;
            settingsBtn.CanShake = true;
            settingsBtn.ContextMenuStripEx = null;
            settingsBtn.CornerRadiusBottomLeft = 10;
            settingsBtn.CornerRadiusBottomRight = 10;
            settingsBtn.CornerRadiusTopLeft = 10;
            settingsBtn.CornerRadiusTopRight = 10;
            settingsBtn.CustomCursor = Cursors.Default;
            settingsBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            settingsBtn.Dock = DockStyle.Fill;
            settingsBtn.EnableLongPress = false;
            settingsBtn.EnablePressAnimation = true;
            settingsBtn.EnableRippleEffect = true;
            settingsBtn.EnableShadow = false;
            settingsBtn.EnableTextWrapping = false;
            settingsBtn.Font = new Font("Segoe UI", 9F);
            settingsBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            settingsBtn.GlowIntensity = 100;
            settingsBtn.GlowRadius = 20F;
            settingsBtn.GradientBackground = false;
            settingsBtn.GradientColor = Color.FromArgb(114, 168, 255);
            settingsBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            settingsBtn.HintText = null;
            settingsBtn.HoverBackColor = Color.White;
            settingsBtn.HoverFontStyle = FontStyle.Regular;
            settingsBtn.HoverTextColor = Color.White;
            settingsBtn.HoverTransitionDuration = 250;
            settingsBtn.ImageAlign = ContentAlignment.MiddleCenter;
            settingsBtn.ImagePadding = 5;
            settingsBtn.ImageSize = new Size(30, 30);
            settingsBtn.IsRadial = false;
            settingsBtn.IsReadOnly = false;
            settingsBtn.IsToggleButton = false;
            settingsBtn.IsToggled = false;
            settingsBtn.Location = new Point(14, 25);
            settingsBtn.LongPressDurationMS = 1000;
            settingsBtn.Margin = new Padding(14, 25, 3, 25);
            settingsBtn.Name = "settingsBtn";
            settingsBtn.NormalFontStyle = FontStyle.Regular;
            settingsBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            settingsBtn.ParticleCount = 15;
            settingsBtn.PressAnimationScale = 0.97F;
            settingsBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            settingsBtn.PressedFontStyle = FontStyle.Regular;
            settingsBtn.PressTransitionDuration = 150;
            settingsBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            settingsBtn.RippleColor = Color.FromArgb(255, 255, 255);
            settingsBtn.RippleOpacity = 0.3F;
            settingsBtn.RippleRadiusMultiplier = 0.6F;
            settingsBtn.ShadowBlur = 5;
            settingsBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            settingsBtn.ShadowOffset = new Point(2, 2);
            settingsBtn.ShakeDuration = 500;
            settingsBtn.ShakeIntensity = 5;
            settingsBtn.Size = new Size(131, 43);
            settingsBtn.TabIndex = 0;
            settingsBtn.TextAlign = ContentAlignment.MiddleCenter;
            settingsBtn.TextColor = Color.Black;
            settingsBtn.TooltipText = null;
            settingsBtn.UseAdvancedRendering = true;
            settingsBtn.UseParticles = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(headerLabel);
            panel2.Controls.Add(siticoneButton20);
            panel2.Controls.Add(pictureBox6);
            panel2.Controls.Add(siticoneButton21);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1170, 57);
            panel2.TabIndex = 10;
            // 
            // headerLabel
            // 
            headerLabel.AutoReverse = false;
            headerLabel.BackColor = Color.White;
            headerLabel.BaseColor = Color.Black;
            headerLabel.Direction = SiticoneNetCoreUI.ShimmerDirection.LeftToRight;
            headerLabel.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerLabel.IsAnimating = true;
            headerLabel.IsPaused = false;
            headerLabel.Location = new Point(76, 5);
            headerLabel.Margin = new Padding(4, 5, 4, 5);
            headerLabel.Name = "headerLabel";
            headerLabel.PauseDuration = 0;
            headerLabel.ShimmerColor = Color.Cyan;
            headerLabel.ShimmerOpacity = 1F;
            headerLabel.ShimmerSpeed = 50;
            headerLabel.ShimmerWidth = 0.2F;
            headerLabel.Size = new Size(176, 50);
            headerLabel.TabIndex = 0;
            headerLabel.Text = "Dashboard";
            headerLabel.ToolTipText = "";
            // 
            // siticoneButton20
            // 
            siticoneButton20.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            siticoneButton20.AccessibleName = "";
            siticoneButton20.AutoSizeBasedOnText = false;
            siticoneButton20.BackColor = Color.Transparent;
            siticoneButton20.BadgeBackColor = Color.Red;
            siticoneButton20.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            siticoneButton20.BadgeValue = 0;
            siticoneButton20.BadgeValueForeColor = Color.White;
            siticoneButton20.BorderColor = Color.Transparent;
            siticoneButton20.BorderWidth = 2;
            siticoneButton20.ButtonBackColor = Color.Transparent;
            siticoneButton20.ButtonImage = (Image)resources.GetObject("siticoneButton20.ButtonImage");
            siticoneButton20.CanBeep = true;
            siticoneButton20.CanGlow = false;
            siticoneButton20.CanShake = true;
            siticoneButton20.ContextMenuStripEx = null;
            siticoneButton20.CornerRadiusBottomLeft = 14;
            siticoneButton20.CornerRadiusBottomRight = 14;
            siticoneButton20.CornerRadiusTopLeft = 14;
            siticoneButton20.CornerRadiusTopRight = 14;
            siticoneButton20.CustomCursor = Cursors.Default;
            siticoneButton20.DisabledTextColor = Color.FromArgb(150, 150, 150);
            siticoneButton20.Dock = DockStyle.Right;
            siticoneButton20.EnableLongPress = false;
            siticoneButton20.EnablePressAnimation = true;
            siticoneButton20.EnableRippleEffect = true;
            siticoneButton20.EnableShadow = false;
            siticoneButton20.EnableTextWrapping = false;
            siticoneButton20.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            siticoneButton20.GlowColor = Color.FromArgb(100, 255, 255, 255);
            siticoneButton20.GlowIntensity = 100;
            siticoneButton20.GlowRadius = 20F;
            siticoneButton20.GradientBackground = false;
            siticoneButton20.GradientColor = Color.FromArgb(114, 168, 255);
            siticoneButton20.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            siticoneButton20.HintText = null;
            siticoneButton20.HoverBackColor = Color.FromArgb(114, 168, 255);
            siticoneButton20.HoverFontStyle = FontStyle.Regular;
            siticoneButton20.HoverTextColor = Color.White;
            siticoneButton20.HoverTransitionDuration = 250;
            siticoneButton20.ImageAlign = ContentAlignment.MiddleLeft;
            siticoneButton20.ImagePadding = 5;
            siticoneButton20.ImageSize = new Size(25, 25);
            siticoneButton20.IsRadial = false;
            siticoneButton20.IsReadOnly = false;
            siticoneButton20.IsToggleButton = false;
            siticoneButton20.IsToggled = false;
            siticoneButton20.Location = new Point(1072, 0);
            siticoneButton20.LongPressDurationMS = 1000;
            siticoneButton20.Margin = new Padding(4, 5, 4, 5);
            siticoneButton20.Name = "siticoneButton20";
            siticoneButton20.NormalFontStyle = FontStyle.Regular;
            siticoneButton20.ParticleColor = Color.FromArgb(200, 200, 200);
            siticoneButton20.ParticleCount = 15;
            siticoneButton20.PressAnimationScale = 0.97F;
            siticoneButton20.PressedBackColor = Color.FromArgb(74, 128, 235);
            siticoneButton20.PressedFontStyle = FontStyle.Regular;
            siticoneButton20.PressTransitionDuration = 150;
            siticoneButton20.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            siticoneButton20.RippleColor = Color.FromArgb(255, 255, 255);
            siticoneButton20.RippleOpacity = 0.3F;
            siticoneButton20.RippleRadiusMultiplier = 0.6F;
            siticoneButton20.ShadowBlur = 5;
            siticoneButton20.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            siticoneButton20.ShadowOffset = new Point(2, 2);
            siticoneButton20.ShakeDuration = 500;
            siticoneButton20.ShakeIntensity = 5;
            siticoneButton20.Size = new Size(49, 57);
            siticoneButton20.TabIndex = 9;
            siticoneButton20.TextAlign = ContentAlignment.MiddleLeft;
            siticoneButton20.TextColor = Color.Black;
            siticoneButton20.TooltipText = null;
            siticoneButton20.UseAdvancedRendering = true;
            siticoneButton20.UseParticles = false;
            siticoneButton20.Click += siticoneButton20_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.Dock = DockStyle.Left;
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(0, 0);
            pictureBox6.Margin = new Padding(4, 5, 4, 5);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(71, 57);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 8;
            pictureBox6.TabStop = false;
            // 
            // siticoneButton21
            // 
            siticoneButton21.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            siticoneButton21.AccessibleName = "";
            siticoneButton21.AutoSizeBasedOnText = false;
            siticoneButton21.BackColor = Color.Transparent;
            siticoneButton21.BadgeBackColor = Color.Red;
            siticoneButton21.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            siticoneButton21.BadgeValue = 0;
            siticoneButton21.BadgeValueForeColor = Color.White;
            siticoneButton21.BorderColor = Color.Transparent;
            siticoneButton21.BorderWidth = 2;
            siticoneButton21.ButtonBackColor = Color.Transparent;
            siticoneButton21.ButtonImage = Properties.Resources.account_circle_35dp_000000_FILL0_wght300_GRAD0_opsz40;
            siticoneButton21.CanBeep = true;
            siticoneButton21.CanGlow = false;
            siticoneButton21.CanShake = true;
            siticoneButton21.ContextMenuStripEx = null;
            siticoneButton21.CornerRadiusBottomLeft = 14;
            siticoneButton21.CornerRadiusBottomRight = 14;
            siticoneButton21.CornerRadiusTopLeft = 14;
            siticoneButton21.CornerRadiusTopRight = 14;
            siticoneButton21.CustomCursor = Cursors.Default;
            siticoneButton21.DisabledTextColor = Color.FromArgb(150, 150, 150);
            siticoneButton21.Dock = DockStyle.Right;
            siticoneButton21.EnableLongPress = false;
            siticoneButton21.EnablePressAnimation = true;
            siticoneButton21.EnableRippleEffect = true;
            siticoneButton21.EnableShadow = false;
            siticoneButton21.EnableTextWrapping = false;
            siticoneButton21.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            siticoneButton21.GlowColor = Color.FromArgb(100, 255, 255, 255);
            siticoneButton21.GlowIntensity = 100;
            siticoneButton21.GlowRadius = 20F;
            siticoneButton21.GradientBackground = false;
            siticoneButton21.GradientColor = Color.FromArgb(114, 168, 255);
            siticoneButton21.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            siticoneButton21.HintText = null;
            siticoneButton21.HoverBackColor = Color.FromArgb(114, 168, 255);
            siticoneButton21.HoverFontStyle = FontStyle.Regular;
            siticoneButton21.HoverTextColor = Color.White;
            siticoneButton21.HoverTransitionDuration = 250;
            siticoneButton21.ImageAlign = ContentAlignment.MiddleLeft;
            siticoneButton21.ImagePadding = 5;
            siticoneButton21.ImageSize = new Size(25, 25);
            siticoneButton21.IsRadial = false;
            siticoneButton21.IsReadOnly = false;
            siticoneButton21.IsToggleButton = false;
            siticoneButton21.IsToggled = false;
            siticoneButton21.Location = new Point(1121, 0);
            siticoneButton21.LongPressDurationMS = 1000;
            siticoneButton21.Margin = new Padding(4, 5, 4, 5);
            siticoneButton21.Name = "siticoneButton21";
            siticoneButton21.NormalFontStyle = FontStyle.Regular;
            siticoneButton21.ParticleColor = Color.FromArgb(200, 200, 200);
            siticoneButton21.ParticleCount = 15;
            siticoneButton21.PressAnimationScale = 0.97F;
            siticoneButton21.PressedBackColor = Color.FromArgb(74, 128, 235);
            siticoneButton21.PressedFontStyle = FontStyle.Regular;
            siticoneButton21.PressTransitionDuration = 150;
            siticoneButton21.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            siticoneButton21.RippleColor = Color.FromArgb(255, 255, 255);
            siticoneButton21.RippleOpacity = 0.3F;
            siticoneButton21.RippleRadiusMultiplier = 0.6F;
            siticoneButton21.ShadowBlur = 5;
            siticoneButton21.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            siticoneButton21.ShadowOffset = new Point(2, 2);
            siticoneButton21.ShakeDuration = 500;
            siticoneButton21.ShakeIntensity = 5;
            siticoneButton21.Size = new Size(49, 57);
            siticoneButton21.TabIndex = 7;
            siticoneButton21.TextAlign = ContentAlignment.MiddleLeft;
            siticoneButton21.TextColor = Color.Black;
            siticoneButton21.TooltipText = null;
            siticoneButton21.UseAdvancedRendering = true;
            siticoneButton21.UseParticles = false;
            siticoneButton21.Visible = false;
            // 
            // dashPanel
            // 
            dashPanel.Dock = DockStyle.Fill;
            dashPanel.Location = new Point(0, 57);
            dashPanel.Margin = new Padding(4, 5, 4, 5);
            dashPanel.Name = "dashPanel";
            dashPanel.Size = new Size(1170, 590);
            dashPanel.TabIndex = 11;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(254, 254, 254);
            ClientSize = new Size(1170, 750);
            Controls.Add(dashPanel);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "UserForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UserForm";
            tableLayoutPanel1.ResumeLayout(false);
            siticonePanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private SiticoneNetCoreUI.SiticonePanel siticonePanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private SiticoneNetCoreUI.SiticoneButton profileBtn;
        private SiticoneNetCoreUI.SiticoneButton bookticketBtn;
        private SiticoneNetCoreUI.SiticoneButton homeBtn;
        private SiticoneNetCoreUI.SiticoneButton historyBtn;
        private SiticoneNetCoreUI.SiticoneButton settingsBtn;
        private Panel panel2;
        private SiticoneNetCoreUI.SiticoneButton siticoneButton20;
        private PictureBox pictureBox6;
        private SiticoneNetCoreUI.SiticoneButton siticoneButton21;
        private Panel dashPanel;
        private SiticoneNetCoreUI.SiticoneShimmerLabel headerLabel;
    }
}