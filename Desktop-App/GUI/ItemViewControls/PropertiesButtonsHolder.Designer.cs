namespace Desktop_App.GUI.ItemControls
{
    partial class PropertiesButtonsHolder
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
            this.PropertiesButton = new System.Windows.Forms.Button();
            this.AssignmentPanel = new System.Windows.Forms.Panel();
            this.PropertiesButtonsHolderToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SkinsButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // PropertiesButton
            // 
            this.PropertiesButton.BackgroundImage = global::Desktop_App.Properties.Resources.properties_button;
            this.PropertiesButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PropertiesButton.Location = new System.Drawing.Point(0, 0);
            this.PropertiesButton.Margin = new System.Windows.Forms.Padding(0);
            this.PropertiesButton.Name = "PropertiesButton";
            this.PropertiesButton.Size = new System.Drawing.Size(54, 54);
            this.PropertiesButton.TabIndex = 0;
            this.PropertiesButtonsHolderToolTip.SetToolTip(this.PropertiesButton, "Change properties");
            this.PropertiesButton.UseVisualStyleBackColor = true;
            this.PropertiesButton.Click += new System.EventHandler(this.PropertiesButton_Click);
            // 
            // AssignmentPanel
            // 
            this.AssignmentPanel.AutoSize = true;
            this.AssignmentPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AssignmentPanel.Location = new System.Drawing.Point(60, 0);
            this.AssignmentPanel.Name = "AssignmentPanel";
            this.AssignmentPanel.Size = new System.Drawing.Size(0, 0);
            this.AssignmentPanel.TabIndex = 1;
            // 
            // SkinsButton
            // 
            this.SkinsButton.BackgroundImage = global::Desktop_App.Properties.Resources.skins_button;
            this.SkinsButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.SkinsButton.Location = new System.Drawing.Point(63, 0);
            this.SkinsButton.Margin = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.SkinsButton.Name = "SkinsButton";
            this.SkinsButton.Size = new System.Drawing.Size(54, 54);
            this.SkinsButton.TabIndex = 2;
            this.PropertiesButtonsHolderToolTip.SetToolTip(this.SkinsButton, "Set custom skin");
            this.SkinsButton.UseVisualStyleBackColor = true;
            this.SkinsButton.Click += new System.EventHandler(this.SkinsButton_Click);
            // 
            // PropertiesButtonsHolder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.SkinsButton);
            this.Controls.Add(this.AssignmentPanel);
            this.Controls.Add(this.PropertiesButton);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "PropertiesButtonsHolder";
            this.Size = new System.Drawing.Size(117, 54);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button PropertiesButton;
        private System.Windows.Forms.Panel AssignmentPanel;
        private System.Windows.Forms.ToolTip PropertiesButtonsHolderToolTip;
        private System.Windows.Forms.Button SkinsButton;
    }
}
