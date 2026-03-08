using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Xiah_Packet_Editor
{
    public partial class AddItemForm : Form
    {
        public string ItemName;
        public bool Pick;
        public bool Sell;

        public AddItemForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ItemName = textBox1.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ItemName != null && ItemName != "")
            {
                ItemName = textBox1.Text;
                Sell = checkSell.Checked;
                Pick = checkPick.Checked;
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Add item name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void checkPick_CheckedChanged(object sender, EventArgs e)
        {
            Pick = checkSell.Checked;
        }

        private void checkSell_CheckedChanged(object sender, EventArgs e)
        {
            Sell = checkSell.Checked;
        }
    }
}
