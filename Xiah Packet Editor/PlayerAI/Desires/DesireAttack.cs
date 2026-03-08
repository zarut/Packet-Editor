using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XiahApi.Objects;
using System.Threading;

namespace Xiah_Packet_Editor
{
    public class Desire_Attack : BaseDesire
    {
        public Desire_Attack() { }

        public override void ProcessDesire(object[] Params)
        {
            AI.CurrentDesire = this;
            AI.CurrentDesireParams = Params;

            Monster target = (Monster)Params[0];
            PipeClient c = (PipeClient)Params[1];
            Client client = (Client)Params[2];

            DateTime AttackTime = DateTime.Now;

            while (target.Alive && DateTime.Now <= AttackTime.AddSeconds(10))
            {
                //if (AI.Map != null && AI.Map.IsWalkableTile(target.PositionX, target.PositionY))
                //{
                //    AI.Client.GetPlayer().PositionX = (short)target.PositionX; // just warp
                //    AI.Client.GetPlayer().PositionY = (short)target.PositionY; // just warp 

                //    Packet SendStopMovement = Packet.Encrypt(new Packet(PacketManager.SendStopMoving(client.GetPlayer())), client.EncryptKey());
                //    c.Send(SendStopMovement.GetBuffer());
                //}
                //else if (AI.Map != null && AI.Map.IsWalkableTile(target.PositionX, target.PositionY))
                //{
                //    AI.Client.GetPlayer().PositionX = (short)target.PositionX; // just warp
                //    AI.Client.GetPlayer().PositionY = (short)target.PositionY; // just warp 

                //    Packet SendStopMovement = Packet.Encrypt(new Packet(PacketManager.SendStopMoving(client.GetPlayer())), client.EncryptKey());
                //    c.Send(SendStopMovement.GetBuffer());
                //}

                // c.Caller.Stop(AI.character); // send stop packet to server in order to update our position for realz
                //  Memory.WriteInt32(c.Handle, Address.g_ZoomOut_Down, 1); // so character wont be left behind screen :)

                if (client.GetPlayer().GetPet() != null && AI.UsePet)
                {
                    AI.Client.GetPlayer().GetPet().PositionX = AI.Client.GetPlayer().PositionX;
                    AI.Client.GetPlayer().GetPet().PositionY = AI.Client.GetPlayer().PositionY;

                    //Packet SendPetSTop = Packet.Encrypt(new Packet(PacketManager.SendPetStopMoving(client.GetPlayer().GetPet())), client.EncryptKey());
                    //c.Send(SendPetSTop.GetBuffer());

                    //Packet SendPetAttack2 = Packet.Encrypt(new Packet(PacketManager.SendPetAttack2(client.GetPlayer().GetPet(), target)), client.EncryptKey());
                    //c.Send(SendPetAttack2.GetBuffer());

                    Thread.Sleep(100);
                }

                if (!target.Alive)
                    break;

                //Packet SendAttack1 = Packet.Encrypt(new Packet(PacketManager.SendAttack1(client.GetPlayer(), target)), client.EncryptKey());
                //c.Send(SendAttack1.GetBuffer());

                //Packet SendAttack2 = Packet.Encrypt(new Packet(PacketManager.SendAttack2(client.GetPlayer(), target)), client.EncryptKey());
                //c.Send(SendAttack2.GetBuffer());

                Thread.Sleep(100);
            }

            //Packet SendAttack1 = Packet.Encrypt(new Packet(PacketManager.SendAttack1(client.GetPlayer(), target)), client.EncryptKey());
            //c.Send(SendAttack1.GetBuffer());

            //Packet SendAttack2 = Packet.Encrypt(new Packet(PacketManager.SendAttack2(client.GetPlayer(), target)), client.EncryptKey());
            //c.Send(SendAttack2.GetBuffer());

            if (AI.Closest != null)
                AI.IgnoreID = AI.Closest.ID;

            AI.Closest = null;
            AI.RaiseDesire(new Desire_Idle(), new object[] { });
        }
    }
}
