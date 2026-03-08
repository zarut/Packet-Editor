using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XiahApi.Objects;

namespace Xiah_Packet_Editor
{/*
   public class PacketManager
    {
        public static byte[] SendChatMessage(bool IsPm, int TargetID, string Message, string TargetName)
        {
            Packet p = new Packet(0);
            p.WriteByte(Convert.ToByte(IsPm));
            p.WriteInt(TargetID);
            p.WriteString(Message);
            p.WriteString(TargetName);
      //      return p.GetWrittenBuffer(PacketIds.SendChatMessage);
        }

        public static Packet SendCombineItem(Item i)
        {
            Packet p = new Packet(20);
            p.WriteHexString("01 01");
            p.WriteInt((int)i.ItemID);
            p.WriteByte(i.Bag);
            p.WriteByte(i.Slot);
            return new Packet(p.GetWrittenBuffer(PacketIds.SendCombineItems));
        }

        public static Packet SendImbueItem(Item item, Item imbueitem)
        {
            Packet p = new Packet(20);
            p.WriteInt(35); // prairie general
            p.WriteInt((int)item.ItemID);
            p.WriteByte(item.Bag);
            p.WriteByte(item.Slot);
            p.WriteInt((int)imbueitem.ItemID);
            p.WriteByte(imbueitem.Bag);
            p.WriteByte(imbueitem.Slot);
            p.WriteInt((int)imbueitem.ItemID);
            p.WriteByte(imbueitem.Bag);
            p.WriteByte(imbueitem.Slot);
            p.WriteInt((int)imbueitem.ItemID);
            p.WriteByte(imbueitem.Bag);
            p.WriteByte(imbueitem.Slot);
            return new Packet(p.GetWrittenBuffer(PacketIds.SendAcceptImbueItem));
        }

        public static byte[] SendCommand(byte type, byte action)
        {
            Packet p = new Packet(200);
            p.WriteByte(type);
            p.WriteByte(action);
            p.WriteByte(0);
            p.WriteByte(0);
            return p.GetWrittenBuffer(PacketIds.SendCommand);
        }

        public static byte[] SendReinforceJewel()
        {
            Packet p = new Packet(200);
            p.WriteHexString("CA DA 39 03 01 07");
            p.WriteInt(49345177);
            p.WriteHexString("01 06");
            return p.GetWrittenBuffer(PacketIds.SendReinforceJewel);
        }

        public static byte[] SendChangeShopInfo(string title, string desc)
        {
            Packet p = new Packet(20);
            p.WriteString(title);
            p.WriteString(desc);
            return p.GetWrittenBuffer(PacketIds.SendChangeShopInfo);
        }

        public static byte[] SendPickItem(Item i, int map)
        {
            Packet p = new Packet(200);
            p.WriteInt(map);
            p.WriteInt(i.ID);
            p.WriteShort(i.PositionX);
            p.WriteShort(-i.PositionY);
            p.WriteByte((byte)i.PositionZ);
            p.WriteInt(i.ID);
            p.WriteShort(1);
            p.WriteShort(0);
            return p.GetWrittenBuffer(PacketIds.SendPickItem);
        }

        public static byte[] SendStopMoving(Player c)
        {
            Packet p = new Packet(20);
            p.WriteInt(c.ID);
            p.WriteShort(c.PositionX);
            p.WriteShort(-c.PositionY);
            p.WriteHexString("4E 00 0A");
            return p.GetWrittenBuffer(PacketIds.SendStopMoving);
        }

        public static byte[] SendPetStopMoving(Pet pet)
        {
            Packet p = new Packet(20);
            p.WriteInt(pet.ID);
            p.WriteShort(pet.PositionX);
            p.WriteShort(-pet.PositionY);
            p.WriteHexString("38 F4 00 00");
            return p.GetWrittenBuffer(PacketIds.SendPetStopMoving);
        }

        public static byte[] SendAttack1(Player ch, Monster m)
        {
            Packet p = new Packet(20);
            p.WriteHexString("01");
            p.WriteInt(ch.ID);
            p.WriteShort(m.PositionX);
            p.WriteShort(-m.PositionY);
            p.WriteByte(0);
            p.WriteHexString("03");
            p.WriteInt(m.ID - 50);
            p.WriteHexString("00");
            return p.GetWrittenBuffer(PacketIds.SendAttack1);
        }

        public static byte[] SendAttack2(Player ch, Monster m)
        {
            Packet p = new Packet(20);
            p.WriteHexString("01");
            p.WriteInt(ch.ID);
            p.WriteShort(m.PositionX);
            p.WriteShort(-m.PositionY);
            p.WriteByte(0);
            p.WriteHexString("03");
            p.WriteInt(m.ID);
            p.WriteHexString("00");
            return p.GetWrittenBuffer(PacketIds.SendAttack2);
        }

        public static byte[] SendPetAttack1(Pet ch, Monster m)
        {
            Packet p = new Packet(20);
            p.WriteHexString("04");
            p.WriteInt(ch.ID);
            p.WriteShort(m.PositionX);
            p.WriteShort(-m.PositionY);
            p.WriteByte(0);
            p.WriteHexString("03");
            p.WriteInt(m.ID - 50);
            p.WriteHexString("00");
            return p.GetWrittenBuffer(PacketIds.SendAttack1);
        }

        public static byte[] SendPetAttack2(Pet ch, Monster m)
        {
            Packet p = new Packet(20);
            p.WriteHexString("04");
            p.WriteInt(ch.ID);
            p.WriteShort(m.PositionX);
            p.WriteShort(-m.PositionY);
            p.WriteByte(0);
            p.WriteHexString("03");
            p.WriteInt(m.ID);
            p.WriteHexString("00");
            return p.GetWrittenBuffer(PacketIds.SendAttack2);
        }

        public static byte[] SendSellItem(Item i)
        {
            Packet p = new Packet(200);
            p.WriteInt(35); // npc id
            p.WriteInt((int)i.ItemID);
            p.WriteByte(i.Bag);
            p.WriteByte(i.Slot);
            return p.GetWrittenBuffer(PacketIds.SendSellItem);
        }

        public static byte[] SendRepairItem(Item i)
        {
            Packet p = new Packet(200);
            p.WriteInt((int)i.ItemID);
            p.WriteByte(i.Bag);
            p.WriteByte(i.Slot);
            return p.GetWrittenBuffer(PacketIds.SendRepairItem);
        }

        public static byte[] SendPKAttack1(Player ch, Player target)
        {
            Packet p = new Packet(20);
            p.WriteHexString("01");
            p.WriteInt(ch.ID);
            p.WriteShort(ch.PositionX);
            p.WriteShort(-ch.PositionY);
            p.WriteByte(0);
            p.WriteHexString("03");
            p.WriteInt(target.ID);
            p.WriteHexString("00");
            return p.GetWrittenBuffer(PacketIds.SendAttack1);
        }

        public static byte[] SendPKAttack2(Player ch, Player target)
        {
            Packet p = new Packet(20);
            p.WriteHexString("01");
            p.WriteInt(ch.ID);
            p.WriteShort(ch.PositionX);
            p.WriteShort(-ch.PositionY);
            p.WriteByte(0);
            p.WriteHexString("01");
            p.WriteInt(target.ID);
            p.WriteHexString("00");
            return p.GetWrittenBuffer(PacketIds.SendAttack2);
        }

        public static byte[] SendPKPetAttack1(Pet ch)
        {
            Packet p = new Packet(20);
            p.WriteHexString("04");
            p.WriteInt(ch.ID);
            p.WriteShort(ch.PositionX);
            p.WriteShort(-ch.PositionY);
            p.WriteByte(0);
            p.WriteHexString("03");
            p.WriteInt(ch.ID);
            p.WriteHexString("00");
            return p.GetWrittenBuffer(PacketIds.SendAttack1);
        }

        public static byte[] SendPKPetAttack2(Pet ch)
        {
            Packet p = new Packet(20);
            p.WriteHexString("04");
            p.WriteInt(ch.ID);
            p.WriteShort(ch.PositionX);
            p.WriteShort(-ch.PositionY);
            p.WriteByte(0);
            p.WriteHexString("04");
            p.WriteInt(ch.ID);
            p.WriteHexString("00");
            return p.GetWrittenBuffer(PacketIds.SendAttack2);
        }

        public static byte[] SendUseItem(Item i)
        {
            Packet p = new Packet(20);
            p.WriteByte(i.Bag);
            p.WriteByte(i.Slot);
            p.WriteInt((int)i.ItemID);
            return p.GetWrittenBuffer(PacketIds.SendUseItem);
        }

        public static byte[] SendDropItem(Item i, Player c, short x, short y)
        {
            Packet p = new Packet(20);
            p.WriteByte(i.Bag);
            p.WriteByte(i.Slot);
            p.WriteInt((int)i.ItemID);
            p.WriteShort(x);
            p.WriteShort(y);
            //p.WriteShort(c.PositionX);
            //p.WriteShort(c.PositionY); // -pos real
            p.WriteHexString("00 01 00 00 00");
            return p.GetWrittenBuffer(PacketIds.SendDropItem);
        }

        public static byte[] SendPartyRequest(int asker, int target, byte error)
        {
            Packet p = new Packet(20);
            p.WriteInt(asker);
            p.WriteInt(target); // targetID
            p.WriteByte(error); // accept
            p.WriteByte(0); // type
            return p.GetWrittenBuffer(PacketIds.SendPartyRequest);
        }

        public static byte[] SendPartyRequest2(int asker, int target, byte error)
        {
            Packet p = new Packet(20);
            p.WriteInt(asker);
            p.WriteInt(target); // targetID
            p.WriteByte(error); // accept
            p.WriteByte(0); // type
            return p.GetWrittenBuffer(PacketIds.SendAddToPartyRequest);
        }
    }*/
}
