namespace Desktop_App.GUI.AttributeControls
{
    partial class PlantsControl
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
            this.MinMoistureLabel = new System.Windows.Forms.Label();
            this.MinTemperatureLabel = new System.Windows.Forms.Label();
            this.MinLightingLabel = new System.Windows.Forms.Label();
            this.MoistureCheckBox = new System.Windows.Forms.CheckBox();
            this.TemperatureCheckBox = new System.Windows.Forms.CheckBox();
            this.LightingCheckBox = new System.Windows.Forms.CheckBox();
            this.PlantAttributesLabel = new System.Windows.Forms.Label();
            this.MinMoistureBox = new System.Windows.Forms.TextBox();
            this.MinTemperatureBox = new System.Windows.Forms.TextBox();
            this.MinLightingBox = new System.Windows.Forms.TextBox();
            this.MaxMoistureLabel = new System.Windows.Forms.Label();
            this.MaxTemperatureLabel = new System.Windows.Forms.Label();
            this.MaxLightingLabel = new System.Windows.Forms.Label();
            this.MaxMoistureBox = new System.Windows.Forms.TextBox();
            this.MaxTemperatureBox = new System.Windows.Forms.TextBox();
            this.MaxLightingBox = new System.Windows.Forms.TextBox();
            this.MoistureSensorPortLabel = new System.Windows.Forms.Label();
            this.TemperatureSensorPortLabel = new System.Windows.Forms.Label();
            this.LightingSensorPortLabel = new System.Windows.Forms.Label();
            this.LightingActorPortLabel = new System.Windows.Forms.Label();
            this.TemperatureActorPortLabel = new System.Windows.Forms.Label();
            this.MoistureActorPortLabel = new System.Windows.Forms.Label();
            this.SensorMoistureComboBox = new System.Windows.Forms.ComboBox();
            this.SensorTemperatureComboBox = new System.Windows.Forms.ComboBox();
            this.SensorLightingComboBox = new System.Windows.Forms.ComboBox();
            this.ActorLightingComboBox = new System.Windows.Forms.ComboBox();
            this.ActorTemperatureComboBox = new System.Windows.Forms.ComboBox();
            this.ActorMoistureComboBox = new System.Windows.Forms.ComboBox();
            this.PlantsControlToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // MinMoistureLabel
            // 
            this.MinMoistureLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MinMoistureLabel.Location = new System.Drawing.Point(106, 29);
            this.MinMoistureLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.MinMoistureLabel.Name = "MinMoistureLabel";
            this.MinMoistureLabel.Size = new System.Drawing.Size(26, 21);
            this.MinMoistureLabel.TabIndex = 100;
            this.MinMoistureLabel.Text = "min:";
            // 
            // MinTemperatureLabel
            // 
            this.MinTemperatureLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MinTemperatureLabel.Location = new System.Drawing.Point(106, 56);
            this.MinTemperatureLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.MinTemperatureLabel.Name = "MinTemperatureLabel";
            this.MinTemperatureLabel.Size = new System.Drawing.Size(26, 21);
            this.MinTemperatureLabel.TabIndex = 100;
            this.MinTemperatureLabel.Text = "min:";
            // 
            // MinLightingLabel
            // 
            this.MinLightingLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MinLightingLabel.Location = new System.Drawing.Point(106, 83);
            this.MinLightingLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.MinLightingLabel.Name = "MinLightingLabel";
            this.MinLightingLabel.Size = new System.Drawing.Size(26, 21);
            this.MinLightingLabel.TabIndex = 100;
            this.MinLightingLabel.Text = "min:";
            // 
            // MoistureCheckBox
            // 
            this.MoistureCheckBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MoistureCheckBox.Location = new System.Drawing.Point(7, 26);
            this.MoistureCheckBox.MinimumSize = new System.Drawing.Size(0, 21);
            this.MoistureCheckBox.Name = "MoistureCheckBox";
            this.MoistureCheckBox.Size = new System.Drawing.Size(66, 21);
            this.MoistureCheckBox.TabIndex = 1;
            this.MoistureCheckBox.Text = "Moisture";
            this.MoistureCheckBox.UseVisualStyleBackColor = true;
            this.MoistureCheckBox.CheckedChanged += new System.EventHandler(this.MoistureCheckBox_CheckedChanged);
            // 
            // TemperatureCheckBox
            // 
            this.TemperatureCheckBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TemperatureCheckBox.Location = new System.Drawing.Point(7, 53);
            this.TemperatureCheckBox.MinimumSize = new System.Drawing.Size(0, 21);
            this.TemperatureCheckBox.Name = "TemperatureCheckBox";
            this.TemperatureCheckBox.Size = new System.Drawing.Size(86, 21);
            this.TemperatureCheckBox.TabIndex = 6;
            this.TemperatureCheckBox.Text = "Temperature";
            this.TemperatureCheckBox.UseVisualStyleBackColor = true;
            this.TemperatureCheckBox.CheckedChanged += new System.EventHandler(this.TemperatureCheckBox_CheckedChanged);
            // 
            // LightingCheckBox
            // 
            this.LightingCheckBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LightingCheckBox.Location = new System.Drawing.Point(7, 80);
            this.LightingCheckBox.MinimumSize = new System.Drawing.Size(0, 21);
            this.LightingCheckBox.Name = "LightingCheckBox";
            this.LightingCheckBox.Size = new System.Drawing.Size(63, 21);
            this.LightingCheckBox.TabIndex = 11;
            this.LightingCheckBox.Text = "Lighting";
            this.LightingCheckBox.UseVisualStyleBackColor = true;
            this.LightingCheckBox.CheckedChanged += new System.EventHandler(this.LightingCheckBox_CheckedChanged);
            // 
            // PlantAttributesLabel
            // 
            this.PlantAttributesLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.PlantAttributesLabel.AutoSize = true;
            this.PlantAttributesLabel.Location = new System.Drawing.Point(210, 5);
            this.PlantAttributesLabel.Name = "PlantAttributesLabel";
            this.PlantAttributesLabel.Size = new System.Drawing.Size(84, 13);
            this.PlantAttributesLabel.TabIndex = 0;
            this.PlantAttributesLabel.Text = "Set up attributes";
            // 
            // MinMoistureBox
            // 
            this.MinMoistureBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MinMoistureBox.Location = new System.Drawing.Point(138, 26);
            this.MinMoistureBox.Name = "MinMoistureBox";
            this.MinMoistureBox.Size = new System.Drawing.Size(34, 20);
            this.MinMoistureBox.TabIndex = 2;
            this.MinMoistureBox.Text = "0";
            this.PlantsControlToolTip.SetToolTip(this.MinMoistureBox, "Should be smaller than max value");
            this.MinMoistureBox.Visible = false;
            // 
            // MinTemperatureBox
            // 
            this.MinTemperatureBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MinTemperatureBox.Location = new System.Drawing.Point(138, 53);
            this.MinTemperatureBox.Name = "MinTemperatureBox";
            this.MinTemperatureBox.Size = new System.Drawing.Size(34, 20);
            this.MinTemperatureBox.TabIndex = 7;
            this.MinTemperatureBox.Text = "0";
            this.PlantsControlToolTip.SetToolTip(this.MinTemperatureBox, "Should be smaller than max value");
            this.MinTemperatureBox.Visible = false;
            // 
            // MinLightingBox
            // 
            this.MinLightingBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MinLightingBox.Location = new System.Drawing.Point(138, 80);
            this.MinLightingBox.Name = "MinLightingBox";
            this.MinLightingBox.Size = new System.Drawing.Size(34, 20);
            this.MinLightingBox.TabIndex = 12;
            this.MinLightingBox.Text = "0";
            this.PlantsControlToolTip.SetToolTip(this.MinLightingBox, "Should be smaller than max value");
            this.MinLightingBox.Visible = false;
            // 
            // MaxMoistureLabel
            // 
            this.MaxMoistureLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MaxMoistureLabel.Location = new System.Drawing.Point(178, 29);
            this.MaxMoistureLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.MaxMoistureLabel.Name = "MaxMoistureLabel";
            this.MaxMoistureLabel.Size = new System.Drawing.Size(29, 21);
            this.MaxMoistureLabel.TabIndex = 100;
            this.MaxMoistureLabel.Text = "max:";
            // 
            // MaxTemperatureLabel
            // 
            this.MaxTemperatureLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MaxTemperatureLabel.Location = new System.Drawing.Point(178, 56);
            this.MaxTemperatureLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.MaxTemperatureLabel.Name = "MaxTemperatureLabel";
            this.MaxTemperatureLabel.Size = new System.Drawing.Size(29, 21);
            this.MaxTemperatureLabel.TabIndex = 100;
            this.MaxTemperatureLabel.Text = "max:";
            // 
            // MaxLightingLabel
            // 
            this.MaxLightingLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MaxLightingLabel.Location = new System.Drawing.Point(178, 83);
            this.MaxLightingLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.MaxLightingLabel.Name = "MaxLightingLabel";
            this.MaxLightingLabel.Size = new System.Drawing.Size(29, 21);
            this.MaxLightingLabel.TabIndex = 100;
            this.MaxLightingLabel.Text = "max:";
            // 
            // MaxMoistureBox
            // 
            this.MaxMoistureBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MaxMoistureBox.Location = new System.Drawing.Point(213, 26);
            this.MaxMoistureBox.Name = "MaxMoistureBox";
            this.MaxMoistureBox.Size = new System.Drawing.Size(35, 20);
            this.MaxMoistureBox.TabIndex = 3;
            this.MaxMoistureBox.Text = "0";
            this.PlantsControlToolTip.SetToolTip(this.MaxMoistureBox, "Should be greater than min value ¯\\_(ಠ_ಠ)_/¯");
            this.MaxMoistureBox.Visible = false;
            // 
            // MaxTemperatureBox
            // 
            this.MaxTemperatureBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MaxTemperatureBox.Location = new System.Drawing.Point(213, 53);
            this.MaxTemperatureBox.Name = "MaxTemperatureBox";
            this.MaxTemperatureBox.Size = new System.Drawing.Size(35, 20);
            this.MaxTemperatureBox.TabIndex = 8;
            this.MaxTemperatureBox.Text = "0";
            this.PlantsControlToolTip.SetToolTip(this.MaxTemperatureBox, "Should be greater than min value ¯\\_(ಠ_ಠ)_/¯");
            this.MaxTemperatureBox.Visible = false;
            // 
            // MaxLightingBox
            // 
            this.MaxLightingBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MaxLightingBox.Location = new System.Drawing.Point(213, 80);
            this.MaxLightingBox.Name = "MaxLightingBox";
            this.MaxLightingBox.Size = new System.Drawing.Size(35, 20);
            this.MaxLightingBox.TabIndex = 13;
            this.MaxLightingBox.Text = "0";
            this.PlantsControlToolTip.SetToolTip(this.MaxLightingBox, "Should be greater than min value ¯\\_(ಠ_ಠ)_/¯");
            this.MaxLightingBox.Visible = false;
            // 
            // MoistureSensorPortLabel
            // 
            this.MoistureSensorPortLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MoistureSensorPortLabel.Location = new System.Drawing.Point(254, 25);
            this.MoistureSensorPortLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.MoistureSensorPortLabel.Name = "MoistureSensorPortLabel";
            this.MoistureSensorPortLabel.Size = new System.Drawing.Size(43, 21);
            this.MoistureSensorPortLabel.TabIndex = 100;
            this.MoistureSensorPortLabel.Text = "Sensor:";
            this.MoistureSensorPortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TemperatureSensorPortLabel
            // 
            this.TemperatureSensorPortLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TemperatureSensorPortLabel.Location = new System.Drawing.Point(254, 56);
            this.TemperatureSensorPortLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.TemperatureSensorPortLabel.Name = "TemperatureSensorPortLabel";
            this.TemperatureSensorPortLabel.Size = new System.Drawing.Size(43, 21);
            this.TemperatureSensorPortLabel.TabIndex = 100;
            this.TemperatureSensorPortLabel.Text = "Sensor:";
            // 
            // LightingSensorPortLabel
            // 
            this.LightingSensorPortLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LightingSensorPortLabel.Location = new System.Drawing.Point(254, 79);
            this.LightingSensorPortLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.LightingSensorPortLabel.Name = "LightingSensorPortLabel";
            this.LightingSensorPortLabel.Size = new System.Drawing.Size(43, 21);
            this.LightingSensorPortLabel.TabIndex = 100;
            this.LightingSensorPortLabel.Text = "Sensor:";
            this.LightingSensorPortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LightingActorPortLabel
            // 
            this.LightingActorPortLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LightingActorPortLabel.Location = new System.Drawing.Point(389, 79);
            this.LightingActorPortLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.LightingActorPortLabel.Name = "LightingActorPortLabel";
            this.LightingActorPortLabel.Size = new System.Drawing.Size(35, 21);
            this.LightingActorPortLabel.TabIndex = 100;
            this.LightingActorPortLabel.Text = "Actor:";
            this.LightingActorPortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TemperatureActorPortLabel
            // 
            this.TemperatureActorPortLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TemperatureActorPortLabel.Location = new System.Drawing.Point(389, 56);
            this.TemperatureActorPortLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.TemperatureActorPortLabel.Name = "TemperatureActorPortLabel";
            this.TemperatureActorPortLabel.Size = new System.Drawing.Size(35, 21);
            this.TemperatureActorPortLabel.TabIndex = 100;
            this.TemperatureActorPortLabel.Text = "Actor:";
            // 
            // MoistureActorPortLabel
            // 
            this.MoistureActorPortLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MoistureActorPortLabel.Location = new System.Drawing.Point(389, 25);
            this.MoistureActorPortLabel.MinimumSize = new System.Drawing.Size(0, 21);
            this.MoistureActorPortLabel.Name = "MoistureActorPortLabel";
            this.MoistureActorPortLabel.Size = new System.Drawing.Size(35, 21);
            this.MoistureActorPortLabel.TabIndex = 100;
            this.MoistureActorPortLabel.Text = "Actor:";
            this.MoistureActorPortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SensorMoistureComboBox
            // 
            this.SensorMoistureComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.SensorMoistureComboBox.DisplayMember = "Name";
            this.SensorMoistureComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SensorMoistureComboBox.FormattingEnabled = true;
            this.SensorMoistureComboBox.Location = new System.Drawing.Point(303, 25);
            this.SensorMoistureComboBox.Name = "SensorMoistureComboBox";
            this.SensorMoistureComboBox.Size = new System.Drawing.Size(80, 21);
            this.SensorMoistureComboBox.TabIndex = 4;
            this.PlantsControlToolTip.SetToolTip(this.SensorMoistureComboBox, "Make sure you\'ve created a sensor first");
            this.SensorMoistureComboBox.Visible = false;
            // 
            // SensorTemperatureComboBox
            // 
            this.SensorTemperatureComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.SensorTemperatureComboBox.DisplayMember = "Name";
            this.SensorTemperatureComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SensorTemperatureComboBox.FormattingEnabled = true;
            this.SensorTemperatureComboBox.Location = new System.Drawing.Point(303, 53);
            this.SensorTemperatureComboBox.Name = "SensorTemperatureComboBox";
            this.SensorTemperatureComboBox.Size = new System.Drawing.Size(80, 21);
            this.SensorTemperatureComboBox.TabIndex = 9;
            this.PlantsControlToolTip.SetToolTip(this.SensorTemperatureComboBox, "Make sure you\'ve created a sensor first");
            this.SensorTemperatureComboBox.Visible = false;
            // 
            // SensorLightingComboBox
            // 
            this.SensorLightingComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.SensorLightingComboBox.DisplayMember = "Name";
            this.SensorLightingComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SensorLightingComboBox.FormattingEnabled = true;
            this.SensorLightingComboBox.Location = new System.Drawing.Point(303, 80);
            this.SensorLightingComboBox.Name = "SensorLightingComboBox";
            this.SensorLightingComboBox.Size = new System.Drawing.Size(80, 21);
            this.SensorLightingComboBox.TabIndex = 14;
            this.PlantsControlToolTip.SetToolTip(this.SensorLightingComboBox, "Make sure you\'ve created a sensor first");
            this.SensorLightingComboBox.Visible = false;
            // 
            // ActorLightingComboBox
            // 
            this.ActorLightingComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ActorLightingComboBox.DisplayMember = "Name";
            this.ActorLightingComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ActorLightingComboBox.FormattingEnabled = true;
            this.ActorLightingComboBox.Location = new System.Drawing.Point(430, 80);
            this.ActorLightingComboBox.Name = "ActorLightingComboBox";
            this.ActorLightingComboBox.Size = new System.Drawing.Size(80, 21);
            this.ActorLightingComboBox.TabIndex = 15;
            this.PlantsControlToolTip.SetToolTip(this.ActorLightingComboBox, "...and actor as well ಠ_ಠ");
            this.ActorLightingComboBox.Visible = false;
            // 
            // ActorTemperatureComboBox
            // 
            this.ActorTemperatureComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ActorTemperatureComboBox.DisplayMember = "Name";
            this.ActorTemperatureComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ActorTemperatureComboBox.FormattingEnabled = true;
            this.ActorTemperatureComboBox.Location = new System.Drawing.Point(430, 53);
            this.ActorTemperatureComboBox.Name = "ActorTemperatureComboBox";
            this.ActorTemperatureComboBox.Size = new System.Drawing.Size(80, 21);
            this.ActorTemperatureComboBox.TabIndex = 10;
            this.PlantsControlToolTip.SetToolTip(this.ActorTemperatureComboBox, "...and actor as well ಠ_ಠ");
            this.ActorTemperatureComboBox.Visible = false;
            // 
            // ActorMoistureComboBox
            // 
            this.ActorMoistureComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ActorMoistureComboBox.DisplayMember = "Name";
            this.ActorMoistureComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ActorMoistureComboBox.FormattingEnabled = true;
            this.ActorMoistureComboBox.Location = new System.Drawing.Point(430, 26);
            this.ActorMoistureComboBox.Name = "ActorMoistureComboBox";
            this.ActorMoistureComboBox.Size = new System.Drawing.Size(80, 21);
            this.ActorMoistureComboBox.TabIndex = 5;
            this.PlantsControlToolTip.SetToolTip(this.ActorMoistureComboBox, "...and actor as well ಠ_ಠ");
            this.ActorMoistureComboBox.Visible = false;
            // 
            // PlantsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.ActorLightingComboBox);
            this.Controls.Add(this.ActorTemperatureComboBox);
            this.Controls.Add(this.ActorMoistureComboBox);
            this.Controls.Add(this.SensorLightingComboBox);
            this.Controls.Add(this.SensorTemperatureComboBox);
            this.Controls.Add(this.SensorMoistureComboBox);
            this.Controls.Add(this.LightingActorPortLabel);
            this.Controls.Add(this.TemperatureActorPortLabel);
            this.Controls.Add(this.MoistureActorPortLabel);
            this.Controls.Add(this.LightingSensorPortLabel);
            this.Controls.Add(this.TemperatureSensorPortLabel);
            this.Controls.Add(this.MoistureSensorPortLabel);
            this.Controls.Add(this.MaxLightingBox);
            this.Controls.Add(this.MaxTemperatureBox);
            this.Controls.Add(this.MaxMoistureBox);
            this.Controls.Add(this.MaxLightingLabel);
            this.Controls.Add(this.MaxTemperatureLabel);
            this.Controls.Add(this.MaxMoistureLabel);
            this.Controls.Add(this.MinLightingBox);
            this.Controls.Add(this.MinTemperatureBox);
            this.Controls.Add(this.MinMoistureBox);
            this.Controls.Add(this.PlantAttributesLabel);
            this.Controls.Add(this.LightingCheckBox);
            this.Controls.Add(this.TemperatureCheckBox);
            this.Controls.Add(this.MoistureCheckBox);
            this.Controls.Add(this.MinLightingLabel);
            this.Controls.Add(this.MinTemperatureLabel);
            this.Controls.Add(this.MinMoistureLabel);
            this.Name = "PlantsControl";
            this.Size = new System.Drawing.Size(517, 104);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label MinMoistureLabel;
        private System.Windows.Forms.Label MinTemperatureLabel;
        private System.Windows.Forms.Label MinLightingLabel;
        private System.Windows.Forms.CheckBox MoistureCheckBox;
        private System.Windows.Forms.CheckBox TemperatureCheckBox;
        private System.Windows.Forms.CheckBox LightingCheckBox;
        private System.Windows.Forms.Label PlantAttributesLabel;
        private System.Windows.Forms.TextBox MinMoistureBox;
        private System.Windows.Forms.TextBox MinTemperatureBox;
        private System.Windows.Forms.TextBox MinLightingBox;
        private System.Windows.Forms.Label MaxMoistureLabel;
        private System.Windows.Forms.Label MaxTemperatureLabel;
        private System.Windows.Forms.Label MaxLightingLabel;
        private System.Windows.Forms.TextBox MaxMoistureBox;
        private System.Windows.Forms.TextBox MaxTemperatureBox;
        private System.Windows.Forms.TextBox MaxLightingBox;
        private System.Windows.Forms.Label MoistureSensorPortLabel;
        private System.Windows.Forms.Label TemperatureSensorPortLabel;
        private System.Windows.Forms.Label LightingSensorPortLabel;
        private System.Windows.Forms.Label LightingActorPortLabel;
        private System.Windows.Forms.Label TemperatureActorPortLabel;
        private System.Windows.Forms.Label MoistureActorPortLabel;
        private System.Windows.Forms.ComboBox SensorMoistureComboBox;
        private System.Windows.Forms.ComboBox SensorTemperatureComboBox;
        private System.Windows.Forms.ComboBox SensorLightingComboBox;
        private System.Windows.Forms.ComboBox ActorLightingComboBox;
        private System.Windows.Forms.ComboBox ActorTemperatureComboBox;
        private System.Windows.Forms.ComboBox ActorMoistureComboBox;
        private System.Windows.Forms.ToolTip PlantsControlToolTip;
    }
}
