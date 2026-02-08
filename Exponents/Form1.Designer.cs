namespace Exponents
{
    partial class Form1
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
            this.xInputTextBox = new System.Windows.Forms.TextBox();
            this.Input = new System.Windows.Forms.Label();
            this.xOutputLabel = new System.Windows.Forms.Label();
            this.xGoButton = new System.Windows.Forms.Button();
            this.xResetButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // xInputTextBox
            // 
            this.xInputTextBox.Location = new System.Drawing.Point(126, 38);
            this.xInputTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.xInputTextBox.Name = "xInputTextBox";
            this.xInputTextBox.Size = new System.Drawing.Size(132, 22);
            this.xInputTextBox.TabIndex = 0;
            // 
            // Input
            // 
            this.Input.AutoSize = true;
            this.Input.Location = new System.Drawing.Point(123, 18);
            this.Input.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Input.Name = "Input";
            this.Input.Size = new System.Drawing.Size(103, 16);
            this.Input.TabIndex = 3;
            this.Input.Text = "Enter an integer:";
            // 
            // xOutputLabel
            // 
            this.xOutputLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.xOutputLabel.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.xOutputLabel.Location = new System.Drawing.Point(116, 154);
            this.xOutputLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.xOutputLabel.Name = "xOutputLabel";
            this.xOutputLabel.Size = new System.Drawing.Size(142, 73);
            this.xOutputLabel.TabIndex = 4;
            this.xOutputLabel.Text = "\r\n";
            this.xOutputLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.xOutputLabel.Click += new System.EventHandler(this.xOutputLabel_Click);
            // 
            // xGoButton
            // 
            this.xGoButton.Location = new System.Drawing.Point(126, 68);
            this.xGoButton.Margin = new System.Windows.Forms.Padding(4);
            this.xGoButton.Name = "xGoButton";
            this.xGoButton.Size = new System.Drawing.Size(100, 82);
            this.xGoButton.TabIndex = 6;
            this.xGoButton.Text = "Go!";
            this.xGoButton.UseVisualStyleBackColor = true;
            this.xGoButton.Click += new System.EventHandler(this.xGoButton_Click);
            // 
            // xResetButton
            // 
            this.xResetButton.Location = new System.Drawing.Point(126, 231);
            this.xResetButton.Margin = new System.Windows.Forms.Padding(4);
            this.xResetButton.Name = "xResetButton";
            this.xResetButton.Size = new System.Drawing.Size(100, 28);
            this.xResetButton.TabIndex = 7;
            this.xResetButton.Text = "Reset";
            this.xResetButton.UseVisualStyleBackColor = true;
            this.xResetButton.Click += new System.EventHandler(this.xResetButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(379, 322);
            this.Controls.Add(this.xResetButton);
            this.Controls.Add(this.xGoButton);
            this.Controls.Add(this.xOutputLabel);
            this.Controls.Add(this.Input);
            this.Controls.Add(this.xInputTextBox);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Exponents Demo";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox xInputTextBox;
        private System.Windows.Forms.Label Input;
        private System.Windows.Forms.Label xOutputLabel;
        private System.Windows.Forms.Button xGoButton;
        private System.Windows.Forms.Button xResetButton;
    }
}

