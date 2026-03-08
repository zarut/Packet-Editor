using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using XiahApi.Objects;

namespace Xiah_Packet_Editor
{
    public class Desire_RepairItems : BaseDesire
    {
        public Desire_RepairItems() { }

        public override void ProcessDesire(object[] Params)
        {
            AI.CurrentDesire = this;
            AI.CurrentDesireParams = Params;

            List<Item> Items = (List<Item>)Params[0];
            PipeClient c = (PipeClient)Params[1];

            float[] lastPosition = new float[2] { AI.Client.GetPlayer().PositionX, AI.Client.GetPlayer().PositionY };

          //  AI.Client.GetPlayer().PositionX = AI.Client.GetPlayer().Map.SafePosition[0];
          //  c.Character.PositionY = c.Character.Map.SafePosition[1];
         //   c.Caller.Stop(c.Character);
            Thread.Sleep(500);

            foreach (Item item in Items)
            {
                // Packet p = Packet.Encrypt(new Packet(PacketManager.SendRepairItem(item)), AI.Client.EncryptKey());
                //  c.Send(p.GetBuffer());
                Thread.Sleep(1500);
            }

            Items.Clear();

       //     c.Character.PositionX = lastPosition[0];
       //     c.Character.PositionY = lastPosition[1];
       //     c.Caller.Stop(c.Character);
            Thread.Sleep(500);

            AI.RaiseDesire(new Desire_Idle(), new object[] { });
        }
    }
}
