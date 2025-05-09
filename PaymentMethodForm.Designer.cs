namespace BusTicketingSYSTEM
{
    partial class PaymentMethodForm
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
            label1 = new Label();
            doneBtn = new SiticoneNetCoreUI.SiticoneButton();
            gcashRadbtn = new SiticoneNetCoreUI.SiticoneRadioButton();
            paypalRadbtn = new SiticoneNetCoreUI.SiticoneRadioButton();
            mayaRadbtn = new SiticoneNetCoreUI.SiticoneRadioButton();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(99, 60);
            label1.Name = "label1";
            label1.Size = new Size(301, 30);
            label1.TabIndex = 0;
            label1.Text = "Select Payment Method";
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
            doneBtn.Location = new Point(347, 297);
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
            doneBtn.TabIndex = 22;
            doneBtn.Text = "Done";
            doneBtn.TextAlign = ContentAlignment.MiddleCenter;
            doneBtn.TextColor = Color.FromArgb(119, 138, 213);
            doneBtn.TooltipText = null;
            doneBtn.UseAdvancedRendering = true;
            doneBtn.UseParticles = false;
            doneBtn.Click += doneBtn_Click;
            // 
            // gcashRadbtn
            // 
            gcashRadbtn.AccessibleRole = AccessibleRole.RadioButton;
            gcashRadbtn.BackColor = Color.Transparent;
            gcashRadbtn.CanBeep = true;
            gcashRadbtn.CanShake = true;
            gcashRadbtn.Checked = false;
            gcashRadbtn.CheckedColor = Color.FromArgb(119, 138, 213);
            gcashRadbtn.ContainerBackColor = Color.FromArgb(20, 0, 0, 0);
            gcashRadbtn.ContainerBorderColor = Color.FromArgb(50, 0, 0, 0);
            gcashRadbtn.ContainerBorderWidth = 1;
            gcashRadbtn.ContainerBottomLeftRadius = 8;
            gcashRadbtn.ContainerBottomRightRadius = 8;
            gcashRadbtn.ContainerCheckedBorderColor = Color.FromArgb(50, 56, 128, 255);
            gcashRadbtn.ContainerCheckedColor = Color.FromArgb(20, 56, 128, 255);
            gcashRadbtn.ContainerCheckedHoverColor = Color.FromArgb(25, 56, 128, 255);
            gcashRadbtn.ContainerCheckedPressedColor = Color.FromArgb(30, 56, 128, 255);
            gcashRadbtn.ContainerHoverColor = Color.FromArgb(25, 0, 0, 0);
            gcashRadbtn.ContainerPadding = 8;
            gcashRadbtn.ContainerPressedColor = Color.FromArgb(30, 0, 0, 0);
            gcashRadbtn.ContainerTopLeftRadius = 8;
            gcashRadbtn.ContainerTopRightRadius = 8;
            gcashRadbtn.ContextMenu = null;
            gcashRadbtn.EnableRipple = false;
            gcashRadbtn.Font = new Font("Century Gothic", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gcashRadbtn.HoverCursor = Cursors.Hand;
            gcashRadbtn.IsContained = false;
            gcashRadbtn.IsReadOnly = false;
            gcashRadbtn.Location = new Point(133, 109);
            gcashRadbtn.MinimumSize = new Size(178, 29);
            gcashRadbtn.Name = "gcashRadbtn";
            gcashRadbtn.RippleColor = Color.FromArgb(40, 0, 120, 215);
            gcashRadbtn.RippleDuration = 0.5F;
            gcashRadbtn.RippleStyle = SiticoneNetCoreUI.SiticoneRadioButton.RippleAnimationStyle.Standard;
            gcashRadbtn.ShakeDuration = 0.5F;
            gcashRadbtn.Size = new Size(267, 42);
            gcashRadbtn.TabIndex = 23;
            gcashRadbtn.Text = "Gcash";
            gcashRadbtn.TextColor = Color.FromArgb(32, 32, 32);
            gcashRadbtn.ToolTipText = "";
            gcashRadbtn.UncheckedColor = Color.FromArgb(160, 160, 160);
            // 
            // paypalRadbtn
            // 
            paypalRadbtn.AccessibleRole = AccessibleRole.RadioButton;
            paypalRadbtn.BackColor = Color.Transparent;
            paypalRadbtn.CanBeep = true;
            paypalRadbtn.CanShake = true;
            paypalRadbtn.Checked = false;
            paypalRadbtn.CheckedColor = Color.FromArgb(119, 138, 213);
            paypalRadbtn.ContainerBackColor = Color.FromArgb(20, 0, 0, 0);
            paypalRadbtn.ContainerBorderColor = Color.FromArgb(50, 0, 0, 0);
            paypalRadbtn.ContainerBorderWidth = 1;
            paypalRadbtn.ContainerBottomLeftRadius = 8;
            paypalRadbtn.ContainerBottomRightRadius = 8;
            paypalRadbtn.ContainerCheckedBorderColor = Color.FromArgb(50, 56, 128, 255);
            paypalRadbtn.ContainerCheckedColor = Color.FromArgb(20, 56, 128, 255);
            paypalRadbtn.ContainerCheckedHoverColor = Color.FromArgb(25, 56, 128, 255);
            paypalRadbtn.ContainerCheckedPressedColor = Color.FromArgb(30, 56, 128, 255);
            paypalRadbtn.ContainerHoverColor = Color.FromArgb(25, 0, 0, 0);
            paypalRadbtn.ContainerPadding = 8;
            paypalRadbtn.ContainerPressedColor = Color.FromArgb(30, 0, 0, 0);
            paypalRadbtn.ContainerTopLeftRadius = 8;
            paypalRadbtn.ContainerTopRightRadius = 8;
            paypalRadbtn.ContextMenu = null;
            paypalRadbtn.EnableRipple = false;
            paypalRadbtn.Font = new Font("Century Gothic", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paypalRadbtn.HoverCursor = Cursors.Hand;
            paypalRadbtn.IsContained = false;
            paypalRadbtn.IsReadOnly = false;
            paypalRadbtn.Location = new Point(133, 157);
            paypalRadbtn.MinimumSize = new Size(178, 29);
            paypalRadbtn.Name = "paypalRadbtn";
            paypalRadbtn.RippleColor = Color.FromArgb(40, 0, 120, 215);
            paypalRadbtn.RippleDuration = 0.5F;
            paypalRadbtn.RippleStyle = SiticoneNetCoreUI.SiticoneRadioButton.RippleAnimationStyle.Standard;
            paypalRadbtn.ShakeDuration = 0.5F;
            paypalRadbtn.Size = new Size(267, 42);
            paypalRadbtn.TabIndex = 24;
            paypalRadbtn.Text = "Paypal";
            paypalRadbtn.TextColor = Color.FromArgb(32, 32, 32);
            paypalRadbtn.ToolTipText = "";
            paypalRadbtn.UncheckedColor = Color.FromArgb(160, 160, 160);
            // 
            // mayaRadbtn
            // 
            mayaRadbtn.AccessibleRole = AccessibleRole.RadioButton;
            mayaRadbtn.BackColor = Color.Transparent;
            mayaRadbtn.CanBeep = true;
            mayaRadbtn.CanShake = true;
            mayaRadbtn.Checked = false;
            mayaRadbtn.CheckedColor = Color.FromArgb(119, 138, 213);
            mayaRadbtn.ContainerBackColor = Color.FromArgb(20, 0, 0, 0);
            mayaRadbtn.ContainerBorderColor = Color.FromArgb(50, 0, 0, 0);
            mayaRadbtn.ContainerBorderWidth = 1;
            mayaRadbtn.ContainerBottomLeftRadius = 8;
            mayaRadbtn.ContainerBottomRightRadius = 8;
            mayaRadbtn.ContainerCheckedBorderColor = Color.FromArgb(50, 56, 128, 255);
            mayaRadbtn.ContainerCheckedColor = Color.FromArgb(20, 56, 128, 255);
            mayaRadbtn.ContainerCheckedHoverColor = Color.FromArgb(25, 56, 128, 255);
            mayaRadbtn.ContainerCheckedPressedColor = Color.FromArgb(30, 56, 128, 255);
            mayaRadbtn.ContainerHoverColor = Color.FromArgb(25, 0, 0, 0);
            mayaRadbtn.ContainerPadding = 8;
            mayaRadbtn.ContainerPressedColor = Color.FromArgb(30, 0, 0, 0);
            mayaRadbtn.ContainerTopLeftRadius = 8;
            mayaRadbtn.ContainerTopRightRadius = 8;
            mayaRadbtn.ContextMenu = null;
            mayaRadbtn.EnableRipple = false;
            mayaRadbtn.Font = new Font("Century Gothic", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mayaRadbtn.HoverCursor = Cursors.Hand;
            mayaRadbtn.IsContained = false;
            mayaRadbtn.IsReadOnly = false;
            mayaRadbtn.Location = new Point(133, 205);
            mayaRadbtn.MinimumSize = new Size(178, 29);
            mayaRadbtn.Name = "mayaRadbtn";
            mayaRadbtn.RippleColor = Color.FromArgb(40, 0, 120, 215);
            mayaRadbtn.RippleDuration = 0.5F;
            mayaRadbtn.RippleStyle = SiticoneNetCoreUI.SiticoneRadioButton.RippleAnimationStyle.Standard;
            mayaRadbtn.ShakeDuration = 0.5F;
            mayaRadbtn.Size = new Size(267, 42);
            mayaRadbtn.TabIndex = 25;
            mayaRadbtn.Text = "Maya";
            mayaRadbtn.TextColor = Color.FromArgb(32, 32, 32);
            mayaRadbtn.ToolTipText = "";
            mayaRadbtn.UncheckedColor = Color.FromArgb(160, 160, 160);
            // 
            // PaymentMethodForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(470, 353);
            Controls.Add(mayaRadbtn);
            Controls.Add(paypalRadbtn);
            Controls.Add(gcashRadbtn);
            Controls.Add(doneBtn);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "PaymentMethodForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PaymentMethodForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private SiticoneNetCoreUI.SiticoneButton doneBtn;
        private SiticoneNetCoreUI.SiticoneRadioButton gcashRadbtn;
        private SiticoneNetCoreUI.SiticoneRadioButton paypalRadbtn;
        private SiticoneNetCoreUI.SiticoneRadioButton mayaRadbtn;
    }
}