namespace BusTicketingSYSTEM
{
    partial class AddBusForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddBusForm));
            routeBox = new TextBox();
            busnameBox = new TextBox();
            operationtimeBox = new TextBox();
            fareBox = new TextBox();
            imageBox = new PictureBox();
            upload = new LinkLabel();
            addBtn = new SiticoneNetCoreUI.SiticoneButton();
            cancelBtn = new SiticoneNetCoreUI.SiticoneButton();
            driverBox = new TextBox();
            conductorBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)imageBox).BeginInit();
            SuspendLayout();
            // 
            // routeBox
            // 
            routeBox.Font = new Font("Century Gothic", 9.75F);
            routeBox.Location = new Point(74, 230);
            routeBox.Name = "routeBox";
            routeBox.Size = new Size(327, 31);
            routeBox.TabIndex = 1;
            // 
            // busnameBox
            // 
            busnameBox.Font = new Font("Century Gothic", 9.75F);
            busnameBox.Location = new Point(74, 285);
            busnameBox.Name = "busnameBox";
            busnameBox.Size = new Size(327, 31);
            busnameBox.TabIndex = 3;
            // 
            // operationtimeBox
            // 
            operationtimeBox.Font = new Font("Century Gothic", 9.75F);
            operationtimeBox.Location = new Point(74, 341);
            operationtimeBox.Name = "operationtimeBox";
            operationtimeBox.Size = new Size(327, 31);
            operationtimeBox.TabIndex = 5;
            // 
            // fareBox
            // 
            fareBox.Font = new Font("Century Gothic", 9.75F);
            fareBox.Location = new Point(74, 396);
            fareBox.Name = "fareBox";
            fareBox.Size = new Size(327, 31);
            fareBox.TabIndex = 7;
            // 
            // imageBox
            // 
            imageBox.Image = (Image)resources.GetObject("imageBox.Image");
            imageBox.InitialImage = (Image)resources.GetObject("imageBox.InitialImage");
            imageBox.Location = new Point(137, 22);
            imageBox.Name = "imageBox";
            imageBox.Size = new Size(193, 143);
            imageBox.SizeMode = PictureBoxSizeMode.Zoom;
            imageBox.TabIndex = 8;
            imageBox.TabStop = false;
            // 
            // upload
            // 
            upload.AutoSize = true;
            upload.LinkColor = Color.Black;
            upload.Location = new Point(160, 170);
            upload.Name = "upload";
            upload.Size = new Size(153, 23);
            upload.TabIndex = 9;
            upload.TabStop = true;
            upload.Text = "Upload Image";
            // 
            // addBtn
            // 
            addBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            addBtn.AccessibleName = "add";
            addBtn.AutoSizeBasedOnText = false;
            addBtn.BackColor = Color.Transparent;
            addBtn.BadgeBackColor = Color.Red;
            addBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            addBtn.BadgeValue = 0;
            addBtn.BadgeValueForeColor = Color.White;
            addBtn.BorderColor = Color.White;
            addBtn.BorderWidth = 2;
            addBtn.ButtonBackColor = Color.White;
            addBtn.ButtonImage = null;
            addBtn.CanBeep = true;
            addBtn.CanGlow = false;
            addBtn.CanShake = true;
            addBtn.ContextMenuStripEx = null;
            addBtn.CornerRadiusBottomLeft = 10;
            addBtn.CornerRadiusBottomRight = 10;
            addBtn.CornerRadiusTopLeft = 10;
            addBtn.CornerRadiusTopRight = 10;
            addBtn.CustomCursor = Cursors.Default;
            addBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            addBtn.EnableLongPress = false;
            addBtn.EnablePressAnimation = true;
            addBtn.EnableRippleEffect = true;
            addBtn.EnableShadow = false;
            addBtn.EnableTextWrapping = false;
            addBtn.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            addBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            addBtn.GlowIntensity = 100;
            addBtn.GlowRadius = 20F;
            addBtn.GradientBackground = false;
            addBtn.GradientColor = Color.FromArgb(114, 168, 255);
            addBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            addBtn.HintText = null;
            addBtn.HoverBackColor = Color.FromArgb(114, 168, 255);
            addBtn.HoverFontStyle = FontStyle.Regular;
            addBtn.HoverTextColor = Color.White;
            addBtn.HoverTransitionDuration = 250;
            addBtn.ImageAlign = ContentAlignment.MiddleLeft;
            addBtn.ImagePadding = 5;
            addBtn.ImageSize = new Size(16, 16);
            addBtn.IsRadial = false;
            addBtn.IsReadOnly = false;
            addBtn.IsToggleButton = false;
            addBtn.IsToggled = false;
            addBtn.Location = new Point(250, 553);
            addBtn.LongPressDurationMS = 1000;
            addBtn.Name = "addBtn";
            addBtn.NormalFontStyle = FontStyle.Regular;
            addBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            addBtn.ParticleCount = 15;
            addBtn.PressAnimationScale = 0.97F;
            addBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            addBtn.PressedFontStyle = FontStyle.Regular;
            addBtn.PressTransitionDuration = 150;
            addBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            addBtn.RippleColor = Color.FromArgb(255, 255, 255);
            addBtn.RippleOpacity = 0.3F;
            addBtn.RippleRadiusMultiplier = 0.6F;
            addBtn.ShadowBlur = 5;
            addBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            addBtn.ShadowOffset = new Point(2, 2);
            addBtn.ShakeDuration = 500;
            addBtn.ShakeIntensity = 5;
            addBtn.Size = new Size(153, 45);
            addBtn.TabIndex = 10;
            addBtn.Text = "add";
            addBtn.TextAlign = ContentAlignment.MiddleCenter;
            addBtn.TextColor = Color.Black;
            addBtn.TooltipText = null;
            addBtn.UseAdvancedRendering = true;
            addBtn.UseParticles = false;
            // 
            // cancelBtn
            // 
            cancelBtn.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard";
            cancelBtn.AccessibleName = "Cancel";
            cancelBtn.AutoSizeBasedOnText = false;
            cancelBtn.BackColor = Color.Transparent;
            cancelBtn.BadgeBackColor = Color.Red;
            cancelBtn.BadgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            cancelBtn.BadgeValue = 0;
            cancelBtn.BadgeValueForeColor = Color.White;
            cancelBtn.BorderColor = Color.White;
            cancelBtn.BorderWidth = 2;
            cancelBtn.ButtonBackColor = Color.White;
            cancelBtn.ButtonImage = null;
            cancelBtn.CanBeep = true;
            cancelBtn.CanGlow = false;
            cancelBtn.CanShake = true;
            cancelBtn.ContextMenuStripEx = null;
            cancelBtn.CornerRadiusBottomLeft = 10;
            cancelBtn.CornerRadiusBottomRight = 10;
            cancelBtn.CornerRadiusTopLeft = 10;
            cancelBtn.CornerRadiusTopRight = 10;
            cancelBtn.CustomCursor = Cursors.Default;
            cancelBtn.DisabledTextColor = Color.FromArgb(150, 150, 150);
            cancelBtn.EnableLongPress = false;
            cancelBtn.EnablePressAnimation = true;
            cancelBtn.EnableRippleEffect = true;
            cancelBtn.EnableShadow = false;
            cancelBtn.EnableTextWrapping = false;
            cancelBtn.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            cancelBtn.GlowColor = Color.FromArgb(100, 255, 255, 255);
            cancelBtn.GlowIntensity = 100;
            cancelBtn.GlowRadius = 20F;
            cancelBtn.GradientBackground = false;
            cancelBtn.GradientColor = Color.FromArgb(114, 168, 255);
            cancelBtn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            cancelBtn.HintText = null;
            cancelBtn.HoverBackColor = Color.FromArgb(114, 168, 255);
            cancelBtn.HoverFontStyle = FontStyle.Regular;
            cancelBtn.HoverTextColor = Color.White;
            cancelBtn.HoverTransitionDuration = 250;
            cancelBtn.ImageAlign = ContentAlignment.MiddleLeft;
            cancelBtn.ImagePadding = 5;
            cancelBtn.ImageSize = new Size(16, 16);
            cancelBtn.IsRadial = false;
            cancelBtn.IsReadOnly = false;
            cancelBtn.IsToggleButton = false;
            cancelBtn.IsToggled = false;
            cancelBtn.Location = new Point(74, 553);
            cancelBtn.LongPressDurationMS = 1000;
            cancelBtn.Name = "cancelBtn";
            cancelBtn.NormalFontStyle = FontStyle.Regular;
            cancelBtn.ParticleColor = Color.FromArgb(200, 200, 200);
            cancelBtn.ParticleCount = 15;
            cancelBtn.PressAnimationScale = 0.97F;
            cancelBtn.PressedBackColor = Color.FromArgb(74, 128, 235);
            cancelBtn.PressedFontStyle = FontStyle.Regular;
            cancelBtn.PressTransitionDuration = 150;
            cancelBtn.ReadOnlyTextColor = Color.FromArgb(100, 100, 100);
            cancelBtn.RippleColor = Color.FromArgb(255, 255, 255);
            cancelBtn.RippleOpacity = 0.3F;
            cancelBtn.RippleRadiusMultiplier = 0.6F;
            cancelBtn.ShadowBlur = 5;
            cancelBtn.ShadowColor = Color.FromArgb(100, 0, 0, 0);
            cancelBtn.ShadowOffset = new Point(2, 2);
            cancelBtn.ShakeDuration = 500;
            cancelBtn.ShakeIntensity = 5;
            cancelBtn.Size = new Size(153, 45);
            cancelBtn.TabIndex = 11;
            cancelBtn.Text = "Cancel";
            cancelBtn.TextAlign = ContentAlignment.MiddleCenter;
            cancelBtn.TextColor = Color.Black;
            cancelBtn.TooltipText = null;
            cancelBtn.UseAdvancedRendering = true;
            cancelBtn.UseParticles = false;
            // 
            // driverBox
            // 
            driverBox.Font = new Font("Century Gothic", 9.75F);
            driverBox.Location = new Point(74, 454);
            driverBox.Name = "driverBox";
            driverBox.Size = new Size(327, 31);
            driverBox.TabIndex = 13;
            // 
            // conductorBox
            // 
            conductorBox.Font = new Font("Century Gothic", 9.75F);
            conductorBox.Location = new Point(74, 511);
            conductorBox.Name = "conductorBox";
            conductorBox.Size = new Size(329, 31);
            conductorBox.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(74, 206);
            label1.Name = "label1";
            label1.Size = new Size(57, 21);
            label1.TabIndex = 16;
            label1.Text = "Route";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(74, 261);
            label2.Name = "label2";
            label2.Size = new Size(85, 21);
            label2.TabIndex = 17;
            label2.Text = "Bus name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(74, 319);
            label3.Name = "label3";
            label3.Size = new Size(184, 21);
            label3.TabIndex = 18;
            label3.Text = "Operation time period";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(74, 375);
            label4.Name = "label4";
            label4.Size = new Size(44, 21);
            label4.TabIndex = 19;
            label4.Text = "Fare";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(74, 430);
            label5.Name = "label5";
            label5.Size = new Size(84, 21);
            label5.TabIndex = 20;
            label5.Text = "Bus Driver";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(74, 488);
            label6.Name = "label6";
            label6.Size = new Size(96, 21);
            label6.TabIndex = 21;
            label6.Text = "Conductor";
            // 
            // AddBusForm
            // 
            AutoScaleDimensions = new SizeF(12F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 255);
            ClientSize = new Size(461, 628);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(conductorBox);
            Controls.Add(driverBox);
            Controls.Add(cancelBtn);
            Controls.Add(addBtn);
            Controls.Add(upload);
            Controls.Add(imageBox);
            Controls.Add(fareBox);
            Controls.Add(operationtimeBox);
            Controls.Add(busnameBox);
            Controls.Add(routeBox);
            Font = new Font("Century Gothic", 9.75F);
            Name = "AddBusForm";
            Text = "AddBusForm";
            ((System.ComponentModel.ISupportInitialize)imageBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox routeBox;
        private TextBox busnameBox;
        private TextBox operationtimeBox;
        private TextBox fareBox;
        private PictureBox imageBox;
        private LinkLabel upload;
        private SiticoneNetCoreUI.SiticoneButton addBtn;
        private SiticoneNetCoreUI.SiticoneButton cancelBtn;
        private TextBox driverBox;
        private TextBox conductorBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}