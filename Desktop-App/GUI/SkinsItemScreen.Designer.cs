namespace Desktop_App.GUI
{
    partial class SkinsItemScreen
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
            this.SingleSkinCheckBox = new System.Windows.Forms.CheckBox();
            this.CustomLabel = new System.Windows.Forms.Label();
            this.StatesComboBox = new System.Windows.Forms.ComboBox();
            this.FileSelectionButton = new System.Windows.Forms.Button();
            this.SelectionTextBox = new System.Windows.Forms.RichTextBox();
            this.ConfirmButton = new System.Windows.Forms.Button();
            this.DiscardButton = new System.Windows.Forms.Button();
            this.FileResetButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // SingleSkinCheckBox
            // 
            this.SingleSkinCheckBox.AutoSize = true;
            this.SingleSkinCheckBox.Location = new System.Drawing.Point(12, 29);
            this.SingleSkinCheckBox.Name = "SingleSkinCheckBox";
            this.SingleSkinCheckBox.Size = new System.Drawing.Size(165, 17);
            this.SingleSkinCheckBox.TabIndex = 0;
            this.SingleSkinCheckBox.Text = "Use same skin for every state";
            this.SingleSkinCheckBox.UseVisualStyleBackColor = true;
            // 
            // CustomLabel
            // 
            this.CustomLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.CustomLabel.AutoSize = true;
            this.CustomLabel.Location = new System.Drawing.Point(61, 9);
            this.CustomLabel.Name = "CustomLabel";
            this.CustomLabel.Size = new System.Drawing.Size(100, 13);
            this.CustomLabel.TabIndex = 1;
            this.CustomLabel.Text = "Customize your item";
            this.CustomLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // StatesComboBox
            // 
            this.StatesComboBox.FormattingEnabled = true;
            this.StatesComboBox.Location = new System.Drawing.Point(12, 53);
            this.StatesComboBox.Name = "StatesComboBox";
            this.StatesComboBox.Size = new System.Drawing.Size(75, 21);
            this.StatesComboBox.TabIndex = 2;
            this.StatesComboBox.SelectedIndexChanged += new System.EventHandler(this.StatesCheckBox_SelectedIndexChanged);
            // 
            // FileSelectionButton
            // 
            this.FileSelectionButton.Location = new System.Drawing.Point(93, 53);
            this.FileSelectionButton.Name = "FileSelectionButton";
            this.FileSelectionButton.Size = new System.Drawing.Size(59, 21);
            this.FileSelectionButton.TabIndex = 3;
            this.FileSelectionButton.Text = "Select";
            this.FileSelectionButton.UseVisualStyleBackColor = true;
            this.FileSelectionButton.Click += new System.EventHandler(this.FileSelectionButton_Click);
            // 
            // SelectionTextBox
            // 
            this.SelectionTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SelectionTextBox.Location = new System.Drawing.Point(12, 80);
            this.SelectionTextBox.Name = "SelectionTextBox";
            this.SelectionTextBox.ReadOnly = true;
            this.SelectionTextBox.Size = new System.Drawing.Size(202, 74);
            this.SelectionTextBox.TabIndex = 4;
            this.SelectionTextBox.Text = "";
            // 
            // ConfirmButton
            // 
            this.ConfirmButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ConfirmButton.BackgroundImage = global::Desktop_App.Properties.Resources.confirm_button;
            this.ConfirmButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ConfirmButton.Location = new System.Drawing.Point(184, 160);
            this.ConfirmButton.Name = "ConfirmButton";
            this.ConfirmButton.Size = new System.Drawing.Size(30, 30);
            this.ConfirmButton.TabIndex = 5;
            this.ConfirmButton.UseVisualStyleBackColor = true;
            this.ConfirmButton.Click += new System.EventHandler(this.ConfirmButton_Click);
            // 
            // DiscardButton
            // 
            this.DiscardButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.DiscardButton.BackgroundImage = global::Desktop_App.Properties.Resources.discard_button;
            this.DiscardButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.DiscardButton.Location = new System.Drawing.Point(12, 160);
            this.DiscardButton.Name = "DiscardButton";
            this.DiscardButton.Size = new System.Drawing.Size(30, 30);
            this.DiscardButton.TabIndex = 6;
            this.DiscardButton.UseVisualStyleBackColor = true;
            this.DiscardButton.Click += new System.EventHandler(this.DiscardButton_Click);
            // 
            // FileResetButton
            // 
            this.FileResetButton.Location = new System.Drawing.Point(155, 53);
            this.FileResetButton.Name = "FileResetButton";
            this.FileResetButton.Size = new System.Drawing.Size(59, 21);
            this.FileResetButton.TabIndex = 7;
            this.FileResetButton.Text = "Reset";
            this.FileResetButton.UseVisualStyleBackColor = true;
            this.FileResetButton.Click += new System.EventHandler(this.FileResetButton_Click);
            // 
            // SkinsItemScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(226, 202);
            this.Controls.Add(this.FileResetButton);
            this.Controls.Add(this.DiscardButton);
            this.Controls.Add(this.ConfirmButton);
            this.Controls.Add(this.SelectionTextBox);
            this.Controls.Add(this.FileSelectionButton);
            this.Controls.Add(this.StatesComboBox);
            this.Controls.Add(this.CustomLabel);
            this.Controls.Add(this.SingleSkinCheckBox);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(242, 192);
            this.Name = "SkinsItemScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add a custom skin";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox SingleSkinCheckBox;
        private System.Windows.Forms.Label CustomLabel;
        private System.Windows.Forms.ComboBox StatesComboBox;
        private System.Windows.Forms.Button FileSelectionButton;
        private System.Windows.Forms.RichTextBox SelectionTextBox;
        private System.Windows.Forms.Button ConfirmButton;
        private System.Windows.Forms.Button DiscardButton;
        private System.Windows.Forms.Button FileResetButton;
    }
}