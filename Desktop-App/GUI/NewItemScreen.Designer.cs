namespace Desktop_App.GUI
{
    partial class NewItemScreen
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
            this.components = new System.ComponentModel.Container();
            this.ItemConfirmButton = new System.Windows.Forms.Button();
            this.ItemNameBox = new System.Windows.Forms.TextBox();
            this.ItemNameLabel = new System.Windows.Forms.Label();
            this.ItemTypeLabel = new System.Windows.Forms.Label();
            this.PlantTypeButton = new System.Windows.Forms.Button();
            this.ActorTypeButton = new System.Windows.Forms.Button();
            this.SensorTypeButton = new System.Windows.Forms.Button();
            this.ItemNotesLabel = new System.Windows.Forms.Label();
            this.ItemDescriptionBox = new System.Windows.Forms.RichTextBox();
            this.AttributesPanel = new System.Windows.Forms.Panel();
            this.NewItemScreenToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // ItemConfirmButton
            // 
            this.ItemConfirmButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ItemConfirmButton.BackgroundImage = global::Desktop_App.Properties.Resources.confirm_button;
            this.ItemConfirmButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ItemConfirmButton.Location = new System.Drawing.Point(175, 174);
            this.ItemConfirmButton.Name = "ItemConfirmButton";
            this.ItemConfirmButton.Size = new System.Drawing.Size(30, 30);
            this.ItemConfirmButton.TabIndex = 0;
            this.ItemConfirmButton.Click += new System.EventHandler(this.ItemConfirmButton_Click);
            // 
            // ItemNameBox
            // 
            this.ItemNameBox.Location = new System.Drawing.Point(53, 31);
            this.ItemNameBox.MaxLength = 20;
            this.ItemNameBox.Name = "ItemNameBox";
            this.ItemNameBox.Size = new System.Drawing.Size(114, 20);
            this.ItemNameBox.TabIndex = 2;
            // 
            // ItemNameLabel
            // 
            this.ItemNameLabel.AutoSize = true;
            this.ItemNameLabel.Location = new System.Drawing.Point(9, 34);
            this.ItemNameLabel.Name = "ItemNameLabel";
            this.ItemNameLabel.Size = new System.Drawing.Size(38, 13);
            this.ItemNameLabel.TabIndex = 3;
            this.ItemNameLabel.Text = "Name:";
            // 
            // ItemTypeLabel
            // 
            this.ItemTypeLabel.AutoSize = true;
            this.ItemTypeLabel.Location = new System.Drawing.Point(13, 71);
            this.ItemTypeLabel.Name = "ItemTypeLabel";
            this.ItemTypeLabel.Size = new System.Drawing.Size(34, 13);
            this.ItemTypeLabel.TabIndex = 4;
            this.ItemTypeLabel.Text = "Type:";
            // 
            // PlantTypeButton
            // 
            this.PlantTypeButton.BackgroundImage = global::Desktop_App.Properties.Resources.plant_icon;
            this.PlantTypeButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PlantTypeButton.Location = new System.Drawing.Point(53, 57);
            this.PlantTypeButton.Name = "PlantTypeButton";
            this.PlantTypeButton.Size = new System.Drawing.Size(40, 40);
            this.PlantTypeButton.TabIndex = 5;
            this.NewItemScreenToolTip.SetToolTip(this.PlantTypeButton, "Add your plant");
            this.PlantTypeButton.UseVisualStyleBackColor = true;
            this.PlantTypeButton.Click += new System.EventHandler(this.PlantTypeButton_Click);
            // 
            // ActorTypeButton
            // 
            this.ActorTypeButton.BackgroundImage = global::Desktop_App.Properties.Resources.actor_icon;
            this.ActorTypeButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ActorTypeButton.Location = new System.Drawing.Point(109, 57);
            this.ActorTypeButton.Name = "ActorTypeButton";
            this.ActorTypeButton.Size = new System.Drawing.Size(40, 40);
            this.ActorTypeButton.TabIndex = 6;
            this.NewItemScreenToolTip.SetToolTip(this.ActorTypeButton, "Add an actor to keep your plants neat");
            this.ActorTypeButton.UseVisualStyleBackColor = true;
            this.ActorTypeButton.Click += new System.EventHandler(this.ActorTypeButton_Click);
            // 
            // SensorTypeButton
            // 
            this.SensorTypeButton.BackgroundImage = global::Desktop_App.Properties.Resources.sensor_icon;
            this.SensorTypeButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.SensorTypeButton.Location = new System.Drawing.Point(165, 57);
            this.SensorTypeButton.Name = "SensorTypeButton";
            this.SensorTypeButton.Size = new System.Drawing.Size(40, 40);
            this.SensorTypeButton.TabIndex = 7;
            this.NewItemScreenToolTip.SetToolTip(this.SensorTypeButton, "Add a sensor to look after your plants");
            this.SensorTypeButton.UseVisualStyleBackColor = true;
            this.SensorTypeButton.Click += new System.EventHandler(this.SensorTypeButton_Click);
            // 
            // ItemNotesLabel
            // 
            this.ItemNotesLabel.AutoSize = true;
            this.ItemNotesLabel.Location = new System.Drawing.Point(9, 103);
            this.ItemNotesLabel.Name = "ItemNotesLabel";
            this.ItemNotesLabel.Size = new System.Drawing.Size(38, 13);
            this.ItemNotesLabel.TabIndex = 8;
            this.ItemNotesLabel.Text = "Notes:";
            // 
            // ItemDescriptionBox
            // 
            this.ItemDescriptionBox.Location = new System.Drawing.Point(53, 103);
            this.ItemDescriptionBox.Name = "ItemDescriptionBox";
            this.ItemDescriptionBox.Size = new System.Drawing.Size(152, 39);
            this.ItemDescriptionBox.TabIndex = 9;
            this.ItemDescriptionBox.Text = "";
            // 
            // AttributesPanel
            // 
            this.AttributesPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AttributesPanel.AutoSize = true;
            this.AttributesPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AttributesPanel.Location = new System.Drawing.Point(12, 148);
            this.AttributesPanel.MinimumSize = new System.Drawing.Size(193, 20);
            this.AttributesPanel.Name = "AttributesPanel";
            this.AttributesPanel.Size = new System.Drawing.Size(193, 20);
            this.AttributesPanel.TabIndex = 10;
            // 
            // NewItemScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(217, 216);
            this.Controls.Add(this.AttributesPanel);
            this.Controls.Add(this.ItemDescriptionBox);
            this.Controls.Add(this.ItemNotesLabel);
            this.Controls.Add(this.SensorTypeButton);
            this.Controls.Add(this.ActorTypeButton);
            this.Controls.Add(this.PlantTypeButton);
            this.Controls.Add(this.ItemTypeLabel);
            this.Controls.Add(this.ItemNameLabel);
            this.Controls.Add(this.ItemNameBox);
            this.Controls.Add(this.ItemConfirmButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(233, 255);
            this.Name = "NewItemScreen";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add new Item";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ItemConfirmButton;
        private System.Windows.Forms.TextBox ItemNameBox;
        private System.Windows.Forms.Label ItemNameLabel;
        private System.Windows.Forms.Label ItemTypeLabel;
        private System.Windows.Forms.Button PlantTypeButton;
        private System.Windows.Forms.Button ActorTypeButton;
        private System.Windows.Forms.Button SensorTypeButton;
        private System.Windows.Forms.Label ItemNotesLabel;
        private System.Windows.Forms.RichTextBox ItemDescriptionBox;
        private System.Windows.Forms.Panel AttributesPanel;
        private System.Windows.Forms.ToolTip NewItemScreenToolTip;
    }
}