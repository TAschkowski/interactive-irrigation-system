namespace Desktop_App.GUI.ItemViewControls.DeviceButtons
{
    partial class DeviceActivateButtons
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
            this.DeviceFlipFlop = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // DeviceFlipFlop
            // 
            this.DeviceFlipFlop.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.DeviceFlipFlop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.DeviceFlipFlop.Location = new System.Drawing.Point(3, 3);
            this.DeviceFlipFlop.Name = "DeviceFlipFlop";
            this.DeviceFlipFlop.Size = new System.Drawing.Size(51, 51);
            this.DeviceFlipFlop.TabIndex = 0;
            this.DeviceFlipFlop.UseVisualStyleBackColor = true;
            this.DeviceFlipFlop.Click += new System.EventHandler(this.DeviceFlipFlop_Click);
            // 
            // DeviceActivateButtons
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.DeviceFlipFlop);
            this.MaximumSize = new System.Drawing.Size(190, 57);
            this.MinimumSize = new System.Drawing.Size(57, 57);
            this.Name = "DeviceActivateButtons";
            this.Size = new System.Drawing.Size(57, 57);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button DeviceFlipFlop;
    }
}
