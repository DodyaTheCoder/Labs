using System;
using System.Collections.Generic;
using System.Text;

namespace Laba7
{
    internal class Chunk
    {
        private const float chunkHeight = 0.1f;

        public List<CubicMesh> objects = [];
        public byte x;
        public byte y;

        public Chunk(byte x, byte y, string chunkspath) {
            this.x = x;
            this.y = y;

            foreach (string line in File.ReadLines(Path.Combine(chunkspath, $"Chank_{y}_{x}.txt"))) {
                if (line != "") { 
                    string[] info = line.Split('_', StringSplitOptions.RemoveEmptyEntries);
                    float[] infoPar = new float[info.Length];
                    for (int i = 0; i < info.Length; i++) infoPar[i] = float.Parse(info[i], System.Globalization.CultureInfo.InvariantCulture);

                    objects.Add(new CubicMesh(new(infoPar[0]/300f+infoPar[2]/600f+x,chunkHeight/2,infoPar[1]/300f+infoPar[3]/600f-y), new(infoPar[2]/600f,chunkHeight/2f,infoPar[3]/600f), Color.Azure));

                    objects.Add(new CubicMesh(new(x+1,-2,y+1), new(1,2,1), Color.Silver));
                    objects.Add(new CubicMesh(new(x+1,chunkHeight+2,y+1), new(1,2,1), Color.Silver));
                }
            }
        }
    }
}
