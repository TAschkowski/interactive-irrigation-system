namespace Desktop_App.GUI.AttributeControls
{
    partial class ActorsControl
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
            this.PortLabel = new System.Windows.Forms.Label();
            this.ActorTestLabel = new System.Windows.Forms.Label();
            this.ActorPortText = new System.Windows.Forms.TextBox();
            this.ActorTestButton = new System.Windows.Forms.Button();
            this.ActorsAttributesLabel = new System.Windows.Forms.Label();
            this.ActorsControlToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // PortLabel
            // 
            this.PortLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PortLabel.AutoSize = true;
            this.PortLabel.Location = new System.Drawing.Point(3, 30);
            this.PortLabel.Name = "PortLabel";
            this.PortLabel.Size = new System.Drawing.Size(29, 13);
            this.PortLabel.TabIndex = 0;
            this.PortLabel.Text = "Port:";
            // 
            // ActorTestLabel
            // 
            this.ActorTestLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ActorTestLabel.AutoSize = true;
            this.ActorTestLabel.Location = new System.Drawing.Point(1, 58);
            this.ActorTestLabel.Name = "ActorTestLabel";
            this.ActorTestLabel.Size = new System.Drawing.Size(31, 13);
            this.ActorTestLabel.TabIndex = 0;
            this.ActorTestLabel.Text = "Test:";
            // 
            // ActorPortText
            // 
            this.ActorPortText.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ActorPortText.Location = new System.Drawing.Point(38, 27);
            this.ActorPortText.MaxLength = 2;
            this.ActorPortText.Name = "ActorPortText";
            this.ActorPortText.Size = new System.Drawing.Size(37, 20);
            this.ActorPortText.TabIndex = 1;
            this.ActorsControlToolTip.SetToolTip(this.ActorPortText, "Should be a number greater than zero");
            this.ActorPortText.TextChanged += new System.EventHandler(this.ActorPortText_TextChanged);
            // 
            // ActorTestButton
            // 
            this.ActorTestButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ActorTestButton.AutoSize = true;
            this.ActorTestButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ActorTestButton.Location = new System.Drawing.Point(38, 53);
            this.ActorTestButton.Name = "ActorTestButton";
            this.ActorTestButton.Size = new System.Drawing.Size(37, 23);
            this.ActorTestButton.TabIndex = 2;
            this.ActorTestButton.Text = "Run";
            this.ActorTestButton.UseVisualStyleBackColor = true;
            this.ActorTestButton.Visible = false;
            this.ActorTestButton.Click += new System.EventHandler(this.ActorTestButton_Click);
            // 
            // ActorsAttributesLabel
            // 
            this.ActorsAttributesLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ActorsAttributesLabel.AutoSize = true;
            this.ActorsAttributesLabel.Location = new System.Drawing.Point(3, 0);
            this.ActorsAttributesLabel.Name = "ActorsAttributesLabel";
            this.ActorsAttributesLabel.Size = new System.Drawing.Size(87, 13);
            this.ActorsAttributesLabel.TabIndex = 0;
            this.ActorsAttributesLabel.Text = "Enter actor\'s port";
            this.ActorsAttributesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ActorsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.ActorsAttributesLabel);
            this.Controls.Add(this.ActorTestButton);
            this.Controls.Add(this.ActorPortText);
            this.Controls.Add(this.ActorTestLabel);
            this.Controls.Add(this.PortLabel);
            this.Name = "ActorsControl";
            this.Size = new System.Drawing.Size(92, 81);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label PortLabel;
        private System.Windows.Forms.Label ActorTestLabel;
        private System.Windows.Forms.TextBox ActorPortText;
        private System.Windows.Forms.Button ActorTestButton;
        private System.Windows.Forms.Label ActorsAttributesLabel;
        private System.Windows.Forms.ToolTip ActorsControlToolTip;
    }
}
