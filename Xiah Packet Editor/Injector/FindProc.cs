using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using XiahApi.Objects;
using System.Diagnostics;

namespace Xiah_Packet_Editor
{
    public partial class FindProc : Form
    {
        public Client Client;

        public FindProc()
        {
            InitializeComponent();
            UpdateProcessList();
            timer1.Enabled = true;
        }

        public void UpdateProcessList()
        {
            try
            {
                processList.Items.Clear();
                Process[] processes = Process.GetProcessesByName("XiahKXClient");
                foreach (Process p in processes)
                {
                    Client temp = new Client(p);
                    if (temp.GetPlayer() != null)
                    {
                        string processName = string.Format("{0} - {1}", p.ProcessName, temp.GetPlayer().Name);
                        ListViewItem item = new ListViewItem(processName);
                        item.Tag = p.Id;
                        processList.Items.Add(item);
                    }
                }
            }
            catch
            {
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateProcessList();
        }

        private void selectBtn_Click(object sender, EventArgs e)
        {
            if (processList.SelectedItems.Count == 1)
            {
                int pID = (int)processList.SelectedItems[0].Tag;
                Process p = Process.GetProcessById(pID);
                Client = new Client(p);
            }
        }

        private void processList_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            selectBtn_Click(null, null);
        }
    }
}
