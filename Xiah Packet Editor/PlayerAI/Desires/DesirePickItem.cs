using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XiahApi.Objects;
using System.Threading;

namespace Xiah_Packet_Editor
{
    public class Desire_PickItem : BaseDesire
    {
        public Desire_PickItem() { }

        public override void ProcessDesire(object[] Params)
        {
            AI.CurrentDesire = this;
            AI.CurrentDesireParams = Params;

            Item i = (Item)Params[0];
            Client Client = (Client)Params[1];

            i.PositionX = Client.GetPlayer().PositionX;
            i.PositionY = Client.GetPlayer().PositionY;

            Memory.WriteInt32(Client.ProcessHandle, XiahApi.Addresses.Player.ToggleAttack1, 1);
            Memory.WriteInt32(Client.ProcessHandle, XiahApi.Addresses.Player.ToggleAttack2, 1);
            Memory.WriteInt32(Client.ProcessHandle, XiahApi.Addresses.Player.TargetType, i.Type);
            Memory.WriteInt32(Client.ProcessHandle, XiahApi.Addresses.Player.TargetID, (int)i.ID);

            Thread.Sleep(500);
            AI.RaiseDesire(new Desire_Idle(), new object[] { });
        }
    }
}
