namespace BusTicketingSYSTEM
{
    partial class ConductorForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConductorForm));
            seatsPanel = new Panel();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            selectSeatBtn = new SiticoneNetCoreUI.SiticoneButton();
            busNamePanel = new Panel();
            busNameLabel = new Label();
            siticoneButton20 = new SiticoneNetCoreUI.SiticoneButton();
            resetSeats = new SiticoneNetCoreUI.SiticoneButton();
            standingBtn = new SiticoneNetCoreUI.SiticoneButton();
            seatsPanel.SuspendLayout();
            busNamePanel.SuspendLayout();
            SuspendLayout();
            // 
            // seatsPanel
            // 
            seatsPanel.BackColor = Color.FromArgb(119, 138, 213);
            seatsPanel.Controls.Add(button4);
            seatsPanel.Controls.Add(button3);
            seatsPanel.Controls.Add(button2);
            seatsPanel.Controls.Add(button1);
            seatsPanel.Dock = DockStyle.Top;
            seatsPanel.Location = new Point(0, 45);
            seatsPanel.Margin = new Padding(4, 5, 4, 5);
            seatsPanel.Name = "seatsPanel";
            seatsPanel.Size = new Size(609, 677);
            seatsPanel.TabIndex = 0;
            // 
            // button4
            // 
            button4.Location = new Point(362, 39);
            button4.Name = "button4";
            button4.Size = new Size(55, 55);
            button4.TabIndex = 3;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(211, 39);
            button3.Name = "button3";
            button3.Size = new Size(55, 55);
            button3.TabIndex = 2;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(438, 39);
            button2.Name = "button2";
            button2.Size = new Size(55, 55);
            button2.TabIndex = 1;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(133, 39);
            button1.Name = "button1";
            button1.Size = new Size(55, 55);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // selectSeatBtn
            // 
            selectSeatBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            selectSeatBtn.AccessibleName = "Select";
            selectSeatBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            selectSeatBtn.AutoSizeBasedOnText = false;
            selectSeatBtn.BackColor = Color.Transparent;
            selectSeatBtn.BadgeBackColor = Color.Red;
            selectSeatBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            selectSeatBtn.BadgeValue = 0;
            selectSeatBtn.BadgeValueForeColor = Color.White;
            selectSeatBtn.BorderColor = Color.FromArgb(119, 138, 213);
            selectSeatBtn.BorderWidth = 2;
            selectSeatBtn.ButtonBackColor = Color.FromArgb(239, 231, 250);
            selectSeatBtn.ButtonImage = null;
            selectSeatBtn.CanBeep = true;
            selectSeatBtn.CanGlow = false;
            selectSeatBtn.CanShake = true;
            selectSeatBtn.ContextMenuStripEx = null;
            selectSeatBtn.CornerRadiusBottomLeft = 5;
            selectSeatBtn.CornerRadiusBottomRight = 5;
            selectSeatBtn.CornerRadiusTopLeft = 5;
            selectSeatBtn.CornerRadiusTopRight = 5;
            selectSeatBtn.CustomCursor = Cursors.Default;
            selectSeatBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            selectSeatBtn.EnableLongPress = false;
            selectSeatBtn.EnablePressAnimation = true;
            selectSeatBtn.EnableRippleEffect = true;
            selectSeatBtn.EnableShadow = false;
            selectSeatBtn.EnableTextWrapping = false;
            selectSeatBtn.Font = new Font("Century Gothic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectSeatBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            selectSeatBtn.GlowIntensity = 100;
            selectSeatBtn.GlowRadius = 20F;
            selectSeatBtn.GradientBackground = false;
            selectSeatBtn.GradientColor = Color.FromArgb(114, 168, 255);
            selectSeatBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            selectSeatBtn.HintText = null;
            selectSeatBtn.HoverBackColor = Color.FromArgb(114, 168, 255);
            selectSeatBtn.HoverFontStyle = FontStyle.Regular;
            selectSeatBtn.HoverTextColor = Color.White;
            selectSeatBtn.HoverTransitionDuration = 250;
            selectSeatBtn.ImageAlign = ContentAlignment.MiddleLeft;
            selectSeatBtn.ImagePadding = 5;
            selectSeatBtn.ImageSize = new Size(55, 35);
            selectSeatBtn.IsRadial = false;
            selectSeatBtn.IsReadOnly = false;
            selectSeatBtn.IsToggleButton = false;
            selectSeatBtn.IsToggled = false;
            selectSeatBtn.Location = new Point(13, 747);
            selectSeatBtn.LongPressDurationMS = 1000;
            selectSeatBtn.Margin = new Padding(4, 20, 7, 5);
            selectSeatBtn.Name = "selectSeatBtn";
            selectSeatBtn.NormalFontStyle = FontStyle.Regular;
            selectSeatBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            selectSeatBtn.ParticleCount = 15;
            selectSeatBtn.PressAnimationScale = 0.97F;
            selectSeatBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            selectSeatBtn.PressedFontStyle = FontStyle.Regular;
            selectSeatBtn.PressTransitionDuration = 150;
            selectSeatBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            selectSeatBtn.RippleColor = Color.FromArgb(255, 255, 255);
            selectSeatBtn.RippleOpacity = 0.3F;
            selectSeatBtn.RippleRadiusMultiplier = 0.6F;
            selectSeatBtn.ShadowBlur = 5;
            selectSeatBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            selectSeatBtn.ShadowOffset = new Point(2, 2);
            selectSeatBtn.ShakeDuration = 500;
            selectSeatBtn.ShakeIntensity = 5;
            selectSeatBtn.Size = new Size(106, 50);
            selectSeatBtn.TabIndex = 29;
            selectSeatBtn.Text = "Select";
            selectSeatBtn.TextAlign = ContentAlignment.MiddleCenter;
            selectSeatBtn.TextColor = Color.Black;
            selectSeatBtn.TooltipText = null;
            selectSeatBtn.UseAdvancedRendering = true;
            selectSeatBtn.UseParticles = false;
            selectSeatBtn.Click += selectSeatBtn_Click;
            // 
            // busNamePanel
            // 
            busNamePanel.BackColor = Color.FromArgb(119, 138, 213);
            busNamePanel.Controls.Add(busNameLabel);
            busNamePanel.Controls.Add(siticoneButton20);
            busNamePanel.Dock = DockStyle.Top;
            busNamePanel.Location = new Point(0, 0);
            busNamePanel.Margin = new Padding(4, 5, 4, 5);
            busNamePanel.Name = "busNamePanel";
            busNamePanel.Size = new Size(609, 45);
            busNamePanel.TabIndex = 30;
            // 
            // busNameLabel
            // 
            busNameLabel.AutoSize = true;
            busNameLabel.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            busNameLabel.ForeColor = Color.White;
            busNameLabel.Location = new Point(6, 2);
            busNameLabel.Margin = new Padding(4, 0, 4, 0);
            busNameLabel.Name = "busNameLabel";
            busNameLabel.Size = new Size(220, 38);
            busNameLabel.TabIndex = 11;
            busNameLabel.Text = "Gabe - BusID";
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
            siticoneButton20.Location = new Point(560, 0);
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
            siticoneButton20.Size = new Size(49, 45);
            siticoneButton20.TabIndex = 10;
            siticoneButton20.TextAlign = ContentAlignment.MiddleLeft;
            siticoneButton20.TextColor = Color.Black;
            siticoneButton20.TooltipText = null;
            siticoneButton20.UseAdvancedRendering = true;
            siticoneButton20.UseParticles = false;
            siticoneButton20.Click += siticoneButton20_Click;
            // 
            // resetSeats
            // 
            resetSeats.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            resetSeats.AccessibleName = "Reset";
            resetSeats.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            resetSeats.AutoSizeBasedOnText = false;
            resetSeats.BackColor = Color.Transparent;
            resetSeats.BadgeBackColor = Color.Red;
            resetSeats.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            resetSeats.BadgeValue = 0;
            resetSeats.BadgeValueForeColor = Color.White;
            resetSeats.BorderColor = Color.FromArgb(119, 138, 213);
            resetSeats.BorderWidth = 2;
            resetSeats.ButtonBackColor = Color.FromArgb(239, 231, 250);
            resetSeats.ButtonImage = null;
            resetSeats.CanBeep = true;
            resetSeats.CanGlow = false;
            resetSeats.CanShake = true;
            resetSeats.ContextMenuStripEx = null;
            resetSeats.CornerRadiusBottomLeft = 5;
            resetSeats.CornerRadiusBottomRight = 5;
            resetSeats.CornerRadiusTopLeft = 5;
            resetSeats.CornerRadiusTopRight = 5;
            resetSeats.CustomCursor = Cursors.Default;
            resetSeats.DisabledTextColor = Color.FromArgb(150, 150, 150);
            resetSeats.EnableLongPress = false;
            resetSeats.EnablePressAnimation = true;
            resetSeats.EnableRippleEffect = true;
            resetSeats.EnableShadow = false;
            resetSeats.EnableTextWrapping = false;
            resetSeats.Font = new Font("Century Gothic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            resetSeats.GlowColor = Color.FromArgb(100, 255, 255, 255);
            resetSeats.GlowIntensity = 100;
            resetSeats.GlowRadius = 20F;
            resetSeats.GradientBackground = false;
            resetSeats.GradientColor = Color.FromArgb(114, 168, 255);
            resetSeats.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            resetSeats.HintText = null;
            resetSeats.HoverBackColor = Color.FromArgb(114, 168, 255);
            resetSeats.HoverFontStyle = FontStyle.Regular;
            resetSeats.HoverTextColor = Color.White;
            resetSeats.HoverTransitionDuration = 250;
            resetSeats.ImageAlign = ContentAlignment.MiddleLeft;
            resetSeats.ImagePadding = 5;
            resetSeats.ImageSize = new Size(55, 35);
            resetSeats.IsRadial = false;
            resetSeats.IsReadOnly = false;
            resetSeats.IsToggleButton = false;
            resetSeats.IsToggled = false;
            resetSeats.Location = new Point(487, 747);
            resetSeats.LongPressDurationMS = 1000;
            resetSeats.Margin = new Padding(4, 20, 7, 5);
            resetSeats.Name = "resetSeats";
            resetSeats.NormalFontStyle = FontStyle.Regular;
            resetSeats.ParticleColor = Color.FromArgb(200, 200, 200);
            resetSeats.ParticleCount = 15;
            resetSeats.PressAnimationScale = 0.97F;
            resetSeats.PressedBackColor = Color.FromArgb(74, 128, 235);
            resetSeats.PressedFontStyle = FontStyle.Regular;
            resetSeats.PressTransitionDuration = 150;
            resetSeats.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            resetSeats.RippleColor = Color.FromArgb(255, 255, 255);
            resetSeats.RippleOpacity = 0.3F;
            resetSeats.RippleRadiusMultiplier = 0.6F;
            resetSeats.ShadowBlur = 5;
            resetSeats.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            resetSeats.ShadowOffset = new Point(2, 2);
            resetSeats.ShakeDuration = 500;
            resetSeats.ShakeIntensity = 5;
            resetSeats.Size = new Size(106, 50);
            resetSeats.TabIndex = 31;
            resetSeats.Text = "Reset";
            resetSeats.TextAlign = ContentAlignment.MiddleCenter;
            resetSeats.TextColor = Color.Black;
            resetSeats.TooltipText = null;
            resetSeats.UseAdvancedRendering = true;
            resetSeats.UseParticles = false;
            resetSeats.Click += resetSeats_Click;
            // 
            // standingBtn
            // 
            standingBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            standingBtn.AccessibleName = "Standing";
            standingBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            standingBtn.AutoSizeBasedOnText = false;
            standingBtn.BackColor = Color.Transparent;
            standingBtn.BadgeBackColor = Color.Red;
            standingBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            standingBtn.BadgeValue = 0;
            standingBtn.BadgeValueForeColor = Color.White;
            standingBtn.BorderColor = Color.FromArgb(119, 138, 213);
            standingBtn.BorderWidth = 2;
            standingBtn.ButtonBackColor = Color.FromArgb(239, 231, 250);
            standingBtn.ButtonImage = null;
            standingBtn.CanBeep = true;
            standingBtn.CanGlow = false;
            standingBtn.CanShake = true;
            standingBtn.ContextMenuStripEx = null;
            standingBtn.CornerRadiusBottomLeft = 5;
            standingBtn.CornerRadiusBottomRight = 5;
            standingBtn.CornerRadiusTopLeft = 5;
            standingBtn.CornerRadiusTopRight = 5;
            standingBtn.CustomCursor = Cursors.Default;
            standingBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            standingBtn.EnableLongPress = false;
            standingBtn.EnablePressAnimation = true;
            standingBtn.EnableRippleEffect = true;
            standingBtn.EnableShadow = false;
            standingBtn.EnableTextWrapping = false;
            standingBtn.Font = new Font("Century Gothic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            standingBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            standingBtn.GlowIntensity = 100;
            standingBtn.GlowRadius = 20F;
            standingBtn.GradientBackground = false;
            standingBtn.GradientColor = Color.FromArgb(114, 168, 255);
            standingBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            standingBtn.HintText = null;
            standingBtn.HoverBackColor = Color.FromArgb(114, 168, 255);
            standingBtn.HoverFontStyle = FontStyle.Regular;
            standingBtn.HoverTextColor = Color.White;
            standingBtn.HoverTransitionDuration = 250;
            standingBtn.ImageAlign = ContentAlignment.MiddleLeft;
            standingBtn.ImagePadding = 5;
            standingBtn.ImageSize = new Size(55, 35);
            standingBtn.IsRadial = false;
            standingBtn.IsReadOnly = false;
            standingBtn.IsToggleButton = false;
            standingBtn.IsToggled = false;
            standingBtn.Location = new Point(130, 747);
            standingBtn.LongPressDurationMS = 1000;
            standingBtn.Margin = new Padding(4, 20, 7, 5);
            standingBtn.Name = "standingBtn";
            standingBtn.NormalFontStyle = FontStyle.Regular;
            standingBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            standingBtn.ParticleCount = 15;
            standingBtn.PressAnimationScale = 0.97F;
            standingBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            standingBtn.PressedFontStyle = FontStyle.Regular;
            standingBtn.PressTransitionDuration = 150;
            standingBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            standingBtn.RippleColor = Color.FromArgb(255, 255, 255);
            standingBtn.RippleOpacity = 0.3F;
            standingBtn.RippleRadiusMultiplier = 0.6F;
            standingBtn.ShadowBlur = 5;
            standingBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            standingBtn.ShadowOffset = new Point(2, 2);
            standingBtn.ShakeDuration = 500;
            standingBtn.ShakeIntensity = 5;
            standingBtn.Size = new Size(106, 50);
            standingBtn.TabIndex = 32;
            standingBtn.Text = "Standing";
            standingBtn.TextAlign = ContentAlignment.MiddleCenter;
            standingBtn.TextColor = Color.Black;
            standingBtn.TooltipText = null;
            standingBtn.UseAdvancedRendering = true;
            standingBtn.UseParticles = false;
            standingBtn.Click += standingBtn_Click;
            // 
            // ConductorForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 231, 250);
            ClientSize = new Size(609, 811);
            Controls.Add(standingBtn);
            Controls.Add(selectSeatBtn);
            Controls.Add(resetSeats);
            Controls.Add(seatsPanel);
            Controls.Add(busNamePanel);
            Margin = new Padding(4, 5, 4, 5);
            Name = "ConductorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ConductorForm";
            seatsPanel.ResumeLayout(false);
            busNamePanel.ResumeLayout(false);
            busNamePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel seatsPanel;
        private SiticoneNetCoreUI.SiticoneButton selectSeatBtn;
        private Panel busNamePanel;
        private SiticoneNetCoreUI.SiticoneButton siticoneButton20;
        private SiticoneNetCoreUI.SiticoneButton resetSeats;
        private Label busNameLabel;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private SiticoneNetCoreUI.SiticoneButton standingBtn;
    }
}