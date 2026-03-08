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
    public partial class AddMonsterForm : Form
    {
        public string MonsterName;
        public bool Attack;

        public AddMonsterForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            MonsterName = textBox1.Text;
        }

        private void checkSell_CheckedChanged(object sender, EventArgs e)
        {
            Attack = checkSell.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MonsterName != null && MonsterName != "")
            {
                MonsterName = textBox1.Text;
                Attack = checkSell.Checked;
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Add monster name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
