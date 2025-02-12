namespace Desktop_App.GUI.ItemControls
{
    partial class ItemView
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
            this.PictureBox = new System.Windows.Forms.PictureBox();
            this.NameTextBox = new System.Windows.Forms.TextBox();
            this.DescriptionPropertyLabel = new System.Windows.Forms.Label();
            this.DescriptionCollapseButton = new System.Windows.Forms.Button();
            this.ItemTypeBanner = new System.Windows.Forms.PictureBox();
            this.StatsLabel = new System.Windows.Forms.Label();
            this.StatsPanel = new System.Windows.Forms.Panel();
            this.StatsCollapseButton = new System.Windows.Forms.Button();
            this.NamePropertyLabel = new System.Windows.Forms.Label();
            this.ItemInfoTable = new System.Windows.Forms.TableLayoutPanel();
            this.DescriptionPanel = new System.Windows.Forms.Panel();
            this.DeviceButtonsPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ItemTypeBanner)).BeginInit();
            this.ItemInfoTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // PictureBox
            // 
            this.PictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PictureBox.Location = new System.Drawing.Point(6, 69);
            this.PictureBox.Name = "PictureBox";
            this.PictureBox.Size = new System.Drawing.Size(190, 245);
            this.PictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PictureBox.TabIndex = 0;
            this.PictureBox.TabStop = false;
            // 
            // NameTextBox
            // 
            this.NameTextBox.Location = new System.Drawing.Point(38, 0);
            this.NameTextBox.Margin = new System.Windows.Forms.Padding(0);
            this.NameTextBox.MaximumSize = new System.Drawing.Size(120, 20);
            this.NameTextBox.MinimumSize = new System.Drawing.Size(4, 20);
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.ReadOnly = true;
            this.NameTextBox.Size = new System.Drawing.Size(120, 20);
            this.NameTextBox.TabIndex = 6;
            // 
            // DescriptionPropertyLabel
            // 
            this.DescriptionPropertyLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DescriptionPropertyLabel.AutoSize = true;
            this.DescriptionPropertyLabel.Location = new System.Drawing.Point(0, 23);
            this.DescriptionPropertyLabel.Margin = new System.Windows.Forms.Padding(0);
            this.DescriptionPropertyLabel.MaximumSize = new System.Drawing.Size(0, 23);
            this.DescriptionPropertyLabel.MinimumSize = new System.Drawing.Size(0, 23);
            this.DescriptionPropertyLabel.Name = "DescriptionPropertyLabel";
            this.DescriptionPropertyLabel.Size = new System.Drawing.Size(38, 23);
            this.DescriptionPropertyLabel.TabIndex = 7;
            this.DescriptionPropertyLabel.Text = "Notes:";
            this.DescriptionPropertyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DescriptionCollapseButton
            // 
            this.DescriptionCollapseButton.Location = new System.Drawing.Point(38, 23);
            this.DescriptionCollapseButton.Margin = new System.Windows.Forms.Padding(0);
            this.DescriptionCollapseButton.Name = "DescriptionCollapseButton";
            this.DescriptionCollapseButton.Size = new System.Drawing.Size(23, 23);
            this.DescriptionCollapseButton.TabIndex = 9;
            this.DescriptionCollapseButton.Text = "∨";
            this.DescriptionCollapseButton.UseVisualStyleBackColor = true;
            this.DescriptionCollapseButton.Click += new System.EventHandler(this.DescriptionCollapseButton_Click);
            // 
            // ItemTypeBanner
            // 
            this.ItemTypeBanner.Location = new System.Drawing.Point(202, 6);
            this.ItemTypeBanner.Name = "ItemTypeBanner";
            this.ItemTypeBanner.Size = new System.Drawing.Size(177, 27);
            this.ItemTypeBanner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ItemTypeBanner.TabIndex = 11;
            this.ItemTypeBanner.TabStop = false;
            // 
            // StatsLabel
            // 
            this.StatsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.StatsLabel.AutoSize = true;
            this.StatsLabel.Location = new System.Drawing.Point(4, 66);
            this.StatsLabel.Margin = new System.Windows.Forms.Padding(0);
            this.StatsLabel.MaximumSize = new System.Drawing.Size(0, 23);
            this.StatsLabel.MinimumSize = new System.Drawing.Size(0, 23);
            this.StatsLabel.Name = "StatsLabel";
            this.StatsLabel.Size = new System.Drawing.Size(34, 23);
            this.StatsLabel.TabIndex = 12;
            this.StatsLabel.Text = "Stats:";
            this.StatsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // StatsPanel
            // 
            this.StatsPanel.AutoSize = true;
            this.StatsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ItemInfoTable.SetColumnSpan(this.StatsPanel, 2);
            this.StatsPanel.Location = new System.Drawing.Point(0, 89);
            this.StatsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.StatsPanel.MaximumSize = new System.Drawing.Size(177, 0);
            this.StatsPanel.MinimumSize = new System.Drawing.Size(167, 20);
            this.StatsPanel.Name = "StatsPanel";
            this.StatsPanel.Size = new System.Drawing.Size(167, 20);
            this.StatsPanel.TabIndex = 13;
            // 
            // StatsCollapseButton
            // 
            this.StatsCollapseButton.Location = new System.Drawing.Point(38, 66);
            this.StatsCollapseButton.Margin = new System.Windows.Forms.Padding(0);
            this.StatsCollapseButton.Name = "StatsCollapseButton";
            this.StatsCollapseButton.Size = new System.Drawing.Size(23, 23);
            this.StatsCollapseButton.TabIndex = 14;
            this.StatsCollapseButton.Text = "∨";
            this.StatsCollapseButton.UseVisualStyleBackColor = true;
            this.StatsCollapseButton.Click += new System.EventHandler(this.StatsCollapseButton_Click);
            // 
            // NamePropertyLabel
            // 
            this.NamePropertyLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.NamePropertyLabel.AutoSize = true;
            this.NamePropertyLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NamePropertyLabel.Location = new System.Drawing.Point(0, 0);
            this.NamePropertyLabel.Margin = new System.Windows.Forms.Padding(0);
            this.NamePropertyLabel.MinimumSize = new System.Drawing.Size(0, 23);
            this.NamePropertyLabel.Name = "NamePropertyLabel";
            this.NamePropertyLabel.Size = new System.Drawing.Size(38, 23);
            this.NamePropertyLabel.TabIndex = 5;
            this.NamePropertyLabel.Text = "Name:";
            this.NamePropertyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ItemInfoTable
            // 
            this.ItemInfoTable.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ItemInfoTable.AutoScroll = true;
            this.ItemInfoTable.AutoSize = true;
            this.ItemInfoTable.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ItemInfoTable.ColumnCount = 2;
            this.ItemInfoTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ItemInfoTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ItemInfoTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ItemInfoTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ItemInfoTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ItemInfoTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ItemInfoTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ItemInfoTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ItemInfoTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ItemInfoTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ItemInfoTable.Controls.Add(this.StatsPanel, 1, 4);
            this.ItemInfoTable.Controls.Add(this.StatsCollapseButton, 1, 3);
            this.ItemInfoTable.Controls.Add(this.DescriptionPropertyLabel, 0, 1);
            this.ItemInfoTable.Controls.Add(this.StatsLabel, 0, 3);
            this.ItemInfoTable.Controls.Add(this.DescriptionCollapseButton, 1, 1);
            this.ItemInfoTable.Controls.Add(this.NameTextBox, 1, 0);
            this.ItemInfoTable.Controls.Add(this.NamePropertyLabel, 0, 0);
            this.ItemInfoTable.Controls.Add(this.DescriptionPanel, 0, 2);
            this.ItemInfoTable.Location = new System.Drawing.Point(202, 39);
            this.ItemInfoTable.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.ItemInfoTable.MaximumSize = new System.Drawing.Size(187, 277);
            this.ItemInfoTable.MinimumSize = new System.Drawing.Size(187, 109);
            this.ItemInfoTable.Name = "ItemInfoTable";
            this.ItemInfoTable.RowCount = 1;
            this.ItemInfoTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ItemInfoTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ItemInfoTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ItemInfoTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ItemInfoTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ItemInfoTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ItemInfoTable.Size = new System.Drawing.Size(187, 109);
            this.ItemInfoTable.TabIndex = 15;
            // 
            // DescriptionPanel
            // 
            this.DescriptionPanel.AutoSize = true;
            this.DescriptionPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ItemInfoTable.SetColumnSpan(this.DescriptionPanel, 2);
            this.DescriptionPanel.Location = new System.Drawing.Point(0, 46);
            this.DescriptionPanel.Margin = new System.Windows.Forms.Padding(0);
            this.DescriptionPanel.MaximumSize = new System.Drawing.Size(177, 0);
            this.DescriptionPanel.MinimumSize = new System.Drawing.Size(167, 20);
            this.DescriptionPanel.Name = "DescriptionPanel";
            this.DescriptionPanel.Size = new System.Drawing.Size(167, 20);
            this.DescriptionPanel.TabIndex = 10;
            // 
            // DeviceButtonsPanel
            // 
            this.DeviceButtonsPanel.Location = new System.Drawing.Point(6, 6);
            this.DeviceButtonsPanel.MaximumSize = new System.Drawing.Size(190, 57);
            this.DeviceButtonsPanel.MinimumSize = new System.Drawing.Size(190, 57);
            this.DeviceButtonsPanel.Name = "DeviceButtonsPanel";
            this.DeviceButtonsPanel.Size = new System.Drawing.Size(190, 57);
            this.DeviceButtonsPanel.TabIndex = 16;
            // 
            // ItemView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.DeviceButtonsPanel);
            this.Controls.Add(this.ItemInfoTable);
            this.Controls.Add(this.ItemTypeBanner);
            this.Controls.Add(this.PictureBox);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.MaximumSize = new System.Drawing.Size(390, 322);
            this.MinimumSize = new System.Drawing.Size(385, 322);
            this.Name = "ItemView";
            this.Padding = new System.Windows.Forms.Padding(3);
            this.Size = new System.Drawing.Size(388, 320);
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ItemTypeBanner)).EndInit();
            this.ItemInfoTable.ResumeLayout(false);
            this.ItemInfoTable.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PictureBox;
        private System.Windows.Forms.TextBox NameTextBox;
        private System.Windows.Forms.Label DescriptionPropertyLabel;
        private System.Windows.Forms.Button DescriptionCollapseButton;
        private System.Windows.Forms.PictureBox ItemTypeBanner;
        private System.Windows.Forms.Label StatsLabel;
        private System.Windows.Forms.Panel StatsPanel;
        private System.Windows.Forms.Button StatsCollapseButton;
        private System.Windows.Forms.Label NamePropertyLabel;
        private System.Windows.Forms.TableLayoutPanel ItemInfoTable;
        private System.Windows.Forms.Panel DescriptionPanel;
        private System.Windows.Forms.Panel DeviceButtonsPanel;
    }
}
