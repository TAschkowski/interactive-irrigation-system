namespace Desktop_App
{
    partial class MainScreen
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ItemList = new System.Windows.Forms.ListView();
            this.AddItemButton = new System.Windows.Forms.Button();
            this.OpenSettingsButton = new System.Windows.Forms.Button();
            this.StatusBar = new System.Windows.Forms.StatusStrip();
            this.StatusBarLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.ItemViewPanel = new System.Windows.Forms.Panel();
            this.ItemControlPanel = new System.Windows.Forms.Panel();
            this.FilterComboBox = new System.Windows.Forms.ComboBox();
            this.FilterLabel = new System.Windows.Forms.Label();
            this.DataUpdateButton = new System.Windows.Forms.Button();
            this.ToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SystemInfoPanel = new Desktop_App.GUI.ItemControls.SystemView();
            this.StatusBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // ItemList
            // 
            this.ItemList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ItemList.HideSelection = false;
            this.ItemList.Location = new System.Drawing.Point(12, 108);
            this.ItemList.Name = "ItemList";
            this.ItemList.Size = new System.Drawing.Size(237, 283);
            this.ItemList.TabIndex = 1;
            this.ItemList.UseCompatibleStateImageBehavior = false;
            this.ItemList.View = System.Windows.Forms.View.Details;
            this.ItemList.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.ItemList_ItemSelectionChanged);
            this.ItemList.DoubleClick += new System.EventHandler(this.ItemList_DoubleClick);
            // 
            // AddItemButton
            // 
            this.AddItemButton.BackgroundImage = global::Desktop_App.Properties.Resources.add_item_button;
            this.AddItemButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.AddItemButton.Location = new System.Drawing.Point(12, 72);
            this.AddItemButton.Name = "AddItemButton";
            this.AddItemButton.Size = new System.Drawing.Size(30, 30);
            this.AddItemButton.TabIndex = 3;
            this.ToolTip.SetToolTip(this.AddItemButton, "Add new Item");
            this.AddItemButton.UseVisualStyleBackColor = true;
            this.AddItemButton.Click += new System.EventHandler(this.AddItemButton_Click);
            // 
            // OpenSettingsButton
            // 
            this.OpenSettingsButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.OpenSettingsButton.BackgroundImage = global::Desktop_App.Properties.Resources.settings_button;
            this.OpenSettingsButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.OpenSettingsButton.Location = new System.Drawing.Point(586, 12);
            this.OpenSettingsButton.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.OpenSettingsButton.Name = "OpenSettingsButton";
            this.OpenSettingsButton.Size = new System.Drawing.Size(54, 54);
            this.OpenSettingsButton.TabIndex = 6;
            this.OpenSettingsButton.UseVisualStyleBackColor = true;
            this.OpenSettingsButton.Click += new System.EventHandler(this.OpenSettingsButton_Click);
            // 
            // StatusBar
            // 
            this.StatusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.StatusBarLabel});
            this.StatusBar.Location = new System.Drawing.Point(0, 394);
            this.StatusBar.Name = "StatusBar";
            this.StatusBar.Size = new System.Drawing.Size(651, 22);
            this.StatusBar.TabIndex = 7;
            this.StatusBar.Text = "StatusBar";
            // 
            // StatusBarLabel
            // 
            this.StatusBarLabel.Name = "StatusBarLabel";
            this.StatusBarLabel.Size = new System.Drawing.Size(88, 17);
            this.StatusBarLabel.Text = "Program Status";
            // 
            // ItemViewPanel
            // 
            this.ItemViewPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ItemViewPanel.AutoSize = true;
            this.ItemViewPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ItemViewPanel.Location = new System.Drawing.Point(255, 72);
            this.ItemViewPanel.Margin = new System.Windows.Forms.Padding(0);
            this.ItemViewPanel.MinimumSize = new System.Drawing.Size(385, 319);
            this.ItemViewPanel.Name = "ItemViewPanel";
            this.ItemViewPanel.Size = new System.Drawing.Size(385, 319);
            this.ItemViewPanel.TabIndex = 9;
            // 
            // ItemControlPanel
            // 
            this.ItemControlPanel.AutoSize = true;
            this.ItemControlPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ItemControlPanel.Location = new System.Drawing.Point(12, 12);
            this.ItemControlPanel.Margin = new System.Windows.Forms.Padding(0);
            this.ItemControlPanel.MinimumSize = new System.Drawing.Size(237, 54);
            this.ItemControlPanel.Name = "ItemControlPanel";
            this.ItemControlPanel.Size = new System.Drawing.Size(237, 54);
            this.ItemControlPanel.TabIndex = 2;
            // 
            // FilterComboBox
            // 
            this.FilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.FilterComboBox.FormattingEnabled = true;
            this.FilterComboBox.Location = new System.Drawing.Point(86, 78);
            this.FilterComboBox.Name = "FilterComboBox";
            this.FilterComboBox.Size = new System.Drawing.Size(75, 21);
            this.FilterComboBox.TabIndex = 4;
            this.FilterComboBox.Visible = false;
            this.FilterComboBox.SelectedIndexChanged += new System.EventHandler(this.FilterComboBox_SelectedIndexChanged);
            // 
            // FilterLabel
            // 
            this.FilterLabel.AutoSize = true;
            this.FilterLabel.Location = new System.Drawing.Point(48, 81);
            this.FilterLabel.Name = "FilterLabel";
            this.FilterLabel.Size = new System.Drawing.Size(32, 13);
            this.FilterLabel.TabIndex = 11;
            this.FilterLabel.Text = "Filter:";
            this.FilterLabel.Visible = false;
            // 
            // DataUpdateButton
            // 
            this.DataUpdateButton.BackgroundImage = global::Desktop_App.Properties.Resources.sync_list_button;
            this.DataUpdateButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.DataUpdateButton.Location = new System.Drawing.Point(219, 72);
            this.DataUpdateButton.Name = "DataUpdateButton";
            this.DataUpdateButton.Size = new System.Drawing.Size(30, 30);
            this.DataUpdateButton.TabIndex = 5;
            this.ToolTip.SetToolTip(this.DataUpdateButton, "Upload Changes");
            this.DataUpdateButton.UseVisualStyleBackColor = true;
            this.DataUpdateButton.Click += new System.EventHandler(this.DataUpdateButton_Click);
            // 
            // SystemInfoPanel
            // 
            this.SystemInfoPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SystemInfoPanel.Location = new System.Drawing.Point(255, 12);
            this.SystemInfoPanel.MaximumSize = new System.Drawing.Size(321, 54);
            this.SystemInfoPanel.MinimumSize = new System.Drawing.Size(248, 54);
            this.SystemInfoPanel.Name = "SystemInfoPanel";
            this.SystemInfoPanel.Size = new System.Drawing.Size(321, 54);
            this.SystemInfoPanel.TabIndex = 0;
            // 
            // MainScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(651, 416);
            this.Controls.Add(this.SystemInfoPanel);
            this.Controls.Add(this.DataUpdateButton);
            this.Controls.Add(this.FilterLabel);
            this.Controls.Add(this.FilterComboBox);
            this.Controls.Add(this.ItemControlPanel);
            this.Controls.Add(this.AddItemButton);
            this.Controls.Add(this.ItemViewPanel);
            this.Controls.Add(this.StatusBar);
            this.Controls.Add(this.OpenSettingsButton);
            this.Controls.Add(this.ItemList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainScreen";
            this.Text = "Planties: Interactive Bothering System";
            this.StatusBar.ResumeLayout(false);
            this.StatusBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView ItemList;
        private System.Windows.Forms.Button AddItemButton;
        private System.Windows.Forms.Button OpenSettingsButton;
        private System.Windows.Forms.StatusStrip StatusBar;
        private System.Windows.Forms.ToolStripStatusLabel StatusBarLabel;
        private System.Windows.Forms.Panel ItemViewPanel;
        private System.Windows.Forms.Panel ItemControlPanel;
        private System.Windows.Forms.ComboBox FilterComboBox;
        private System.Windows.Forms.Label FilterLabel;
        private System.Windows.Forms.Button DataUpdateButton;
        private GUI.ItemControls.SystemView SystemInfoPanel;
        private System.Windows.Forms.ToolTip ToolTip;
    }
}

