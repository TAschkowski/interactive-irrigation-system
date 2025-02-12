namespace Desktop_App.GUI.AttributeControls
{
    partial class SensorsControl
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
            this.SensorTestButton = new System.Windows.Forms.Button();
            this.SensorPortText = new System.Windows.Forms.TextBox();
            this.ActorTestLabel = new System.Windows.Forms.Label();
            this.PortLabel = new System.Windows.Forms.Label();
            this.SensorsAttributesLabel = new System.Windows.Forms.Label();
            this.SensorTestText = new System.Windows.Forms.Label();
            this.SensorsControlToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // SensorTestButton
            // 
            this.SensorTestButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SensorTestButton.AutoSize = true;
            this.SensorTestButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SensorTestButton.Location = new System.Drawing.Point(38, 53);
            this.SensorTestButton.Name = "SensorTestButton";
            this.SensorTestButton.Size = new System.Drawing.Size(37, 23);
            this.SensorTestButton.TabIndex = 2;
            this.SensorTestButton.Text = "Run";
            this.SensorTestButton.UseVisualStyleBackColor = true;
            this.SensorTestButton.Visible = false;
            this.SensorTestButton.Click += new System.EventHandler(this.SensorTestButton_Click);
            // 
            // SensorPortText
            // 
            this.SensorPortText.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SensorPortText.Location = new System.Drawing.Point(38, 27);
            this.SensorPortText.MaxLength = 2;
            this.SensorPortText.Name = "SensorPortText";
            this.SensorPortText.Size = new System.Drawing.Size(37, 20);
            this.SensorPortText.TabIndex = 1;
            this.SensorsControlToolTip.SetToolTip(this.SensorPortText, "Should be a number greater than zero");
            this.SensorPortText.TextChanged += new System.EventHandler(this.SensorPortText_TextChanged);
            // 
            // ActorTestLabel
            // 
            this.ActorTestLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ActorTestLabel.AutoSize = true;
            this.ActorTestLabel.Location = new System.Drawing.Point(1, 58);
            this.ActorTestLabel.Name = "ActorTestLabel";
            this.ActorTestLabel.Size = new System.Drawing.Size(31, 13);
            this.ActorTestLabel.TabIndex = 0;
            this.ActorTestLabel.Text = "Test:";
            // 
            // PortLabel
            // 
            this.PortLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PortLabel.AutoSize = true;
            this.PortLabel.Location = new System.Drawing.Point(3, 30);
            this.PortLabel.Name = "PortLabel";
            this.PortLabel.Size = new System.Drawing.Size(29, 13);
            this.PortLabel.TabIndex = 0;
            this.PortLabel.Text = "Port:";
            // 
            // SensorsAttributesLabel
            // 
            this.SensorsAttributesLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.SensorsAttributesLabel.AutoSize = true;
            this.SensorsAttributesLabel.Location = new System.Drawing.Point(54, 0);
            this.SensorsAttributesLabel.Name = "SensorsAttributesLabel";
            this.SensorsAttributesLabel.Size = new System.Drawing.Size(94, 13);
            this.SensorsAttributesLabel.TabIndex = 0;
            this.SensorsAttributesLabel.Text = "Enter sensor\'s port";
            this.SensorsAttributesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SensorTestText
            // 
            this.SensorTestText.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SensorTestText.AutoSize = true;
            this.SensorTestText.Location = new System.Drawing.Point(101, 58);
            this.SensorTestText.Name = "SensorTestText";
            this.SensorTestText.Size = new System.Drawing.Size(74, 13);
            this.SensorTestText.TabIndex = 0;
            this.SensorTestText.Text = "Measurement:";
            this.SensorTestText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SensorsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.SensorTestText);
            this.Controls.Add(this.SensorsAttributesLabel);
            this.Controls.Add(this.SensorTestButton);
            this.Controls.Add(this.SensorPortText);
            this.Controls.Add(this.ActorTestLabel);
            this.Controls.Add(this.PortLabel);
            this.Name = "SensorsControl";
            this.Size = new System.Drawing.Size(196, 81);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button SensorTestButton;
        private System.Windows.Forms.TextBox SensorPortText;
        private System.Windows.Forms.Label ActorTestLabel;
        private System.Windows.Forms.Label PortLabel;
        private System.Windows.Forms.Label SensorsAttributesLabel;
        private System.Windows.Forms.Label SensorTestText;
        private System.Windows.Forms.ToolTip SensorsControlToolTip;
    }
}
