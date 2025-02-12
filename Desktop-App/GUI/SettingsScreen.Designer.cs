namespace Desktop_App.GUI
{
    partial class SettingsScreen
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
            this.ApplyButton = new System.Windows.Forms.Button();
            this.DiscardButton = new System.Windows.Forms.Button();
            this.ControlsTable = new System.Windows.Forms.TableLayoutPanel();
            this.ConnectionControl = new Desktop_App.GUI.SettingControls.ConnectionControl();
            this.AutoCareControl = new Desktop_App.GUI.SettingControls.AutoCareControl();
            this.ControlsTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // ApplyButton
            // 
            this.ApplyButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ApplyButton.AutoSize = true;
            this.ApplyButton.BackgroundImage = global::Desktop_App.Properties.Resources.confirm_button;
            this.ApplyButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ApplyButton.Location = new System.Drawing.Point(340, 107);
            this.ApplyButton.Name = "ApplyButton";
            this.ApplyButton.Size = new System.Drawing.Size(30, 30);
            this.ApplyButton.TabIndex = 1;
            this.ApplyButton.UseVisualStyleBackColor = true;
            this.ApplyButton.Click += new System.EventHandler(this.ApplyButton_Click);
            // 
            // DiscardButton
            // 
            this.DiscardButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.DiscardButton.AutoSize = true;
            this.DiscardButton.BackgroundImage = global::Desktop_App.Properties.Resources.discard_button;
            this.DiscardButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.DiscardButton.Location = new System.Drawing.Point(6, 107);
            this.DiscardButton.Name = "DiscardButton";
            this.DiscardButton.Size = new System.Drawing.Size(30, 30);
            this.DiscardButton.TabIndex = 2;
            this.DiscardButton.UseVisualStyleBackColor = true;
            this.DiscardButton.Click += new System.EventHandler(this.DiscardButton_Click);
            // 
            // ControlsTable
            // 
            this.ControlsTable.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ControlsTable.AutoSize = true;
            this.ControlsTable.ColumnCount = 1;
            this.ControlsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ControlsTable.Controls.Add(this.ConnectionControl, 0, 0);
            this.ControlsTable.Controls.Add(this.AutoCareControl, 0, 1);
            this.ControlsTable.Location = new System.Drawing.Point(6, 6);
            this.ControlsTable.MaximumSize = new System.Drawing.Size(364, 0);
            this.ControlsTable.MinimumSize = new System.Drawing.Size(364, 95);
            this.ControlsTable.Name = "ControlsTable";
            this.ControlsTable.RowCount = 2;
            this.ControlsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ControlsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ControlsTable.Size = new System.Drawing.Size(364, 95);
            this.ControlsTable.TabIndex = 3;
            // 
            // ConnectionControl
            // 
            this.ConnectionControl.AutoSize = true;
            this.ConnectionControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ConnectionControl.Location = new System.Drawing.Point(3, 3);
            this.ConnectionControl.Name = "ConnectionControl";
            this.ConnectionControl.Size = new System.Drawing.Size(351, 42);
            this.ConnectionControl.TabIndex = 0;
            // 
            // AutoCareControl
            // 
            this.AutoCareControl.AutoSize = true;
            this.AutoCareControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AutoCareControl.Location = new System.Drawing.Point(3, 51);
            this.AutoCareControl.Name = "AutoCareControl";
            this.AutoCareControl.Size = new System.Drawing.Size(261, 41);
            this.AutoCareControl.TabIndex = 1;
            // 
            // SettingsScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(376, 143);
            this.Controls.Add(this.ControlsTable);
            this.Controls.Add(this.DiscardButton);
            this.Controls.Add(this.ApplyButton);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(270, 100);
            this.Name = "SettingsScreen";
            this.Padding = new System.Windows.Forms.Padding(3);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.ControlsTable.ResumeLayout(false);
            this.ControlsTable.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button ApplyButton;
        private System.Windows.Forms.Button DiscardButton;
        private System.Windows.Forms.TableLayoutPanel ControlsTable;
        private SettingControls.ConnectionControl ConnectionControl;
        private SettingControls.AutoCareControl AutoCareControl;
    }
}