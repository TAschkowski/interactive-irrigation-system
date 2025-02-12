namespace Desktop_App.GUI.ItemViewControls.DeviceButtons
{
    partial class AttributeActivateButtons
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.MoistureButton = new System.Windows.Forms.Button();
            this.TemperatureButton = new System.Windows.Forms.Button();
            this.LightingButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // MoistureButton
            // 
            this.MoistureButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MoistureButton.BackgroundImage = global::Desktop_App.Properties.Resources.pump_activate_button;
            this.MoistureButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.MoistureButton.Location = new System.Drawing.Point(3, 3);
            this.MoistureButton.MaximumSize = new System.Drawing.Size(51, 51);
            this.MoistureButton.MinimumSize = new System.Drawing.Size(51, 51);
            this.MoistureButton.Name = "MoistureButton";
            this.MoistureButton.Size = new System.Drawing.Size(51, 51);
            this.MoistureButton.TabIndex = 0;
            this.MoistureButton.Click += new System.EventHandler(this.MoistureButton_Click);
            // 
            // TemperatureButton
            // 
            this.TemperatureButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TemperatureButton.BackgroundImage = global::Desktop_App.Properties.Resources.heater_activate_button;
            this.TemperatureButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.TemperatureButton.Location = new System.Drawing.Point(60, 3);
            this.TemperatureButton.MaximumSize = new System.Drawing.Size(51, 51);
            this.TemperatureButton.MinimumSize = new System.Drawing.Size(51, 51);
            this.TemperatureButton.Name = "TemperatureButton";
            this.TemperatureButton.Size = new System.Drawing.Size(51, 51);
            this.TemperatureButton.TabIndex = 1;
            this.TemperatureButton.UseVisualStyleBackColor = true;
            this.TemperatureButton.Click += new System.EventHandler(this.TemperatureButton_Click);
            // 
            // LightingButton
            // 
            this.LightingButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LightingButton.BackgroundImage = global::Desktop_App.Properties.Resources.lamp_activate_button;
            this.LightingButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.LightingButton.Location = new System.Drawing.Point(117, 3);
            this.LightingButton.MaximumSize = new System.Drawing.Size(51, 51);
            this.LightingButton.MinimumSize = new System.Drawing.Size(51, 51);
            this.LightingButton.Name = "LightingButton";
            this.LightingButton.Size = new System.Drawing.Size(51, 51);
            this.LightingButton.TabIndex = 2;
            this.LightingButton.UseVisualStyleBackColor = true;
            this.LightingButton.Click += new System.EventHandler(this.LightingButton_Click);
            // 
            // AttributeActivateButtons
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.LightingButton);
            this.Controls.Add(this.TemperatureButton);
            this.Controls.Add(this.MoistureButton);
            this.MaximumSize = new System.Drawing.Size(190, 57);
            this.MinimumSize = new System.Drawing.Size(171, 57);
            this.Name = "AttributeActivateButtons";
            this.Size = new System.Drawing.Size(171, 57);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button MoistureButton;
        private System.Windows.Forms.Button TemperatureButton;
        private System.Windows.Forms.Button LightingButton;
    }
}
