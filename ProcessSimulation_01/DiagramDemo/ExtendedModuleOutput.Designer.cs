namespace DiagramDemo
{
    partial class ExtendedModuleOutput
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.定义 = new System.Windows.Forms.ListBox();
            this.数值 = new System.Windows.Forms.ListBox();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.数值);
            this.groupBox2.Controls.Add(this.定义);
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(297, 285);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "扩展模块结果：";
            // 
            // 定义
            // 
            this.定义.FormattingEnabled = true;
            this.定义.ItemHeight = 12;
            this.定义.Items.AddRange(new object[] {
            "最小回流比",
            "实际回流比",
            "最小理论板数",
            "实际理论板数",
            "进料位置"});
            this.定义.Location = new System.Drawing.Point(6, 20);
            this.定义.Name = "定义";
            this.定义.Size = new System.Drawing.Size(120, 256);
            this.定义.TabIndex = 0;
            // 
            // 数值
            // 
            this.数值.FormattingEnabled = true;
            this.数值.ItemHeight = 12;
            this.数值.Location = new System.Drawing.Point(168, 20);
            this.数值.Name = "数值";
            this.数值.Size = new System.Drawing.Size(120, 256);
            this.数值.TabIndex = 1;
            // 
            // ExtensionModuleUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(320, 313);
            this.Controls.Add(this.groupBox2);
            this.Name = "ExtensionModuleUI";
            this.Text = "ExtensionModuleUI";
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox 数值;
        private System.Windows.Forms.ListBox 定义;
    }
}