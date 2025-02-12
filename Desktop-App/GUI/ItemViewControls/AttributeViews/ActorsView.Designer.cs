namespace Desktop_App.GUI.ItemControls.AttributeViews
{
    partial class ActorsView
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
            this.PortLabel = new System.Windows.Forms.Label();
            this.AssignmentTextBox = new System.Windows.Forms.RichTextBox();
            this.PortTextBox = new System.Windows.Forms.TextBox();
            this.AssignmentLabel = new System.Windows.Forms.Label();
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
            this.PropertiesTable.Controls.Add(this.PortLabel, 0, 0);
            this.PropertiesTable.Controls.Add(this.AssignmentTextBox, 0, 2);
            this.PropertiesTable.Controls.Add(this.PortTextBox, 1, 0);
            this.PropertiesTable.Controls.Add(this.AssignmentLabel, 0, 1);
            this.PropertiesTable.Location = new System.Drawing.Point(0, 0);
            this.PropertiesTable.Name = "PropertiesTable";
            this.PropertiesTable.RowCount = 3;
            this.PropertiesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.PropertiesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.PropertiesTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.PropertiesTable.Size = new System.Drawing.Size(163, 126);
            this.PropertiesTable.TabIndex = 0;
            // 
            // PortLabel
            // 
            this.PortLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.PortLabel.AutoSize = true;
            this.PortLabel.Location = new System.Drawing.Point(39, 0);
            this.PortLabel.MaximumSize = new System.Drawing.Size(0, 20);
            this.PortLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.PortLabel.Name = "PortLabel";
            this.PortLabel.Size = new System.Drawing.Size(29, 20);
            this.PortLabel.TabIndex = 0;
            this.PortLabel.Text = "Port:";
            this.PortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // AssignmentTextBox
            // 
            this.PropertiesTable.SetColumnSpan(this.AssignmentTextBox, 2);
            this.AssignmentTextBox.Location = new System.Drawing.Point(3, 43);
            this.AssignmentTextBox.MaximumSize = new System.Drawing.Size(157, 80);
            this.AssignmentTextBox.MinimumSize = new System.Drawing.Size(157, 40);
            this.AssignmentTextBox.Name = "AssignmentTextBox";
            this.AssignmentTextBox.ReadOnly = true;
            this.AssignmentTextBox.Size = new System.Drawing.Size(157, 80);
            this.AssignmentTextBox.TabIndex = 3;
            this.AssignmentTextBox.Text = "";
            // 
            // PortTextBox
            // 
            this.PortTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PortTextBox.Location = new System.Drawing.Point(74, 0);
            this.PortTextBox.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.PortTextBox.Name = "PortTextBox";
            this.PortTextBox.ReadOnly = true;
            this.PortTextBox.Size = new System.Drawing.Size(83, 20);
            this.PortTextBox.TabIndex = 1;
            // 
            // AssignmentLabel
            // 
            this.AssignmentLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.AssignmentLabel.AutoSize = true;
            this.AssignmentLabel.Location = new System.Drawing.Point(3, 20);
            this.AssignmentLabel.MaximumSize = new System.Drawing.Size(0, 20);
            this.AssignmentLabel.MinimumSize = new System.Drawing.Size(0, 20);
            this.AssignmentLabel.Name = "AssignmentLabel";
            this.AssignmentLabel.Size = new System.Drawing.Size(65, 20);
            this.AssignmentLabel.TabIndex = 2;
            this.AssignmentLabel.Text = "Assigned to:";
            this.AssignmentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ActorsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.PropertiesTable);
            this.MaximumSize = new System.Drawing.Size(160, 0);
            this.MinimumSize = new System.Drawing.Size(160, 0);
            this.Name = "ActorsView";
            this.Size = new System.Drawing.Size(160, 129);
            this.PropertiesTable.ResumeLayout(false);
            this.PropertiesTable.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel PropertiesTable;
        private System.Windows.Forms.Label PortLabel;
        private System.Windows.Forms.TextBox PortTextBox;
        private System.Windows.Forms.Label AssignmentLabel;
        private System.Windows.Forms.RichTextBox AssignmentTextBox;
    }
}
