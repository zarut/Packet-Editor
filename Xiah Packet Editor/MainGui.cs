using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Be.Windows.Forms;
using XiahApi.Objects;
using System.IO;

namespace Xiah_Packet_Editor
{
    public partial class MainGui : Form
    {
        ImbueItems useOnly;
        int stopAt = 10;
        Item ToBeImbued;
        Item ToBeOpened;
        private Client Client;
        private PipeClient PipeClient;
        private PlayerAI AI;
        bool Logging = false;
        LogPackets logPackets = LogPackets.None;

        string combineStones;
        ImbueStat toStat = ImbueStat.None;

        Random rand = new Random();

        public MainGui()
        {
            FindProc f = new FindProc();
            DialogResult result = f.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                Client = f.Client;
            }
            else
                this.Close();

            InitializeComponent();
            if (File.Exists(Application.StartupPath + @"\TestWinsockHook.dll"))
                InitializeInjection(Client.Process, Application.StartupPath + @"\TestWinsockHook.dll");
            else
                this.Close();
            // initalize injection

            InitializePipe();
            comboBox1.SelectedIndex = 0;
            AI = new PlayerAI(Client, PipeClient);
            updateCharacterTimer.Enabled = true;

            LoadItemConfig();
            LoadMinPlusAndSlvI();
            LoadMonsters();
            AddImbueStatTypes();
        }

        private void AddImbueStatTypes()
        {
            List<ImbueStat> theList = Enum.GetValues(typeof(ImbueStat)).Cast<ImbueStat>().ToList();
            foreach (ImbueStat type in theList)
            {
                this.comboBox4.Items.Add(type);
            }
        }

        #region Configs

        private void LoadItemConfig()
        {
            IniFile ini = new IniFile(@"./itemdata.xumb");
            string saveitems = ini.IniReadValue("ItemData", "Items");
            string[] itemdatas = saveitems.Split(';');
            foreach (string s in itemdatas)
            {
                if (s != null && s.Length > 2)
                {
                    string[] configs = s.Split(',');
                    AddItemViewItem(configs[0], Convert.ToBoolean(configs[1]), Convert.ToBoolean(configs[2]));
                }
            }
        }

        private void SaveItems()
        {
            string savestring = null;
            foreach (ListViewItem i in itemView.Items)
            {
                string itemname = i.Text;
                string pick = i.SubItems[1].Text;
                string sell = i.SubItems[2].Text;
                savestring += string.Format("{0},{1},{2};", itemname, pick, sell);
            }
            if (savestring != null)
            {
                IniFile ini = new IniFile(@"./itemdata.xumb");
                ini.IniWriteValue("ItemData", "Items", savestring);
            }
        }


        private void SaveMinPlusAndSlvI()
        {
            IniFile ini = new IniFile(@"./itemdata.xumb");
            ini.IniWriteValue("ItemData", "Plus", AI.plusSave.ToString());
            ini.IniWriteValue("ItemData", "SlvI", AI.slviSave.ToString());
            ini.IniWriteValue("ItemData", "MaxRange", AI.MaxRange.ToString());
            ini.IniWriteValue("ItemData", "UsePet", AI.UsePet.ToString());
        }

        private void LoadMinPlusAndSlvI()
        {
            IniFile ini = new IniFile(@"./itemdata.xumb");
            int minPlus = Convert.ToInt32(ini.IniReadValue("ItemData", "Plus"));
            int minSlvI = Convert.ToInt32(ini.IniReadValue("ItemData", "SlvI"));
            bool usePet = Convert.ToBoolean(ini.IniReadValue("ItemData", "UsePet"));
            int maxRange = Convert.ToInt32(ini.IniReadValue("ItemData", "MaxRange"));
            plusDropList.SelectedIndex = minPlus - 1;
            slviDropList.SelectedIndex = minSlvI - 1;
            atkwithPet.Checked = usePet;
            maxbotRange.Text = maxRange.ToString();
        }

        private void AddItemViewItem(string itemname, bool pick, bool sell)
        {
            ListViewItem exist = CheckItemViewItem(itemname);

            if (exist != null)
            {
                if (!pick)
                    exist.BackColor = Color.OrangeRed;
                if (pick && !sell)
                    exist.BackColor = Color.Orange;
                if (pick && sell)
                    exist.BackColor = Color.DarkOrange;

                exist.SubItems[1].Text = pick.ToString();
                exist.SubItems[1].Tag = pick;

                exist.SubItems[2].Text = sell.ToString();
                exist.SubItems[2].Tag = sell;
            }
            else
            {
                ListViewItem item = new ListViewItem(itemname);
                ListViewItem.ListViewSubItem sub = new ListViewItem.ListViewSubItem();
                sub.Text = pick.ToString();
                sub.Tag = pick;
                item.SubItems.Add(sub);
                sub = new ListViewItem.ListViewSubItem();
                sub.Text = sell.ToString();
                sub.Tag = sell;
                item.SubItems.Add(sub);

                if (!pick)
                    item.BackColor = Color.OrangeRed;
                if (pick && !sell)
                    item.BackColor = Color.Orange;
                if (pick && sell)
                    item.BackColor = Color.DarkOrange;

                itemView.Items.Add(item);
            }

            SaveItems();
            UpdateItemStrings();
        }

        private void UpdateItemStrings()
        {
            AI.DoNotSell.Clear();
            AI.DoNotPick.Clear();
            foreach (ListViewItem i in itemView.Items)
            {
                string name = i.Text;

                if (!(bool)(i.SubItems[1].Tag))
                {
                    AI.DoNotPick.Add(name);
                }
                if (!(bool)(i.SubItems[2].Tag))
                {
                    AI.DoNotSell.Add(name);
                }
            }
        }

        private ListViewItem CheckItemViewItem(string name)
        {
            ListViewItem item = null;

            foreach (ListViewItem i in itemView.Items)
            {
                if (i.Text.ToLower() == name.ToLower())
                    item = i;
            }

            return item;
        }

        private void plusDropList_SelectedIndexChanged(object sender, EventArgs e)
        {
            AI.plusSave = plusDropList.SelectedIndex + 1;
            SaveMinPlusAndSlvI();
        }

        private void slviDropList_SelectedIndexChanged(object sender, EventArgs e)
        {
            AI.slviSave = slviDropList.SelectedIndex + 1;
            SaveMinPlusAndSlvI();
        }

        private void LoadMonsters()
        {
            IniFile ini = new IniFile(@"./monsterdata.xumb");
            string ignoreMonsters = ini.IniReadValue("MonsterData", "Monsters");
            string[] monsterdatas = ignoreMonsters.Split(';');
            foreach (string s in monsterdatas)
            {
                if (s != null && s.Length > 2)
                {
                    string[] configs = s.Split(',');
                    AddMonsterViewItem(configs[0], Convert.ToBoolean(configs[1]));
                }
            }
        }

        private void SaveMonsters()
        {
            string savestring = null;
            foreach (ListViewItem i in monsterView.Items)
            {
                string monstername = i.Text;
                string attack = i.SubItems[1].Text;
                savestring += string.Format("{0},{1};", monstername, attack);
            }
            if (savestring != null)
            {
                IniFile ini = new IniFile(@"./monsterdata.xumb");
                ini.IniWriteValue("MonsterData", "Monsters", savestring);
            }
        }
        private ListViewItem CheckMonsterViewItem(string name)
        {
            ListViewItem item = null;

            foreach (ListViewItem i in monsterView.Items)
            {
                if (i.Text.ToLower() == name.ToLower())
                    item = i;
            }

            return item;
        }

        private void AddMonsterViewItem(string name, bool attack)
        {
            ListViewItem exist = CheckMonsterViewItem(name);

            if (exist != null)
            {
                if (!attack)
                    exist.BackColor = Color.OrangeRed;
                else
                    exist.BackColor = Color.Orange;

                exist.SubItems[1].Text = attack.ToString();
                exist.SubItems[1].Tag = attack;
            }
            else
            {
                ListViewItem item = new ListViewItem(name);
                ListViewItem.ListViewSubItem sub = new ListViewItem.ListViewSubItem();
                sub.Text = attack.ToString();
                sub.Tag = attack;
                item.SubItems.Add(sub);

                if (!attack)
                    item.BackColor = Color.OrangeRed;
                else
                    item.BackColor = Color.Orange;

                monsterView.Items.Add(item);
            }

            SaveMonsters();
            UpdateMonsterStrings();
        }

        private void UpdateMonsterStrings()
        {
            AI.DoNotAttack.Clear();
            foreach (ListViewItem i in monsterView.Items)
            {
                string name = i.Text;

                if (!(bool)(i.SubItems[1].Tag))
                {
                    AI.DoNotAttack.Add(name);
                }
            }
        }

        #endregion

        private void InitializeInjection(System.Diagnostics.Process p, string DllPath)
        {
            string sError = String.Empty;
            if (!Inject.DoInject(p, DllPath, out sError))
            {
                MessageBox.Show("The following error occured while injecting the \n" +
                    "dll into the application: \n" +
                    sError);
                this.Close();
            }
        }

        private void InitializePipe()
        {
            this.PipeClient = new PipeClient();
            this.PipeClient.MessageReceived +=
                new PipeClient.MessageReceivedHandler(pipeClient_MessageReceived);

            System.Threading.Thread.Sleep(1000);
            this.PipeClient.PipeName = "\\\\.\\pipe\\Test";
            this.PipeClient.Connect();
        }

        void pipeClient_MessageReceived(byte[] message)
        {
            try
            {
                this.Invoke(new PipeClient.MessageReceivedHandler(DisplayReceivedMessage),
                    new object[] { message });
            }
            catch
            {
            }
        }

        void DisplayReceivedMessage(byte[] message)
        {
            if (Logging && message.Length > 4)
            {
                byte[] data = new byte[message.Length - 1];
                for (int i = 0; i < message.Length - 1; i++)
                {
                    data[i] = message[i + 1];
                }
                List<Packet> Packets = PacketParser.ParsedPackets(data, data.Length, Client.EncryptKey());
                foreach (Packet p in Packets)
                {
                    PacketIds id = (PacketIds)p.ReadShort();
                    string Direction = "Client -> Server";
                    if (message[0] == 0x0E)
                        Direction = "Server -> Client";
                    ListViewItem item1 = new ListViewItem(id.ToString());
                    item1.SubItems.Add(p.GetBuffer().Length.ToString());
                    item1.SubItems.Add(Direction);
                    item1.Tag = p.GetBuffer();

                    if (logPackets == LogPackets.All)
                        listView1.Items.Add(item1);
                    else if (logPackets == LogPackets.Send && Direction == "Client -> Server")
                        listView1.Items.Add(item1);
                    else if (logPackets == LogPackets.Recv && Direction == "Server -> Client")
                        listView1.Items.Add(item1);
                }
            }
            //LoadHexViewer(message);
        }

        private void LoadHexViewer(byte[] data)
        {
            if (hexBox.ByteProvider != null)
            {
                IDisposable byteProvider = hexBox.ByteProvider as IDisposable;
                if (byteProvider != null)
                    byteProvider.Dispose();
                hexBox.ByteProvider = null;
            }
            hexBox.ByteProvider = new Be.Windows.Forms.DynamicByteProvider(data);
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    PipeClient.Send(new byte[] { 0x00, 0x00, 0x01, 0x00, 0x05 });
        //}

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.FocusedItem != null)
            {
                byte[] data = (byte[])listView1.FocusedItem.Tag;
                LoadHexViewer(data);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            logPackets = (LogPackets)comboBox1.SelectedIndex;
            if (logPackets != LogPackets.None)
                Logging = true;
            else
                Logging = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
        }

        private int LastItemAmount = 0;

        private void UpdateCharacterStatus()
        {
            try
            {
                nameLabel.Text = string.Format("Name: {0}", Client.GetPlayer().Name);
                hpLabel.Text = string.Format("Health: {0}/{1}", Client.GetPlayer().CurHealth, Client.GetPlayer().MaxHealth);
                mpLabel.Text = string.Format("Mana: {0}/{1}", Client.GetPlayer().CurMana, Client.GetPlayer().MaxMana);
                zerkLabel.Text = string.Format("Chi Bars: {0}/5", Client.GetPlayer().ZerkBars);
                mapLabel.Text = string.Format("Map: {0} {1}, {2}", Client.GetPlayer().mapEnum.ToString(), Client.GetPlayer().PositionX, Client.GetPlayer().PositionY);

                if (lastExp == 0)
                    lastExp = Client.GetPlayer().CurExp;


                if (LastItemAmount != Client.GetPlayer().Items.Count)
                {
                    LoadItems();
                    LastItemAmount = Client.GetPlayer().Items.Count;
                }
            }
            catch
            {
            }
        }

        private void LoadItems()
        {
            treeView1.Nodes.Clear();

            List<Item> items = Client.GetPlayer().Items;
            foreach (Item i in items)
            {
                TreeNode Item = null;
                string refid = string.Format("wRef: {0}", i.wRefID);
                TreeNode nodeRef = new TreeNode(refid);
                string visualid = string.Format("VisualID: {0}", i.VisualID);
                TreeNode nodeVisual = new TreeNode(visualid);
                string btype = string.Format("bType: {0}", i.bType);
                TreeNode nodeType = new TreeNode(btype);
                string bkind = string.Format("bKind: {0}", i.bKind);
                TreeNode nodeKind = new TreeNode(bkind);
                string address = string.Format("Address: {0}", i.Address.ToString("X2"));
                TreeNode nodeAddress = new TreeNode(address);
                string id = string.Format("ItemID: {0}", i.ItemID);
                TreeNode nodeId = new TreeNode(id);
                if (i.bType == 25)
                {
                    string imbueStat = string.Format("ImbueStat: {0}", i.ImbueStat);
                    TreeNode ImbueStat = new TreeNode(imbueStat);
                    Item = new TreeNode(i.ItemName, new TreeNode[] { nodeRef, nodeVisual, nodeType, nodeKind, nodeAddress,nodeId, ImbueStat });
                }
                else
                    Item = new TreeNode(i.ItemName, new TreeNode[] { nodeRef, nodeVisual, nodeType, nodeKind, nodeAddress, nodeId });

                Item.Tag = i.Address;
                treeView1.Nodes.Add(Item);
            }
        }

        private List<Item> GetStones(string name, bool all, ImbueStat stat)
        {
            List<Item> items = null;

            if (!all)
                items = Client.GetPlayer().Items.Where(x => x.ItemName == name && x.ImbueStat != stat).ToList();
            else
                items = Client.GetPlayer().Items.Where(x => x.ItemName.ToLower().Contains(name) && x.bType == 25 && x.ImbueStat != stat).ToList();
            return items;
        }

        private List<Item> GetStones(string name, bool all)
        {
            List<Item> items = null;

            if (!all)
                items = Client.GetPlayer().Items.Where(x => x.ItemName == name).ToList();
            else
                items = Client.GetPlayer().Items.Where(x => x.bType == 25 && x.bKind == 1).ToList();
            return items;
        }

        private List<Item> GetAllStones()
        {
            List<Item> items = null;
            items = Client.GetPlayer().Items.Where(x => x.bType == 25 && !x.ItemName.Contains("Best")).ToList();
            return items;
        }

        private List<Item> GetAllChest2()
        {
            List<Item> items = null;
            items = Client.GetPlayer().Items.Where(x => !x.ItemName.Contains("Best") && x.wRefID != 22203 && x.wRefID != 20272 && x.wRefID != 22205 && x.wRefID != 22471 && x.wRefID != 20661 && x.wRefID != 23063 && x.wRefID != 23024).ToList();
            return items;
        }


        private List<Item> GetAllItems()
        {
            List<Item> items = null;
            items = Client.GetPlayer().Items.Where(x => !x.ItemName.Contains("Best") && !x.ItemName.Contains("Tag") && !x.ItemName.Contains("Ancient") && !x.ItemName.Contains("Mastery(R)") && x.ItemName != "Salt Stone").ToList();
            return items;
        }

        long lastExp = 0;
        long gainedExp = 0;
        int ticks = 0;

        private void updateCharacterTimer_Tick(object sender, EventArgs e)
        {
            if (Client != null)
            {
                UpdateCharacterStatus();
                ticks++;
                if (ticks == 60)
                {
                    gainedExp = Client.GetPlayer().CurExp - lastExp;
                    lastExp = Client.GetPlayer().CurExp;
                    xpLabel.Text = string.Format("XP/MIN: {0:#,#}", gainedExp);
                    string title = string.Format("{0}   XP/MIN: {1:#,#}     XP/HOUR: {2:#,#}", Client.GetPlayer().Name, gainedExp, gainedExp * 60);
                    this.Text = title;
                    ticks = 0;
                }
            }
        }

        private void combineTimer_Tick(object sender, EventArgs e)
        {
            List<Item> stones = GetStones(combineStones, true, toStat);

            if (stones.Count == 0 || !PipeClient.Connected || Client == null)
            {
                combineTimer.Enabled = false;
                return;
            }

            foreach (Item i in stones)
            {
               // Packet d = Packet.Encrypt(PacketManager.SendCombineItem(i), Client.EncryptKey());
               // PipeClient.Send(d.GetBuffer());
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (toStat != ImbueStat.None && combineStones.Length > 0)
            {
                combineTimer.Enabled = true;
            }
            else
                MessageBox.Show("CANNOT COMBINE WITHOUT SELECTED ITEMS");
        }

        private void treeView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (treeView1.SelectedNode != null)
            {
                try
                {
                    int id = Convert.ToInt32(treeView1.SelectedNode.Tag);
                    Item i = Client.GetItem(id);
                    if (i.bType <= 7)
                    {
                        DialogResult result = MessageBox.Show("Do you want to select this item to be imbue item?", "Test", MessageBoxButtons.OKCancel);
                        if (result == System.Windows.Forms.DialogResult.OK)
                        {
                            ToBeImbued = i;
                            label6.Text = string.Format("Imbue to item: {0}", ToBeImbued.ItemName);
                        }
                    }
                    else if (i.bType == 19)
                    {
                        DialogResult result = MessageBox.Show("Do you want to open this item?", "Test", MessageBoxButtons.OKCancel);
                        if (result == System.Windows.Forms.DialogResult.OK)
                        {
                            ToBeOpened = i;
                            label19.Text = string.Format("Open item: {0}", ToBeOpened.ItemName);
                        }
                    }
                }
                catch
                {
                }
            }

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox2.SelectedIndex)
            {
                case 0:
                    useOnly = ImbueItems.Stones;
                    label7.Text = string.Format("Resources Left: {0}", GetStones("Black Stone", false).Count);
                    break;
                case 1:
                    useOnly = ImbueItems.Crystals;
                    label7.Text = string.Format("Resources Left: {0}", GetStones("Black Crystal", false).Count);
                    break;
                case 2:
                    useOnly = ImbueItems.Jewels;
                    label7.Text = string.Format("Resources Left: {0}", GetStones("Black Jewel", false).Count);
                    break;
                case 3:
                    useOnly = ImbueItems.All;
                    label7.Text = string.Format("Resources Left: {0}", GetStones(null, true).Count);
                    break;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int.TryParse(textBox1.Text, out stopAt);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (ToBeImbued != null)
            {
                if (GetStones(null, true).Count > 0)
                {
                    timer2.Enabled = true;
                }
                else
                {
                    MessageBox.Show("NOT ENUF IMBUEITEMS");
                }
            }
            else
                MessageBox.Show("SELECT ITEM PLX");
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (ToBeImbued != null)
            {
                int adr = ToBeImbued.Address;
                ToBeImbued = Client.GetItem(adr);

                if (ToBeImbued.Plus < stopAt)
                {
                    List<Item> stones = null;
                    switch (useOnly)
                    {
                        case ImbueItems.Stones:
                            stones = GetStones("Black Stone", false);
                            break;

                        case ImbueItems.Crystals:
                            stones = GetStones("Black Crystal", false);
                            break;

                        case ImbueItems.Jewels:
                            stones = GetStones("Black Jewel", false);
                            break;

                        case ImbueItems.All:
                            stones = GetStones(null, true);
                            break;
                    }

                    label7.Text = string.Format("Resources Left: {0}", stones.Count);
                    label6.Text = string.Format("Imbue to item: {0}", ToBeImbued.ItemName);

                    if (stones.Count > 0)
                    {
                        //Packet d = Packet.Encrypt(PacketManager.SendImbueItem(ToBeImbued, stones[0]), Client.EncryptKey());
                        //PipeClient.Send(d.GetBuffer());
                    }
                    else
                        timer2.Enabled = false;
                }
                else
                {
                    timer2.Enabled = false;
                    MessageBox.Show("IMBUE BOT DONE");
                }
            }
            else
                timer2.Enabled = false;
        }

        private void startBtn_Click(object sender, EventArgs e)
        {
            AI.AITimer.Enabled = !AI.AITimer.Enabled;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (blockPing.Checked)
                PipeClient.Send(new byte[] { 0x00 });
        }

        private void addItemButton_Click(object sender, EventArgs e)
        {
            AddItemForm f = new AddItemForm();
            DialogResult result = f.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                string itemname = f.ItemName;
                bool pick = f.Pick;
                bool sell = f.Sell;
                AddItemViewItem(itemname, pick, sell);
            }
        }

        private void addMonsterButton_Click(object sender, EventArgs e)
        {
            AddMonsterForm f = new AddMonsterForm();
            DialogResult result = f.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                string monstername = f.MonsterName;
                bool attack = f.Attack;
                AddMonsterViewItem(monstername, attack);
            }
        }

        private void atkwithPet_CheckedChanged(object sender, EventArgs e)
        {
            AI.UsePet = atkwithPet.Checked;
            SaveMinPlusAndSlvI();
        }

        private void maxbotRange_TextChanged(object sender, EventArgs e)
        {
            int range;
            if (!int.TryParse(maxbotRange.Text, out range))
                MessageBox.Show("USE ONLY NUMBERS");
            else
                AI.MaxRange = range;

            SaveMinPlusAndSlvI();
        }

        private void useWayPoints_CheckedChanged(object sender, EventArgs e)
        {
            AI.UseWayPoints = useWayPoints.Checked;
        }

        private void removeWayPoints_Click(object sender, EventArgs e)
        {
            if (Client.GetPlayer() != null)
            {
                Client.WayPoints.Clear();
                wayPointList.Items.Clear();
            }
        }

        private void addWayPointBtn_Click(object sender, EventArgs e)
        {
            if (Client.GetPlayer() != null)
            {
                wayPointList.Items.Add(string.Format("X: {0} Y: {1}", Client.GetPlayer().PositionX, Client.GetPlayer().PositionY));
                Client.WayPoints.Enqueue(new float[] { Client.GetPlayer().PositionX, Client.GetPlayer().PositionY });
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox3.SelectedIndex)
            {
                case 0:
                    combineStones = "red";
                    break;

                case 1:
                    combineStones = "white";
                    break;
                    
                case 2:
                    combineStones = "black";
                    break;

                case 3:
                    combineStones = "dragon";
                    break;
            }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox4.SelectedItem != null)
            {
                toStat = (ImbueStat)comboBox4.SelectedItem;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 20, 0 crash
            // 14, 0 rebirth
            // 12, 0 sit
            // 9, 0 jump
            // 7, 0 block
            // 6, 0 hit
            // 5, 0 die
            // 5, 1 die loop
            // 4, 1 hit
            // 3, 0 walk, 1 = run
           // Packet p = Packet.Encrypt(new Packet(PacketManager.SendCommand(20, 0)), Client.EncryptKey());
          //  PipeClient.Send(p.GetBuffer());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            pkListView.Items.Clear();
            List<Pet> Pets = Client.BattleList.GetPets();
            foreach (Pet p in Pets)
            {
                ListViewItem i = new ListViewItem("PET " + p.Name);
                i.Tag = p;
                pkListView.Items.Add(i);
            }

            List<Player> Players = Client.BattleList.GetPlayers();
            foreach (Player p in Players)
            {
                ListViewItem i = new ListViewItem("PLAYER " + p.Name);
                i.Tag = p;
                pkListView.Items.Add(i);
            }
        }

        private void pkListView_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (pkListView.SelectedItems.Count != 0)
            {
                foreach (ListViewItem i in pkListView.SelectedItems)
                {
                    pkListView.Items.Remove(i);
                    pkListView2.Items.Add(i);
                }
            }
        }

        private void pkListView2_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (pkListView2.SelectedItems.Count != 0)
            {
                foreach (ListViewItem i in pkListView2.SelectedItems)
                {
                    pkListView2.Items.Remove(i);
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (pkListView2.Items.Count > 0)
            {
                pkTimer.Enabled = !pkTimer.Enabled;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            List<Player> Targets = new List<Player>();
            foreach (Player p in Client.BattleList.GetPlayers())
            {
                if (p.GuildName != "ÐevilRjec†")
                {
                    Targets.Add(p);
                }
            }

            foreach (Player p in Targets)
            {
                for (int i = 0; i < Targets.Count; i++)
                {
                    if (p != Targets[i])
                    {
                        //Packet atk1 = Packet.Encrypt(new Packet(PacketManager.SendPKAttack1(p, Targets[i])), Client.EncryptKey());
                        //PipeClient.Send(atk1.GetBuffer());

                       // Packet atk2 = Packet.Encrypt(new Packet(PacketManager.SendPKAttack2(p, Targets[i])), Client.EncryptKey());
                       // PipeClient.Send(atk2.GetBuffer());
                    }
                }
            }

            //if (pkListView2.Items.Count > 0)
            //{
            //    foreach (ListViewItem i in pkListView2.Items)
            //    {
            //        if (i.Tag is Player)
            //        {
            //            Player a = i.Tag as Player;

            //            Packet atk1 = Packet.Encrypt(new Packet(PacketManager.SendPKAttack1(a)), Client.EncryptKey());
            //            PipeClient.Send(atk1.GetBuffer());

            //            Packet atk2 = Packet.Encrypt(new Packet(PacketManager.SendPKAttack2(a)), Client.EncryptKey());
            //            PipeClient.Send(atk2.GetBuffer());
            //        }
            //        if (i.Tag is Pet)
            //        {
            //            Pet a = i.Tag as Pet;

            //            Packet atk1 = Packet.Encrypt(new Packet(PacketManager.SendPKPetAttack1(a)), Client.EncryptKey());
            //            PipeClient.Send(atk1.GetBuffer());

            //            Packet atk2 = Packet.Encrypt(new Packet(PacketManager.SendPKPetAttack2(a)), Client.EncryptKey());
            //            PipeClient.Send(atk2.GetBuffer());
            //        }
            //    }
            //}
            //else
            //    pkTimer.Enabled = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            titleStrings.Enabled = !titleStrings.Enabled;
            descStrings.Enabled = !descStrings.Enabled;
            shopTitleTimer.Enabled = !shopTitleTimer.Enabled;
            curtitleLine = 0;
            curdescLine = 0;
            if (shopTitleTimer.Enabled)
                button7.Text = "Stop";
            else
                button7.Text = "Start";
        }

        int curtitleLine = 0;
        int curdescLine = 0;
        private void shopTitleTimer_Tick(object sender, EventArgs e)
        {
            if (titleStrings.Lines.Length > 0 && descStrings.Lines.Length > 0)
            {
                string title = titleStrings.Lines[curtitleLine];
                if (title.Length > 19)
                    title = title.Remove(19);
                if (curtitleLine < titleStrings.Lines.Length - 1)
                    curtitleLine++;
                else
                    curtitleLine = 0;

                string desc = descStrings.Lines[curdescLine];
                if (desc.Length > 39)
                    desc = desc.Remove(39);
                if (curdescLine < descStrings.Lines.Length - 1)
                    curdescLine++;
                else
                    curdescLine = 0;

                //Packet changeInfos = Packet.Encrypt(new Packet(PacketManager.SendChangeShopInfo(title, desc)), Client.EncryptKey());
                //PipeClient.Send(changeInfos.GetBuffer());
            }
            else
                shopTitleTimer.Enabled = false;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            int interval = 1000;
            if (int.TryParse(textBox2.Text, out interval))
            {
                shopTitleTimer.Interval = interval;
            }
            else
                MessageBox.Show("Not a number!");
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void boxOpenerTimer_Tick(object sender, EventArgs e)
        {
            if (ToBeOpened != null)
            {
                int left = Client.GetPlayer().ItemSlotsLeft;
                if (Client.GetPlayer().ItemSlotsLeft >= 10)
                {
                    // send open
                    //Packet open = Packet.Encrypt(new Packet(PacketManager.SendUseItem(ToBeOpened)), Client.EncryptKey());
                    //PipeClient.Send(open.GetBuffer());
                }
                else
                {
                   // boxOpenerTimer.Enabled = false;
                    List<Item> Items = GetAllChest2();

                    if (Items.Count > 0)
                    {
                        //Packet sell = Packet.Encrypt(new Packet(PacketManager.SendSellItem(Items[0])), AI.Client.EncryptKey());
                        //PipeClient.Send(sell.GetBuffer());
                        //Packet drop = Packet.Encrypt(new Packet(PacketManager.SendDropItem(Items[0], Client.GetPlayer(), (short)rand.Next(300, 430), (short)rand.Next(590, 700))), AI.Client.EncryptKey());
                        //PipeClient.Send(drop.GetBuffer());
                    }
                }
            }
            else
                boxOpenerTimer.Enabled = false;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            boxOpenerTimer.Enabled = !boxOpenerTimer.Enabled;
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            Packet p = new Packet(10);
            p.WriteHexString("1B 33 0B 00 01 01"); // pay exp to player, playerID
            p.WriteInt(43127267); // item id 
            p.WriteHexString("04");
            p.WriteInt(64714); // pet id
            Packet guildReq = Packet.Encrypt(p, AI.Client.EncryptKey());

            PipeClient.Send(guildReq.GetBuffer());
        }
    }
}
