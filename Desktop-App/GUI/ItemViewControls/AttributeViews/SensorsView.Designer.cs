namespace Desktop_App.GUI.ItemControls.AttributeViews
{
    partial class SensorsView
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
            this.PropertiesTable = new System.Windows.Forms.TableLayoutPanel();
            this.MeasurementLabel = new System.Windows.Forms.Label();
            this.MeasurementTextBox = new System.Windows.Forms.TextBox();
            this.PortLabel = new System.Windows.Forms.Label();
            this.PortTextBox = new System.Windows.Forms.TextBox();
            this.AssignmentLabel = new System.Windows.Forms.Label();
            this.AssignmentTextBox = new System.Windows.Forms.RichTextBox();
            this.PropertiesTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // PropertiesTable
            // 
            this.PropertiesTable.AutoSize = true;
            this.PropertiesTable.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PropertiesTable.ColumnCount = 2;
            this.PropertiesTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.PropertiesTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.PropertiesTable.Controls.Add(this.MeasurementLabel, 0, 0);
            this.PropertiesTable.Controls.Add(this.MeasurementTextBox, 1, 0);
            this.PropertiesTable.Controls.Add(this.PortLabel, 0, 1);
            this.PropertiesTable.Controls.Add(this.PortTextBox, 1, 1);
            this.PropertiesTable.Controls.Add(this.AssignmentLabel, 0, 2);
            this.PropertiesTable.Controls.Add(this.AssignmentTextBox, 0, 3);
            this.PropertiesTable.Location = new System.Drawing.Point(0, 0);
            this.PropertiesTable.MaximumSize = new System.Drawing.Size(160, 0);
            this.PropertiesTable.MinimumSize = new System.Drawing.Size(160, 0);
            this.PropertiesTable.Name = "PropertiesTable";
            this.PropertiesTable.RowCount = 4;
            this.PropertiesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.PropertiesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.PropertiesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.PropertiesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.PropertiesTable.Size = new System.Drawing.Size(160, 158);
            this.PropertiesTable.TabIndex = 0;
            // 
            // MeasurementLabel
            // 
            this.MeasurementLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.MeasurementLabel.AutoSize = true;
            this.MeasurementLabel.Location = new System.Drawing.Point(3, 3);
            this.MeasurementLabel.MaximumSize = new System.Drawing.Size(0, 20);
            this.MeasurementLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.MeasurementLabel.Name = "MeasurementLabel";
            this.MeasurementLabel.Size = new System.Drawing.Size(74, 20);
            this.MeasurementLabel.TabIndex = 0;
            this.MeasurementLabel.Text = "Measurement:";
            this.MeasurementLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // MeasurementTextBox
            // 
            this.MeasurementTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.MeasurementTextBox.Location = new System.Drawing.Point(83, 3);
            this.MeasurementTextBox.Name = "MeasurementTextBox";
            this.MeasurementTextBox.ReadOnly = true;
            this.MeasurementTextBox.Size = new System.Drawing.Size(77, 20);
            this.MeasurementTextBox.TabIndex = 1;
            // 
            // PortLabel
            // 
            this.PortLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.PortLabel.AutoSize = true;
            this.PortLabel.Location = new System.Drawing.Point(48, 29);
            this.PortLabel.MaximumSize = new System.Drawing.Size(0, 20);
            this.PortLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.PortLabel.Name = "PortLabel";
            this.PortLabel.Size = new System.Drawing.Size(29, 20);
            this.PortLabel.TabIndex = 2;
            this.PortLabel.Text = "Port:";
            this.PortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PortTextBox
            // 
            this.PortTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PortTextBox.Location = new System.Drawing.Point(83, 29);
            this.PortTextBox.Name = "PortTextBox";
            this.PortTextBox.ReadOnly = true;
            this.PortTextBox.Size = new System.Drawing.Size(40, 20);
            this.PortTextBox.TabIndex = 3;
            // 
            // AssignmentLabel
            // 
            this.AssignmentLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.AssignmentLabel.AutoSize = true;
            this.AssignmentLabel.Location = new System.Drawing.Point(17, 52);
            this.AssignmentLabel.MaximumSize = new System.Drawing.Size(0, 20);
            this.AssignmentLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.AssignmentLabel.Name = "AssignmentLabel";
            this.AssignmentLabel.Size = new System.Drawing.Size(60, 20);
            this.AssignmentLabel.TabIndex = 4;
            this.AssignmentLabel.Text = "Asigned to:";
            this.AssignmentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // AssignmentTextBox
            // 
            this.AssignmentTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PropertiesTable.SetColumnSpan(this.AssignmentTextBox, 2);
            this.AssignmentTextBox.Location = new System.Drawing.Point(3, 75);
            this.AssignmentTextBox.MaximumSize = new System.Drawing.Size(157, 80);
            this.AssignmentTextBox.MinimumSize = new System.Drawing.Size(157, 40);
            this.AssignmentTextBox.Name = "AssignmentTextBox";
            this.AssignmentTextBox.ReadOnly = true;
            this.AssignmentTextBox.Size = new System.Drawing.Size(157, 80);
            this.AssignmentTextBox.TabIndex = 5;
            this.AssignmentTextBox.Text = "";
            // 
            // SensorsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.PropertiesTable);
            this.Name = "SensorsView";
            this.Size = new System.Drawing.Size(163, 161);
            this.PropertiesTable.ResumeLayout(false);
            this.PropertiesTable.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel PropertiesTable;
        private System.Windows.Forms.Label MeasurementLabel;
        private System.Windows.Forms.TextBox MeasurementTextBox;
        private System.Windows.Forms.Label PortLabel;
        private System.Windows.Forms.TextBox PortTextBox;
        private System.Windows.Forms.Label AssignmentLabel;
        private System.Windows.Forms.RichTextBox AssignmentTextBox;
    }
}
