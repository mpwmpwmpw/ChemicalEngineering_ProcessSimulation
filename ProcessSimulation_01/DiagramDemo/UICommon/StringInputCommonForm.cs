using System;
using System.Windows.Forms;

namespace DiagramDemo
{
    public partial class StringInputCommonForm : Form
    {
        public delegate void TextEventHandler(string strText);

        public TextEventHandler TextHandler;

        public StringInputCommonForm(string helperStr)
        {
            InitializeComponent();
            label_HelpText.Text = helperStr;
        }

        private void textBox_InputString_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            if (null != TextHandler && textBox_InputString.Text != "")
            {
                TextHandler.Invoke(textBox_InputString.Text);
                DialogResult = DialogResult.OK;
            }
        }

        private void button_Exit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
