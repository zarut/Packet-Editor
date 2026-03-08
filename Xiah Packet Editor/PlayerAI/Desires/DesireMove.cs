using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XiahApi.Objects;
using System.Threading;

namespace Xiah_Packet_Editor
{
    public class Desire_Move : BaseDesire
    {
        public Desire_Move() { }

        public override void ProcessDesire(object[] Params)
        {
            AI.CurrentDesire = this;
            AI.CurrentDesireParams = Params;

            float[] pos = (float[])Params[0];
            AI.Client.GetPlayer().PositionX = pos[0];
            AI.Client.GetPlayer().PositionY = pos[1];
            PipeClient c = (PipeClient)Params[1];

            // Packet SendStopMovement = Packet.Encrypt(new Packet(PacketManager.SendStopMoving(AI.Client.GetPlayer())), AI.Client.EncryptKey());
            // c.Send(SendStopMovement.GetBuffer());

            if (AI.Client.GetPlayer().GetPet() != null && AI.UsePet)
            {
                AI.Client.GetPlayer().GetPet().PositionX = AI.Client.GetPlayer().PositionX + 40;
                AI.Client.GetPlayer().GetPet().PositionY = AI.Client.GetPlayer().PositionY - 40;

                // Packet SendPetSTop = Packet.Encrypt(new Packet(PacketManager.SendPetStopMoving(AI.Client.GetPlayer().GetPet())), AI.Client.EncryptKey());
                // c.Send(SendPetSTop.GetBuffer());
            }

            //Memory.WriteInt32(c.Handle, Address.g_ZoomOut_Down, 1);

            Thread.Sleep(2000);

            AI.RaiseDesire(new Desire_Idle(), new object[] { });
        }
    }
}
