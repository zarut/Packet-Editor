using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XiahApi.Objects;
using System.Threading;
using System.Windows.Forms;

namespace Xiah_Packet_Editor
{
    public class PlayerAI : BaseAI
    {
        private Random random;
        private PipeClient PipeClient;
        private List<Map> Maps = new List<Map>();

        public PlayerAI(Client client, PipeClient pipeclient)
            : base(client, 500)
        {
            this.PipeClient = pipeclient;
            AITimer.Elapsed += new System.Timers.ElapsedEventHandler(PlayerEventThink);
            AITimer.Enabled = false;
            random = new Random();
        }

        private int waypointPosition = 0;

        void PlayerEventThink(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (CurrentDesire.GetType() == typeof(Desire_Idle))
            {
                if (IdleTimer > 1)
                    IdleTimer--;

                //if (Client.GetPlayer().ZerkBars == 5)
                //    Client.Caller.CastZerk(); // send castzerk

                if (Client.GetPlayer().LowDuraEquipment(30) != null && Client.GetPlayer().LowDuraEquipment(30).Count > 0)
                    RaiseDesire(new Desire_RepairItems(), new object[] { Client.GetPlayer().LowDuraEquipment(30), PipeClient });

                if (SellAbleItemsCount() >= 18)
                    RaiseDesire(new Desire_SellItems(), new object[] { Client.GetPlayer().Items, PipeClient });

                List<Item> VisibleItems = Client.BattleList.GetItems();
                foreach (Item i in VisibleItems)
                {
                    if (i.Name != "" || i.wRefID == 32216)
                    {
                        if (i.Alive && DoPickItem(i))
                        {
                            RaiseDesire(new Desire_PickItem(), new object[] { i, Client });
                        }
                    }
                }

                if (!GetVisibleMonsters() && Client.WayPoints.Count > 0 && UseWayPoints)
                {
                    if (waypointPosition > Client.WayPoints.Count)
                        waypointPosition = 0;
                    float[] position = Client.WayPoints.ToArray()[waypointPosition];
                    Client.GetPlayer().PositionX = position[0];
                    Client.GetPlayer().PositionY = position[1];

                    if (waypointPosition + 1 <= Client.WayPoints.Count - 1)
                        waypointPosition++;
                    else
                        waypointPosition = 0;

                    RaiseDesire(new Desire_Move(), new object[] { position, PipeClient });
                }
                else
                {
                    if (Closest != null)
                    {
                        RaiseDesire(new Desire_Attack(), new object[] { Closest, PipeClient, Client });
                    }
                }
            }
        }

        public int SellAbleItemsCount()
        {
            int returnInt = 0;

            foreach (Item item in Client.GetPlayer().Items)
            {
                bool found = false;

                if (item.Plus >= 3)
                    found = true;

                for (int i = 0; i < DoNotSell.Count; i++)
                {
                    if (item.ItemName.ToLower().Contains(DoNotSell[i]))
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    returnInt++;
                }
            }

            return returnInt;
        }

        public bool GetVisibleMonsters()
        {
            try
            {
                bool found = false;

                foreach (Monster m in Client.BattleList.GetMonsters(95, Client.GetPlayer()))
                {
                    if (!m.Alive || m.ID == IgnoreID)
                        continue;

                    if (!DoAddMonster(m))
                        continue;

                    if (Closest == null)
                    {
                        Closest = m;
                        found = true;
                        return found;
                    }
                    else
                    {
                        if (!Closest.Alive)
                        {
                            Closest = m;
                            found = true;
                            return found;
                        }
                        if (GetDistance(Client.GetPlayer().PositionX, Client.GetPlayer().PositionY, m.PositionX, m.PositionY) <= GetDistance(Client.GetPlayer().PositionX, Client.GetPlayer().PositionY, Closest.PositionX, Closest.PositionY))
                        {
                            Closest = m;
                            found = true;
                            return found;
                        }
                    }
                }

                return found;
            }
            catch
            {
                return false;
            }
        }

        private bool DoPickItem(Item item)
        {
            bool pick = true;

            for (int i = 0; i < DoNotPick.Count; i++)
            {
                if (item.Name.ToLower().Contains(DoNotPick[i].ToLower()))
                {
                    pick = false;
                    break;
                }
            }

            return pick;
        }

        private bool DoAddMonster(Monster m)
        {
            bool pick = true;

            for (int i = 0; i < DoNotAttack.Count; i++)
            {
                if (m.Name.ToLower().Contains(DoNotAttack[i].ToLower()))
                {
                    pick = false;
                    break;
                }
            }

            return pick;
        }

        private int GetDistance(float x, float y, float x2, float y2)
        {
            return (int)Math.Max(Math.Abs(x - x2), Math.Abs(y - y2));
        }
    }
}
