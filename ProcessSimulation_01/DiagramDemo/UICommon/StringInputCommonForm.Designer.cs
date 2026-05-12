namespace DiagramDemo
{
    partial class StringInputCommonForm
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
            this.textBox_InputString = new System.Windows.Forms.TextBox();
            this.button_Confirm = new System.Windows.Forms.Button();
            this.button_Exit = new System.Windows.Forms.Button();
            this.label_HelpText = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox_InputString
            // 
            this.textBox_InputString.Location = new System.Drawing.Point(12, 24);
            this.textBox_InputString.Name = "textBox_InputString";
            this.textBox_InputString.Size = new System.Drawing.Size(221, 21);
            this.textBox_InputString.TabIndex = 0;
            this.textBox_InputString.TextChanged += new System.EventHandler(this.textBox_InputString_TextChanged);
            // 
            // button_Confirm
            // 
            this.button_Confirm.Location = new System.Drawing.Point(77, 51);
            this.button_Confirm.Name = "button_Confirm";
            this.button_Confirm.Size = new System.Drawing.Size(75, 23);
            this.button_Confirm.TabIndex = 1;
            this.button_Confirm.Text = "确定";
            this.button_Confirm.UseVisualStyleBackColor = true;
            this.button_Confirm.Click += new System.EventHandler(this.button_Confirm_Click);
            // 
            // button_Exit
            // 
            this.button_Exit.Location = new System.Drawing.Point(158, 51);
            this.button_Exit.Name = "button_Exit";
            this.button_Exit.Size = new System.Drawing.Size(75, 23);
            this.button_Exit.TabIndex = 2;
            this.button_Exit.Text = "取消";
            this.button_Exit.UseVisualStyleBackColor = true;
            this.button_Exit.Click += new System.EventHandler(this.button_Exit_Click);
            // 
            // label_HelpText
            // 
            this.label_HelpText.AutoSize = true;
            this.label_HelpText.Location = new System.Drawing.Point(12, 9);
            this.label_HelpText.Name = "label_HelpText";
            this.label_HelpText.Size = new System.Drawing.Size(41, 12);
            this.label_HelpText.TabIndex = 3;
            this.label_HelpText.Text = "label1";
            // 
            // StringInputCommonForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(245, 82);
            this.Controls.Add(this.label_HelpText);
            this.Controls.Add(this.button_Exit);
            this.Controls.Add(this.button_Confirm);
            this.Controls.Add(this.textBox_InputString);
            this.Name = "StringInputCommonForm";
            this.Text = "信号设置";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_InputString;
        private System.Windows.Forms.Button button_Confirm;
        private System.Windows.Forms.Button button_Exit;
        private System.Windows.Forms.Label label_HelpText;
    }
}