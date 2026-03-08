using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Xiah_Packet_Editor
{
    public class PacketParser
    {
        public static List<Packet> ParsedPackets(byte[] Buffer, int BufferLength, byte CryptKey)
        {
            List<Packet> returnPackets = new List<Packet>();
            int curByte = 0;
            int maxByte = BufferLength;
            Packet buffer = new Packet(Buffer);
            buffer.Length = BufferLength;

            while (curByte < maxByte)
            {
                int parsedLength = buffer.ReadShort((curByte + 2)) + 4;
                if (parsedLength >= 1000)
                    break;
                if (curByte > maxByte)
                    break;

                byte[] parsed = buffer.ReadBytesFrom(curByte, parsedLength);
                curByte += parsedLength;
                if (parsed == null)
                    break;
                Packet Parsed = Packet.Decrypt(new Packet(parsed), CryptKey);
                Parsed.Length = parsedLength;

                returnPackets.Add(Parsed);
            }


            return returnPackets;
        }
    }
}
