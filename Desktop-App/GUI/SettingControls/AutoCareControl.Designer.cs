namespace Desktop_App.GUI.SettingControls
{
    partial class AutoCareControl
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
            this.AutoCareControlLabel = new System.Windows.Forms.Label();
            this.AutoCareCheckBox = new System.Windows.Forms.CheckBox();
            this.CheckBoxArrowLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // AutoCareControlLabel
            // 
            this.AutoCareControlLabel.AutoSize = true;
            this.AutoCareControlLabel.Location = new System.Drawing.Point(3, 0);
            this.AutoCareControlLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.AutoCareControlLabel.Name = "AutoCareControlLabel";
            this.AutoCareControlLabel.Size = new System.Drawing.Size(54, 13);
            this.AutoCareControlLabel.TabIndex = 1;
            this.AutoCareControlLabel.Text = "Auto Care";
            this.AutoCareControlLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AutoCareCheckBox
            // 
            this.AutoCareCheckBox.AutoSize = true;
            this.AutoCareCheckBox.Location = new System.Drawing.Point(19, 21);
            this.AutoCareCheckBox.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.AutoCareCheckBox.Name = "AutoCareCheckBox";
            this.AutoCareCheckBox.Size = new System.Drawing.Size(239, 17);
            this.AutoCareCheckBox.TabIndex = 2;
            this.AutoCareCheckBox.Text = "Activate Auto-Care (disables manual controls)";
            this.AutoCareCheckBox.UseVisualStyleBackColor = true;
            // 
            // CheckBoxArrowLabel
            // 
            this.CheckBoxArrowLabel.AutoSize = true;
            this.CheckBoxArrowLabel.Location = new System.Drawing.Point(3, 22);
            this.CheckBoxArrowLabel.Name = "CheckBoxArrowLabel";
            this.CheckBoxArrowLabel.Size = new System.Drawing.Size(13, 13);
            this.CheckBoxArrowLabel.TabIndex = 3;
            this.CheckBoxArrowLabel.Text = ">";
            // 
            // AutoCareControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.CheckBoxArrowLabel);
            this.Controls.Add(this.AutoCareCheckBox);
            this.Controls.Add(this.AutoCareControlLabel);
            this.Name = "AutoCareControl";
            this.Size = new System.Drawing.Size(261, 41);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label AutoCareControlLabel;
        private System.Windows.Forms.CheckBox AutoCareCheckBox;
        private System.Windows.Forms.Label CheckBoxArrowLabel;
    }
}
