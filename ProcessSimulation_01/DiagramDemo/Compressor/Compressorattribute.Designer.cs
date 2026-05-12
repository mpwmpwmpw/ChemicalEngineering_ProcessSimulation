namespace DiagramDemo.Compressor
{
    partial class Compressorattribute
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
            this.textBox_xiaolv = new System.Windows.Forms.TextBox();
            this.pressure = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox_xishu = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button_right = new System.Windows.Forms.Button();
            this.button_quit = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox_xiaolv
            // 
            this.textBox_xiaolv.Location = new System.Drawing.Point(125, 81);
            this.textBox_xiaolv.Name = "textBox_xiaolv";
            this.textBox_xiaolv.Size = new System.Drawing.Size(88, 21);
            this.textBox_xiaolv.TabIndex = 13;
            this.textBox_xiaolv.TextChanged += new System.EventHandler(this.textBox_reboilerpressure_TextChanged);
            // 
            // pressure
            // 
            this.pressure.Location = new System.Drawing.Point(125, 27);
            this.pressure.Name = "pressure";
            this.pressure.Size = new System.Drawing.Size(88, 21);
            this.pressure.TabIndex = 12;
            this.pressure.Text = " ";
            this.pressure.TextChanged += new System.EventHandler(this.textBox_condenserpressure_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 12);
            this.label3.TabIndex = 3;
            this.label3.Text = "压缩机等熵效率：";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox_xishu);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBox_xiaolv);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.pressure);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(227, 126);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "设备属性：";
            // 
            // textBox_xishu
            // 
            this.textBox_xishu.Location = new System.Drawing.Point(125, 54);
            this.textBox_xishu.Name = "textBox_xishu";
            this.textBox_xishu.Size = new System.Drawing.Size(88, 21);
            this.textBox_xishu.TabIndex = 12;
            this.textBox_xishu.TextChanged += new System.EventHandler(this.textBox_refluxratio_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "绝热系数：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "出口压力/(Pa)：";
            // 
            // button_right
            // 
            this.button_right.Location = new System.Drawing.Point(245, 114);
            this.button_right.Name = "button_right";
            this.button_right.Size = new System.Drawing.Size(95, 23);
            this.button_right.TabIndex = 5;
            this.button_right.Text = "确认";
            this.button_right.UseVisualStyleBackColor = true;
            this.button_right.Click += new System.EventHandler(this.button_right_Click);
            // 
            // button_quit
            // 
            this.button_quit.Location = new System.Drawing.Point(245, 85);
            this.button_quit.Name = "button_quit";
            this.button_quit.Size = new System.Drawing.Size(95, 23);
            this.button_quit.TabIndex = 4;
            this.button_quit.Text = "取消";
            this.button_quit.UseVisualStyleBackColor = true;
            this.button_quit.Click += new System.EventHandler(this.button_quit_Click);
            // 
            // Compressorattribute
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(351, 147);
            this.Controls.Add(this.button_right);
            this.Controls.Add(this.button_quit);
            this.Controls.Add(this.groupBox1);
            this.Name = "Compressorattribute";
            this.Text = "Compressorattribute";
            this.Load += new System.EventHandler(this.Compressorattribute_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox textBox_xiaolv;
        private System.Windows.Forms.TextBox pressure;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBox_xishu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_right;
        private System.Windows.Forms.Button button_quit;
    }
}