using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XiahApi.Objects;

namespace Xiah_Packet_Editor
{
    public class Log : EventArgs
    {
        public string String { get; set; }
        public Log(string log)
        {
            this.String = log;
        }
    }

    public class BaseAI
    {
        public Client Client;
        public BaseDesire CurrentDesire;
        public object[] CurrentDesireParams;
        public System.Timers.Timer AITimer;
        public int IdleTimer;

        public List<string> DoNotAttack = new List<string>();
        public List<string> DoNotSell = new List<string>();
        public List<string> DoNotPick = new List<string>();
        public int slviSave;
        public int plusSave;
        public int MaxRange;
        public bool UsePet;
        public bool UseWayPoints;

        public Monster Closest;
        public int IgnoreID;
        public Map Map;

        public BaseAI(Client client, int TimerInterval)
        {
            this.Client = client;
            this.AITimer = new System.Timers.Timer(TimerInterval);
            RaiseDesire(new Desire_Idle(), new object[] { });
        }

        public void RaiseDesire(BaseDesire desire, object[] Params)
        {
            if (desire != null && Params != null)
            {
                CurrentDesire = desire;
                CurrentDesireParams = Params;
                CurrentDesire.AI = this;
                CurrentDesire.ProcessDesire(Params);
            }
        }
    }
}