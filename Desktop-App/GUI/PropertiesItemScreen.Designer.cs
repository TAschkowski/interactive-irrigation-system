namespace Desktop_App.GUI
{
    partial class PropertiesItemScreen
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
            this.ItemLabel = new System.Windows.Forms.Label();
            this.NameLabel = new System.Windows.Forms.Label();
            this.DescriptionLabel = new System.Windows.Forms.Label();
            this.NameTextBox = new System.Windows.Forms.TextBox();
            this.DescriptionTextBox = new System.Windows.Forms.RichTextBox();
            this.AttributesControlPanel = new System.Windows.Forms.Panel();
            this.DeleteButton = new System.Windows.Forms.Button();
            this.ConfirmButton = new System.Windows.Forms.Button();
            this.AssingmentClearButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ItemLabel
            // 
            this.ItemLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ItemLabel.Location = new System.Drawing.Point(12, 15);
            this.ItemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ItemLabel.Name = "ItemLabel";
            this.ItemLabel.Size = new System.Drawing.Size(265, 16);
            this.ItemLabel.TabIndex = 0;
            this.ItemLabel.Text = "Item Info";
            this.ItemLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Location = new System.Drawing.Point(8, 49);
            this.NameLabel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(47, 16);
            this.NameLabel.TabIndex = 0;
            this.NameLabel.Text = "Name:";
            // 
            // DescriptionLabel
            // 
            this.DescriptionLabel.AutoSize = true;
            this.DescriptionLabel.Location = new System.Drawing.Point(8, 82);
            this.DescriptionLabel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DescriptionLabel.Name = "DescriptionLabel";
            this.DescriptionLabel.Size = new System.Drawing.Size(46, 16);
            this.DescriptionLabel.TabIndex = 0;
            this.DescriptionLabel.Text = "Notes:";
            // 
            // NameTextBox
            // 
            this.NameTextBox.Location = new System.Drawing.Point(67, 46);
            this.NameTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.NameTextBox.MaximumSize = new System.Drawing.Size(209, 20);
            this.NameTextBox.MaxLength = 20;
            this.NameTextBox.MinimumSize = new System.Drawing.Size(65, 20);
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.Size = new System.Drawing.Size(123, 22);
            this.NameTextBox.TabIndex = 1;
            // 
            // DescriptionTextBox
            // 
            this.DescriptionTextBox.Location = new System.Drawing.Point(67, 79);
            this.DescriptionTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DescriptionTextBox.Name = "DescriptionTextBox";
            this.DescriptionTextBox.Size = new System.Drawing.Size(209, 48);
            this.DescriptionTextBox.TabIndex = 2;
            this.DescriptionTextBox.Text = "";
            // 
            // AttributesControlPanel
            // 
            this.AttributesControlPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.AttributesControlPanel.AutoSize = true;
            this.AttributesControlPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AttributesControlPanel.Location = new System.Drawing.Point(12, 135);
            this.AttributesControlPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AttributesControlPanel.MinimumSize = new System.Drawing.Size(265, 25);
            this.AttributesControlPanel.Name = "AttributesControlPanel";
            this.AttributesControlPanel.Size = new System.Drawing.Size(265, 25);
            this.AttributesControlPanel.TabIndex = 3;
            // 
            // DeleteButton
            // 
            this.DeleteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.DeleteButton.BackgroundImage = global::Desktop_App.Properties.Resources.delete_button;
            this.DeleteButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.DeleteButton.Location = new System.Drawing.Point(8, 203);
            this.DeleteButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(40, 37);
            this.DeleteButton.TabIndex = 6;
            this.DeleteButton.UseVisualStyleBackColor = true;
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // ConfirmButton
            // 
            this.ConfirmButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ConfirmButton.BackgroundImage = global::Desktop_App.Properties.Resources.confirm_button;
            this.ConfirmButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ConfirmButton.Location = new System.Drawing.Point(237, 203);
            this.ConfirmButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ConfirmButton.Name = "ConfirmButton";
            this.ConfirmButton.Size = new System.Drawing.Size(40, 37);
            this.ConfirmButton.TabIndex = 5;
            this.ConfirmButton.UseVisualStyleBackColor = true;
            this.ConfirmButton.Click += new System.EventHandler(this.ConfirmButton_Click);
            // 
            // AssingmentClearButton
            // 
            this.AssingmentClearButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AssingmentClearButton.Location = new System.Drawing.Point(12, 167);
            this.AssingmentClearButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AssingmentClearButton.Name = "AssingmentClearButton";
            this.AssingmentClearButton.Size = new System.Drawing.Size(265, 28);
            this.AssingmentClearButton.TabIndex = 4;
            this.AssingmentClearButton.Text = "Clear All Assignments";
            this.AssingmentClearButton.UseVisualStyleBackColor = true;
            this.AssingmentClearButton.Click += new System.EventHandler(this.AssingmentClearButton_Click);
            // 
            // PropertiesItemScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(285, 247);
            this.Controls.Add(this.AssingmentClearButton);
            this.Controls.Add(this.ConfirmButton);
            this.Controls.Add(this.DeleteButton);
            this.Controls.Add(this.AttributesControlPanel);
            this.Controls.Add(this.DescriptionTextBox);
            this.Controls.Add(this.NameTextBox);
            this.Controls.Add(this.DescriptionLabel);
            this.Controls.Add(this.NameLabel);
            this.Controls.Add(this.ItemLabel);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PropertiesItemScreen";
            this.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "PropertiesItemScreen";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ItemLabel;
        private System.Windows.Forms.Label NameLabel;
        private System.Windows.Forms.Label DescriptionLabel;
        private System.Windows.Forms.TextBox NameTextBox;
        private System.Windows.Forms.RichTextBox DescriptionTextBox;
        private System.Windows.Forms.Panel AttributesControlPanel;
        private System.Windows.Forms.Button DeleteButton;
        private System.Windows.Forms.Button ConfirmButton;
        private System.Windows.Forms.Button AssingmentClearButton;
    }
}