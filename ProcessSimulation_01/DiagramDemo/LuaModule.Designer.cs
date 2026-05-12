namespace DiagramDemo
{
    partial class LuaModule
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
            this.richTextBox_Lua = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label_guid = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // richTextBox_Lua
            // 
            this.richTextBox_Lua.Location = new System.Drawing.Point(12, 41);
            this.richTextBox_Lua.Name = "richTextBox_Lua";
            this.richTextBox_Lua.Size = new System.Drawing.Size(776, 731);
            this.richTextBox_Lua.TabIndex = 0;
            this.richTextBox_Lua.Text = "\n";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(713, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "完成";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label_guid
            // 
            this.label_guid.AutoSize = true;
            this.label_guid.Location = new System.Drawing.Point(13, 17);
            this.label_guid.Name = "label_guid";
            this.label_guid.Size = new System.Drawing.Size(29, 12);
            this.label_guid.TabIndex = 2;
            this.label_guid.Text = "guid";
            // 
            // LuaDefinedModule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 784);
            this.Controls.Add(this.label_guid);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.richTextBox_Lua);
            this.Name = "LuaDefinedModule";
            this.Text = "LuaDefinedModule";
            this.Load += new System.EventHandler(this.LuaDefinedModule_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox richTextBox_Lua;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label_guid;
    }
}