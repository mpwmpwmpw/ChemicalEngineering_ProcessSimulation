namespace DiagramDemo.UICommon
{
    partial class UserLoginWindow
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
            this.label_UserName = new System.Windows.Forms.Label();
            this.textBox_UserName = new System.Windows.Forms.TextBox();
            this.label_UserPassword = new System.Windows.Forms.Label();
            this.textBox_UserPassword = new System.Windows.Forms.TextBox();
            this.button_OK = new System.Windows.Forms.Button();
            this.button_Quit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label_UserName
            // 
            this.label_UserName.AutoSize = true;
            this.label_UserName.Location = new System.Drawing.Point(16, 11);
            this.label_UserName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_UserName.Name = "label_UserName";
            this.label_UserName.Size = new System.Drawing.Size(52, 15);
            this.label_UserName.TabIndex = 0;
            this.label_UserName.Text = "用户名";
            // 
            // textBox_UserName
            // 
            this.textBox_UserName.Location = new System.Drawing.Point(19, 30);
            this.textBox_UserName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_UserName.Name = "textBox_UserName";
            this.textBox_UserName.Size = new System.Drawing.Size(225, 25);
            this.textBox_UserName.TabIndex = 1;
            // 
            // label_UserPassword
            // 
            this.label_UserPassword.AutoSize = true;
            this.label_UserPassword.Location = new System.Drawing.Point(16, 60);
            this.label_UserPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_UserPassword.Name = "label_UserPassword";
            this.label_UserPassword.Size = new System.Drawing.Size(67, 15);
            this.label_UserPassword.TabIndex = 2;
            this.label_UserPassword.Text = "账号密码";
            // 
            // textBox_UserPassword
            // 
            this.textBox_UserPassword.Location = new System.Drawing.Point(16, 79);
            this.textBox_UserPassword.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_UserPassword.Name = "textBox_UserPassword";
            this.textBox_UserPassword.Size = new System.Drawing.Size(228, 25);
            this.textBox_UserPassword.TabIndex = 3;
            // 
            // button_OK
            // 
            this.button_OK.Location = new System.Drawing.Point(16, 128);
            this.button_OK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_OK.Name = "button_OK";
            this.button_OK.Size = new System.Drawing.Size(100, 29);
            this.button_OK.TabIndex = 4;
            this.button_OK.Text = "登录";
            this.button_OK.UseVisualStyleBackColor = true;
            this.button_OK.Click += new System.EventHandler(this.button_OK_Click);
            // 
            // button_Quit
            // 
            this.button_Quit.Location = new System.Drawing.Point(145, 128);
            this.button_Quit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_Quit.Name = "button_Quit";
            this.button_Quit.Size = new System.Drawing.Size(100, 29);
            this.button_Quit.TabIndex = 5;
            this.button_Quit.Text = "退出";
            this.button_Quit.UseVisualStyleBackColor = true;
            this.button_Quit.Click += new System.EventHandler(this.button_Quit_Click);
            // 
            // UserLoginWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(268, 182);
            this.Controls.Add(this.button_Quit);
            this.Controls.Add(this.button_OK);
            this.Controls.Add(this.textBox_UserPassword);
            this.Controls.Add(this.label_UserPassword);
            this.Controls.Add(this.textBox_UserName);
            this.Controls.Add(this.label_UserName);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "UserLoginWindow";
            this.Text = "UserLoginWindow";
            this.Load += new System.EventHandler(this.UserLoginWindow_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_UserName;
        private System.Windows.Forms.TextBox textBox_UserName;
        private System.Windows.Forms.Label label_UserPassword;
        private System.Windows.Forms.TextBox textBox_UserPassword;
        private System.Windows.Forms.Button button_OK;
        private System.Windows.Forms.Button button_Quit;
    }
}