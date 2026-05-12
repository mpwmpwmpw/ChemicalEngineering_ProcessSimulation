namespace ProgressControl.UI.UICommon
{
    partial class ResetMysqlPassword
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
            this.textBox_newpassword = new System.Windows.Forms.TextBox();
            this.textBox_usedpassword = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label_usedpassword = new System.Windows.Forms.Label();
            this.label_newpassword = new System.Windows.Forms.Label();
            this.button_confirm = new System.Windows.Forms.Button();
            this.button_quit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox_newpassword
            // 
            this.textBox_newpassword.Location = new System.Drawing.Point(71, 67);
            this.textBox_newpassword.Name = "textBox_newpassword";
            this.textBox_newpassword.Size = new System.Drawing.Size(145, 21);
            this.textBox_newpassword.TabIndex = 0;
            // 
            // textBox_usedpassword
            // 
            this.textBox_usedpassword.Location = new System.Drawing.Point(71, 28);
            this.textBox_usedpassword.Name = "textBox_usedpassword";
            this.textBox_usedpassword.Size = new System.Drawing.Size(145, 21);
            this.textBox_usedpassword.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(79, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 12);
            this.label1.TabIndex = 2;
            // 
            // label_usedpassword
            // 
            this.label_usedpassword.AutoSize = true;
            this.label_usedpassword.Location = new System.Drawing.Point(13, 31);
            this.label_usedpassword.Name = "label_usedpassword";
            this.label_usedpassword.Size = new System.Drawing.Size(41, 12);
            this.label_usedpassword.TabIndex = 3;
            this.label_usedpassword.Text = "旧密码";
            // 
            // label_newpassword
            // 
            this.label_newpassword.AutoSize = true;
            this.label_newpassword.Location = new System.Drawing.Point(15, 70);
            this.label_newpassword.Name = "label_newpassword";
            this.label_newpassword.Size = new System.Drawing.Size(41, 12);
            this.label_newpassword.TabIndex = 4;
            this.label_newpassword.Text = "新密码";
            // 
            // button_confirm
            // 
            this.button_confirm.Location = new System.Drawing.Point(15, 120);
            this.button_confirm.Name = "button_confirm";
            this.button_confirm.Size = new System.Drawing.Size(79, 23);
            this.button_confirm.TabIndex = 5;
            this.button_confirm.Text = "确认";
            this.button_confirm.UseVisualStyleBackColor = true;
            this.button_confirm.Click += new System.EventHandler(this.button_confirm_Click);
            // 
            // button_quit
            // 
            this.button_quit.Location = new System.Drawing.Point(136, 120);
            this.button_quit.Name = "button_quit";
            this.button_quit.Size = new System.Drawing.Size(80, 23);
            this.button_quit.TabIndex = 6;
            this.button_quit.Text = "取消";
            this.button_quit.UseVisualStyleBackColor = true;
            this.button_quit.Click += new System.EventHandler(this.button_quit_Click);
            // 
            // ResetMysqlPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(242, 161);
            this.Controls.Add(this.button_quit);
            this.Controls.Add(this.button_confirm);
            this.Controls.Add(this.label_newpassword);
            this.Controls.Add(this.label_usedpassword);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_usedpassword);
            this.Controls.Add(this.textBox_newpassword);
            this.Name = "ResetMysqlPassword";
            this.Text = "ResetMysqlPassword";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_newpassword;
        private System.Windows.Forms.TextBox textBox_usedpassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label_usedpassword;
        private System.Windows.Forms.Label label_newpassword;
        private System.Windows.Forms.Button button_confirm;
        private System.Windows.Forms.Button button_quit;
    }
}