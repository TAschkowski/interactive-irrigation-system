namespace Desktop_App.GUI.SettingControls
{
    partial class ConnectionControl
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
            this.ConnectionControlLabel = new System.Windows.Forms.Label();
            this.AddressLabel = new System.Windows.Forms.Label();
            this.ProtocolLabel = new System.Windows.Forms.Label();
            this.IPAddressTextBox = new System.Windows.Forms.TextBox();
            this.PortSeparatorLabel = new System.Windows.Forms.Label();
            this.IPPortTextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // ConnectionControlLabel
            // 
            this.ConnectionControlLabel.AutoSize = true;
            this.ConnectionControlLabel.Location = new System.Drawing.Point(3, 0);
            this.ConnectionControlLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.ConnectionControlLabel.Name = "ConnectionControlLabel";
            this.ConnectionControlLabel.Size = new System.Drawing.Size(61, 13);
            this.ConnectionControlLabel.TabIndex = 0;
            this.ConnectionControlLabel.Text = "Connection";
            this.ConnectionControlLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AddressLabel
            // 
            this.AddressLabel.AutoSize = true;
            this.AddressLabel.Location = new System.Drawing.Point(3, 22);
            this.AddressLabel.Margin = new System.Windows.Forms.Padding(3);
            this.AddressLabel.Name = "AddressLabel";
            this.AddressLabel.Size = new System.Drawing.Size(117, 13);
            this.AddressLabel.TabIndex = 1;
            this.AddressLabel.Text = "> Controller IP Address:";
            this.AddressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProtocolLabel
            // 
            this.ProtocolLabel.AutoSize = true;
            this.ProtocolLabel.Location = new System.Drawing.Point(123, 22);
            this.ProtocolLabel.Margin = new System.Windows.Forms.Padding(0);
            this.ProtocolLabel.Name = "ProtocolLabel";
            this.ProtocolLabel.Size = new System.Drawing.Size(38, 13);
            this.ProtocolLabel.TabIndex = 3;
            this.ProtocolLabel.Text = "http://";
            // 
            // IPAddressTextBox
            // 
            this.IPAddressTextBox.Location = new System.Drawing.Point(164, 19);
            this.IPAddressTextBox.MaxLength = 15;
            this.IPAddressTextBox.Name = "IPAddressTextBox";
            this.IPAddressTextBox.Size = new System.Drawing.Size(102, 20);
            this.IPAddressTextBox.TabIndex = 4;
            // 
            // PortSeparatorLabel
            // 
            this.PortSeparatorLabel.AutoSize = true;
            this.PortSeparatorLabel.Location = new System.Drawing.Point(269, 22);
            this.PortSeparatorLabel.Margin = new System.Windows.Forms.Padding(0);
            this.PortSeparatorLabel.Name = "PortSeparatorLabel";
            this.PortSeparatorLabel.Size = new System.Drawing.Size(10, 13);
            this.PortSeparatorLabel.TabIndex = 5;
            this.PortSeparatorLabel.Text = ":";
            // 
            // IPPortTextBox
            // 
            this.IPPortTextBox.Location = new System.Drawing.Point(282, 19);
            this.IPPortTextBox.MaxLength = 5;
            this.IPPortTextBox.Name = "IPPortTextBox";
            this.IPPortTextBox.Size = new System.Drawing.Size(66, 20);
            this.IPPortTextBox.TabIndex = 6;
            // 
            // ConnectionControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.IPPortTextBox);
            this.Controls.Add(this.PortSeparatorLabel);
            this.Controls.Add(this.IPAddressTextBox);
            this.Controls.Add(this.ProtocolLabel);
            this.Controls.Add(this.AddressLabel);
            this.Controls.Add(this.ConnectionControlLabel);
            this.Name = "ConnectionControl";
            this.Size = new System.Drawing.Size(351, 42);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ConnectionControlLabel;
        private System.Windows.Forms.Label AddressLabel;
        private System.Windows.Forms.Label ProtocolLabel;
        private System.Windows.Forms.TextBox IPAddressTextBox;
        private System.Windows.Forms.Label PortSeparatorLabel;
        private System.Windows.Forms.TextBox IPPortTextBox;
    }
}
