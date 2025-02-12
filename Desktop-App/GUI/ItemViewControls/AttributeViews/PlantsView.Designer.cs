namespace Desktop_App.GUI.ItemControls.AttributeViews
{
    partial class PlantsView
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
            this.AttributesTable = new System.Windows.Forms.TableLayoutPanel();
            this.MoistureLabel = new System.Windows.Forms.Label();
            this.MoistureTextBox = new System.Windows.Forms.TextBox();
            this.MoistureRangeLabel = new System.Windows.Forms.Label();
            this.MoistureSensorLabel = new System.Windows.Forms.Label();
            this.MoistureActorLabel = new System.Windows.Forms.Label();
            this.TemperatureRangeLabel = new System.Windows.Forms.Label();
            this.TemperatureSensorLabel = new System.Windows.Forms.Label();
            this.TemperatureActorLabel = new System.Windows.Forms.Label();
            this.LightingRangeLabel = new System.Windows.Forms.Label();
            this.LightingSensorLabel = new System.Windows.Forms.Label();
            this.LightingActorLabel = new System.Windows.Forms.Label();
            this.TemperatureLabel = new System.Windows.Forms.Label();
            this.LightingLabel = new System.Windows.Forms.Label();
            this.TemperatureTextBox = new System.Windows.Forms.TextBox();
            this.LightingTextBox = new System.Windows.Forms.TextBox();
            this.NameTip = new System.Windows.Forms.ToolTip(this.components);
            this.AttributesTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // AttributesTable
            // 
            this.AttributesTable.AutoSize = true;
            this.AttributesTable.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AttributesTable.ColumnCount = 2;
            this.AttributesTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.AttributesTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.AttributesTable.Controls.Add(this.LightingTextBox, 1, 8);
            this.AttributesTable.Controls.Add(this.TemperatureTextBox, 1, 4);
            this.AttributesTable.Controls.Add(this.MoistureActorLabel, 1, 3);
            this.AttributesTable.Controls.Add(this.MoistureLabel, 0, 0);
            this.AttributesTable.Controls.Add(this.MoistureTextBox, 1, 0);
            this.AttributesTable.Controls.Add(this.MoistureRangeLabel, 1, 1);
            this.AttributesTable.Controls.Add(this.MoistureSensorLabel, 1, 2);
            this.AttributesTable.Controls.Add(this.TemperatureRangeLabel, 1, 5);
            this.AttributesTable.Controls.Add(this.TemperatureSensorLabel, 1, 6);
            this.AttributesTable.Controls.Add(this.TemperatureActorLabel, 1, 7);
            this.AttributesTable.Controls.Add(this.LightingRangeLabel, 1, 9);
            this.AttributesTable.Controls.Add(this.LightingSensorLabel, 1, 10);
            this.AttributesTable.Controls.Add(this.LightingActorLabel, 1, 11);
            this.AttributesTable.Controls.Add(this.TemperatureLabel, 0, 4);
            this.AttributesTable.Controls.Add(this.LightingLabel, 0, 8);
            this.AttributesTable.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.AttributesTable.Location = new System.Drawing.Point(0, 0);
            this.AttributesTable.Margin = new System.Windows.Forms.Padding(0);
            this.AttributesTable.MaximumSize = new System.Drawing.Size(160, 0);
            this.AttributesTable.MinimumSize = new System.Drawing.Size(160, 20);
            this.AttributesTable.Name = "AttributesTable";
            this.AttributesTable.RowCount = 12;
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AttributesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.AttributesTable.Size = new System.Drawing.Size(160, 258);
            this.AttributesTable.TabIndex = 0;
            // 
            // MoistureLabel
            // 
            this.MoistureLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.MoistureLabel.AutoSize = true;
            this.MoistureLabel.Location = new System.Drawing.Point(20, 3);
            this.MoistureLabel.Margin = new System.Windows.Forms.Padding(0);
            this.MoistureLabel.MaximumSize = new System.Drawing.Size(0, 20);
            this.MoistureLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.MoistureLabel.Name = "MoistureLabel";
            this.MoistureLabel.Size = new System.Drawing.Size(50, 20);
            this.MoistureLabel.TabIndex = 0;
            this.MoistureLabel.Text = "Moisture:";
            this.MoistureLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MoistureTextBox
            // 
            this.MoistureTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.MoistureTextBox.Location = new System.Drawing.Point(73, 3);
            this.MoistureTextBox.Name = "MoistureTextBox";
            this.MoistureTextBox.ReadOnly = true;
            this.MoistureTextBox.Size = new System.Drawing.Size(85, 20);
            this.MoistureTextBox.TabIndex = 1;
            // 
            // MoistureRangeLabel
            // 
            this.MoistureRangeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.MoistureRangeLabel.AutoSize = true;
            this.MoistureRangeLabel.Location = new System.Drawing.Point(70, 26);
            this.MoistureRangeLabel.Margin = new System.Windows.Forms.Padding(0);
            this.MoistureRangeLabel.MaximumSize = new System.Drawing.Size(0, 20);
            this.MoistureRangeLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.MoistureRangeLabel.Name = "MoistureRangeLabel";
            this.MoistureRangeLabel.Size = new System.Drawing.Size(42, 20);
            this.MoistureRangeLabel.TabIndex = 2;
            this.MoistureRangeLabel.Text = "Range:";
            this.MoistureRangeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MoistureSensorLabel
            // 
            this.MoistureSensorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.MoistureSensorLabel.AutoSize = true;
            this.MoistureSensorLabel.Location = new System.Drawing.Point(70, 46);
            this.MoistureSensorLabel.Margin = new System.Windows.Forms.Padding(0);
            this.MoistureSensorLabel.MaximumSize = new System.Drawing.Size(0, 20);
            this.MoistureSensorLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.MoistureSensorLabel.Name = "MoistureSensorLabel";
            this.MoistureSensorLabel.Size = new System.Drawing.Size(43, 20);
            this.MoistureSensorLabel.TabIndex = 4;
            this.MoistureSensorLabel.Text = "Sensor:";
            this.MoistureSensorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MoistureActorLabel
            // 
            this.MoistureActorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.MoistureActorLabel.AutoSize = true;
            this.MoistureActorLabel.Location = new System.Drawing.Point(70, 66);
            this.MoistureActorLabel.Margin = new System.Windows.Forms.Padding(0);
            this.MoistureActorLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.MoistureActorLabel.Name = "MoistureActorLabel";
            this.MoistureActorLabel.Size = new System.Drawing.Size(35, 20);
            this.MoistureActorLabel.TabIndex = 6;
            this.MoistureActorLabel.Text = "Actor:";
            this.MoistureActorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TemperatureRangeLabel
            // 
            this.TemperatureRangeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.TemperatureRangeLabel.AutoSize = true;
            this.TemperatureRangeLabel.Location = new System.Drawing.Point(70, 112);
            this.TemperatureRangeLabel.Margin = new System.Windows.Forms.Padding(0);
            this.TemperatureRangeLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.TemperatureRangeLabel.Name = "TemperatureRangeLabel";
            this.TemperatureRangeLabel.Size = new System.Drawing.Size(42, 20);
            this.TemperatureRangeLabel.TabIndex = 8;
            this.TemperatureRangeLabel.Text = "Range:";
            this.TemperatureRangeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TemperatureSensorLabel
            // 
            this.TemperatureSensorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.TemperatureSensorLabel.AutoSize = true;
            this.TemperatureSensorLabel.Location = new System.Drawing.Point(70, 132);
            this.TemperatureSensorLabel.Margin = new System.Windows.Forms.Padding(0);
            this.TemperatureSensorLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.TemperatureSensorLabel.Name = "TemperatureSensorLabel";
            this.TemperatureSensorLabel.Size = new System.Drawing.Size(43, 20);
            this.TemperatureSensorLabel.TabIndex = 9;
            this.TemperatureSensorLabel.Text = "Sensor:";
            this.TemperatureSensorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TemperatureActorLabel
            // 
            this.TemperatureActorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.TemperatureActorLabel.AutoSize = true;
            this.TemperatureActorLabel.Location = new System.Drawing.Point(70, 152);
            this.TemperatureActorLabel.Margin = new System.Windows.Forms.Padding(0);
            this.TemperatureActorLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.TemperatureActorLabel.Name = "TemperatureActorLabel";
            this.TemperatureActorLabel.Size = new System.Drawing.Size(35, 20);
            this.TemperatureActorLabel.TabIndex = 10;
            this.TemperatureActorLabel.Text = "Actor:";
            this.TemperatureActorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LightingRangeLabel
            // 
            this.LightingRangeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LightingRangeLabel.AutoSize = true;
            this.LightingRangeLabel.Location = new System.Drawing.Point(70, 198);
            this.LightingRangeLabel.Margin = new System.Windows.Forms.Padding(0);
            this.LightingRangeLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.LightingRangeLabel.Name = "LightingRangeLabel";
            this.LightingRangeLabel.Size = new System.Drawing.Size(42, 20);
            this.LightingRangeLabel.TabIndex = 12;
            this.LightingRangeLabel.Text = "Range:";
            this.LightingRangeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LightingSensorLabel
            // 
            this.LightingSensorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LightingSensorLabel.AutoSize = true;
            this.LightingSensorLabel.Location = new System.Drawing.Point(70, 218);
            this.LightingSensorLabel.Margin = new System.Windows.Forms.Padding(0);
            this.LightingSensorLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.LightingSensorLabel.Name = "LightingSensorLabel";
            this.LightingSensorLabel.Size = new System.Drawing.Size(43, 20);
            this.LightingSensorLabel.TabIndex = 13;
            this.LightingSensorLabel.Text = "Sensor:";
            this.LightingSensorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LightingActorLabel
            // 
            this.LightingActorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LightingActorLabel.AutoSize = true;
            this.LightingActorLabel.Location = new System.Drawing.Point(70, 238);
            this.LightingActorLabel.Margin = new System.Windows.Forms.Padding(0);
            this.LightingActorLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.LightingActorLabel.Name = "LightingActorLabel";
            this.LightingActorLabel.Size = new System.Drawing.Size(35, 20);
            this.LightingActorLabel.TabIndex = 14;
            this.LightingActorLabel.Text = "Actor:";
            this.LightingActorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TemperatureLabel
            // 
            this.TemperatureLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.TemperatureLabel.AutoSize = true;
            this.TemperatureLabel.Location = new System.Drawing.Point(0, 89);
            this.TemperatureLabel.Margin = new System.Windows.Forms.Padding(0);
            this.TemperatureLabel.MaximumSize = new System.Drawing.Size(0, 20);
            this.TemperatureLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.TemperatureLabel.Name = "TemperatureLabel";
            this.TemperatureLabel.Size = new System.Drawing.Size(70, 20);
            this.TemperatureLabel.TabIndex = 15;
            this.TemperatureLabel.Text = "Temperature:";
            this.TemperatureLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LightingLabel
            // 
            this.LightingLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.LightingLabel.AutoSize = true;
            this.LightingLabel.Location = new System.Drawing.Point(23, 175);
            this.LightingLabel.Margin = new System.Windows.Forms.Padding(0);
            this.LightingLabel.MaximumSize = new System.Drawing.Size(0, 20);
            this.LightingLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.LightingLabel.Name = "LightingLabel";
            this.LightingLabel.Size = new System.Drawing.Size(47, 20);
            this.LightingLabel.TabIndex = 16;
            this.LightingLabel.Text = "Lighting:";
            this.LightingLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TemperatureTextBox
            // 
            this.TemperatureTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.TemperatureTextBox.Location = new System.Drawing.Point(73, 89);
            this.TemperatureTextBox.Name = "TemperatureTextBox";
            this.TemperatureTextBox.ReadOnly = true;
            this.TemperatureTextBox.Size = new System.Drawing.Size(85, 20);
            this.TemperatureTextBox.TabIndex = 18;
            // 
            // LightingTextBox
            // 
            this.LightingTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LightingTextBox.Location = new System.Drawing.Point(73, 175);
            this.LightingTextBox.Name = "LightingTextBox";
            this.LightingTextBox.ReadOnly = true;
            this.LightingTextBox.Size = new System.Drawing.Size(85, 20);
            this.LightingTextBox.TabIndex = 22;
            // 
            // PlantsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.AttributesTable);
            this.MinimumSize = new System.Drawing.Size(160, 0);
            this.Name = "PlantsView";
            this.Size = new System.Drawing.Size(160, 258);
            this.AttributesTable.ResumeLayout(false);
            this.AttributesTable.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel AttributesTable;
        private System.Windows.Forms.Label MoistureLabel;
        private System.Windows.Forms.TextBox MoistureTextBox;
        private System.Windows.Forms.Label MoistureRangeLabel;
        private System.Windows.Forms.Label MoistureSensorLabel;
        private System.Windows.Forms.Label MoistureActorLabel;
        private System.Windows.Forms.Label TemperatureRangeLabel;
        private System.Windows.Forms.Label TemperatureSensorLabel;
        private System.Windows.Forms.Label TemperatureActorLabel;
        private System.Windows.Forms.Label LightingRangeLabel;
        private System.Windows.Forms.Label LightingSensorLabel;
        private System.Windows.Forms.Label LightingActorLabel;
        private System.Windows.Forms.Label TemperatureLabel;
        private System.Windows.Forms.Label LightingLabel;
        private System.Windows.Forms.TextBox LightingTextBox;
        private System.Windows.Forms.TextBox TemperatureTextBox;
        private System.Windows.Forms.ToolTip NameTip;
    }
}
