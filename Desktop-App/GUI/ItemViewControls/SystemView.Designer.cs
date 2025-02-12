namespace Desktop_App.GUI.ItemControls
{
    partial class SystemView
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
            this.ConnectionPropertyLabel = new System.Windows.Forms.Label();
            this.ConnectionStatusLabel = new System.Windows.Forms.Label();
            this.SystemInfoLabel = new System.Windows.Forms.Label();
            this.ControllerPropertyLabel = new System.Windows.Forms.Label();
            this.ControllerStatusLabel = new System.Windows.Forms.Label();
            this.PlantsPropertyLabel = new System.Windows.Forms.Label();
            this.PlantsStatusLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ConnectionPropertyLabel
            // 
            this.ConnectionPropertyLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ConnectionPropertyLabel.AutoSize = true;
            this.ConnectionPropertyLabel.Location = new System.Drawing.Point(10, 19);
            this.ConnectionPropertyLabel.Margin = new System.Windows.Forms.Padding(10, 3, 3, 3);
            this.ConnectionPropertyLabel.Name = "ConnectionPropertyLabel";
            this.ConnectionPropertyLabel.Size = new System.Drawing.Size(64, 13);
            this.ConnectionPropertyLabel.TabIndex = 0;
            this.ConnectionPropertyLabel.Text = "Connection:";
            this.ConnectionPropertyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ConnectionStatusLabel
            // 
            this.ConnectionStatusLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ConnectionStatusLabel.AutoSize = true;
            this.ConnectionStatusLabel.Location = new System.Drawing.Point(80, 19);
            this.ConnectionStatusLabel.Margin = new System.Windows.Forms.Padding(3);
            this.ConnectionStatusLabel.Name = "ConnectionStatusLabel";
            this.ConnectionStatusLabel.Size = new System.Drawing.Size(73, 13);
            this.ConnectionStatusLabel.TabIndex = 1;
            this.ConnectionStatusLabel.Text = "Disconnected";
            this.ConnectionStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SystemInfoLabel
            // 
            this.SystemInfoLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.SystemInfoLabel.AutoSize = true;
            this.SystemInfoLabel.Location = new System.Drawing.Point(130, 0);
            this.SystemInfoLabel.Name = "SystemInfoLabel";
            this.SystemInfoLabel.Size = new System.Drawing.Size(74, 13);
            this.SystemInfoLabel.TabIndex = 2;
            this.SystemInfoLabel.Text = "System Status";
            this.SystemInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ControllerPropertyLabel
            // 
            this.ControllerPropertyLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ControllerPropertyLabel.AutoSize = true;
            this.ControllerPropertyLabel.Location = new System.Drawing.Point(20, 38);
            this.ControllerPropertyLabel.Margin = new System.Windows.Forms.Padding(3);
            this.ControllerPropertyLabel.Name = "ControllerPropertyLabel";
            this.ControllerPropertyLabel.Size = new System.Drawing.Size(54, 13);
            this.ControllerPropertyLabel.TabIndex = 3;
            this.ControllerPropertyLabel.Text = "Controller:";
            this.ControllerPropertyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ControllerStatusLabel
            // 
            this.ControllerStatusLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ControllerStatusLabel.AutoSize = true;
            this.ControllerStatusLabel.Location = new System.Drawing.Point(80, 38);
            this.ControllerStatusLabel.Margin = new System.Windows.Forms.Padding(3);
            this.ControllerStatusLabel.Name = "ControllerStatusLabel";
            this.ControllerStatusLabel.Size = new System.Drawing.Size(61, 13);
            this.ControllerStatusLabel.TabIndex = 4;
            this.ControllerStatusLabel.Text = "Down Time";
            this.ControllerStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PlantsPropertyLabel
            // 
            this.PlantsPropertyLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.PlantsPropertyLabel.Location = new System.Drawing.Point(221, 18);
            this.PlantsPropertyLabel.Name = "PlantsPropertyLabel";
            this.PlantsPropertyLabel.Size = new System.Drawing.Size(51, 32);
            this.PlantsPropertyLabel.TabIndex = 5;
            this.PlantsPropertyLabel.Text = "Garden:";
            this.PlantsPropertyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PlantsStatusLabel
            // 
            this.PlantsStatusLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.PlantsStatusLabel.AutoSize = true;
            this.PlantsStatusLabel.Location = new System.Drawing.Point(278, 28);
            this.PlantsStatusLabel.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.PlantsStatusLabel.Name = "PlantsStatusLabel";
            this.PlantsStatusLabel.Size = new System.Drawing.Size(33, 13);
            this.PlantsStatusLabel.TabIndex = 6;
            this.PlantsStatusLabel.Text = "Dead";
            // 
            // SystemInfoControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.PlantsStatusLabel);
            this.Controls.Add(this.PlantsPropertyLabel);
            this.Controls.Add(this.ControllerStatusLabel);
            this.Controls.Add(this.ControllerPropertyLabel);
            this.Controls.Add(this.SystemInfoLabel);
            this.Controls.Add(this.ConnectionStatusLabel);
            this.Controls.Add(this.ConnectionPropertyLabel);
            this.MaximumSize = new System.Drawing.Size(321, 54);
            this.MinimumSize = new System.Drawing.Size(248, 54);
            this.Name = "SystemInfoControl";
            this.Size = new System.Drawing.Size(321, 54);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ConnectionPropertyLabel;
        private System.Windows.Forms.Label ConnectionStatusLabel;
        private System.Windows.Forms.Label SystemInfoLabel;
        private System.Windows.Forms.Label ControllerPropertyLabel;
        private System.Windows.Forms.Label ControllerStatusLabel;
        private System.Windows.Forms.Label PlantsPropertyLabel;
        private System.Windows.Forms.Label PlantsStatusLabel;
    }
}
