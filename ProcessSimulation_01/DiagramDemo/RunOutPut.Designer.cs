namespace DiagramDemo
{
    partial class RunOutPut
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
            this.label_Guid = new System.Windows.Forms.Label();
            this.listBox_Units = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label_Guid
            // 
            this.label_Guid.AutoSize = true;
            this.label_Guid.Location = new System.Drawing.Point(12, 238);
            this.label_Guid.Name = "label_Guid";
            this.label_Guid.Size = new System.Drawing.Size(29, 12);
            this.label_Guid.TabIndex = 46;
            this.label_Guid.Text = "Guid";
            // 
            // listBox_Units
            // 
            this.listBox_Units.FormattingEnabled = true;
            this.listBox_Units.ItemHeight = 12;
            this.listBox_Units.Location = new System.Drawing.Point(9, 25);
            this.listBox_Units.Name = "listBox_Units";
            this.listBox_Units.Size = new System.Drawing.Size(134, 208);
            this.listBox_Units.TabIndex = 45;
            this.listBox_Units.SelectedIndexChanged += new System.EventHandler(this.listBox_Units_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 47;
            this.label1.Text = "设备列表：";
            // 
            // RunOut
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(155, 259);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label_Guid);
            this.Controls.Add(this.listBox_Units);
            this.Name = "RunOut";
            this.Text = "RunOut";
            this.Load += new System.EventHandler(this.RunOut_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label_Guid;
        private System.Windows.Forms.ListBox listBox_Units;
        private System.Windows.Forms.Label label1;
    }
}