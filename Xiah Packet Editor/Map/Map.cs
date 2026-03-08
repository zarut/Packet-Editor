using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XiahApi.Objects;
using System.IO;

namespace Xiah_Packet_Editor
{
    public class Map
    {
        public bool[,] WalkableTiles { get; set; }
        public int MapID { get; set; }
        public string Name { get; set; }

        public Map(string name, int id)
        {
            this.MapID = id;
            this.Name = name;
            if (MapID != 9 && MapID != 10 && MapID != 13 && MapID != 14) // maps we dont have maskes for yet..
                WalkableTiles = GetWalkableTiles(Name);
        }

        private bool[,] GetWalkableTiles(string MapName)
        {
            string fileName = string.Format("maskes/{0}_mask.xmm", MapName.ToLower());
            FileStream stream = new FileStream(@fileName, FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);

            int width = reader.ReadInt32();
            int heigh = reader.ReadInt32();
            bool[,] tiles = new bool[width, heigh];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < heigh; y++)
                {
                    tiles[x, y] = reader.ReadBoolean();
                }
            }

            return tiles;
        }

        public bool IsWalkableTile(float x, float y)
        {
            short X, Y;
            X = (short)x;
            Y = (short)-y;

            return WalkableTiles[X, Y];
        }
    }
}
