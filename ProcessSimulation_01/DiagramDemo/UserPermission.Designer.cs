namespace DiagramDemo
{
    partial class UserPermission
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
            this.dataGridView_userinform = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button_Add = new System.Windows.Forms.Button();
            this.button_Alter = new System.Windows.Forms.Button();
            this.textBox_name = new System.Windows.Forms.TextBox();
            this.textBox_password = new System.Windows.Forms.TextBox();
            this.comboBox_identity = new System.Windows.Forms.ComboBox();
            this.button_Delete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_userinform)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView_userinform
            // 
            this.dataGridView_userinform.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_userinform.Location = new System.Drawing.Point(12, 12);
            this.dataGridView_userinform.Name = "dataGridView_userinform";
            this.dataGridView_userinform.Size = new System.Drawing.Size(362, 406);
            this.dataGridView_userinform.TabIndex = 0;
            this.dataGridView_userinform.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_userinform_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(402, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "名称：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(402, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "密码：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(402, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 3;
            this.label3.Text = "身份：";
            // 
            // button_Add
            // 
            this.button_Add.Location = new System.Drawing.Point(449, 215);
            this.button_Add.Name = "button_Add";
            this.button_Add.Size = new System.Drawing.Size(100, 23);
            this.button_Add.TabIndex = 5;
            this.button_Add.Text = "添加";
            this.button_Add.UseVisualStyleBackColor = true;
            this.button_Add.Click += new System.EventHandler(this.button_Add_Click);
            // 
            // button_Alter
            // 
            this.button_Alter.Location = new System.Drawing.Point(449, 273);
            this.button_Alter.Name = "button_Alter";
            this.button_Alter.Size = new System.Drawing.Size(100, 23);
            this.button_Alter.TabIndex = 6;
            this.button_Alter.Text = "修改";
            this.button_Alter.UseVisualStyleBackColor = true;
            this.button_Alter.Click += new System.EventHandler(this.button_Alter_Click);
            // 
            // textBox_name
            // 
            this.textBox_name.Location = new System.Drawing.Point(449, 8);
            this.textBox_name.Name = "textBox_name";
            this.textBox_name.Size = new System.Drawing.Size(100, 21);
            this.textBox_name.TabIndex = 7;
            // 
            // textBox_password
            // 
            this.textBox_password.Location = new System.Drawing.Point(449, 45);
            this.textBox_password.Name = "textBox_password";
            this.textBox_password.Size = new System.Drawing.Size(100, 21);
            this.textBox_password.TabIndex = 10;
            // 
            // comboBox_identity
            // 
            this.comboBox_identity.FormattingEnabled = true;
            this.comboBox_identity.Location = new System.Drawing.Point(449, 89);
            this.comboBox_identity.Name = "comboBox_identity";
            this.comboBox_identity.Size = new System.Drawing.Size(100, 20);
            this.comboBox_identity.TabIndex = 11;
            // 
            // button_Delete
            // 
            this.button_Delete.Location = new System.Drawing.Point(449, 161);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(100, 23);
            this.button_Delete.TabIndex = 13;
            this.button_Delete.Text = "删除";
            this.button_Delete.UseVisualStyleBackColor = true;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // UserPermission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(569, 432);
            this.Controls.Add(this.button_Delete);
            this.Controls.Add(this.comboBox_identity);
            this.Controls.Add(this.textBox_password);
            this.Controls.Add(this.textBox_name);
            this.Controls.Add(this.button_Alter);
            this.Controls.Add(this.button_Add);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView_userinform);
            this.Name = "UserPermission";
            this.Text = "用户管理";
            this.Load += new System.EventHandler(this.UserPermission_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_userinform)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView_userinform;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_Add;
        private System.Windows.Forms.Button button_Alter;
        private System.Windows.Forms.TextBox textBox_name;
        private System.Windows.Forms.TextBox textBox_password;
        private System.Windows.Forms.ComboBox comboBox_identity;
        private System.Windows.Forms.Button button_Delete;
    }
}