using System;
using System.Collections.Generic;
using System.Text;

namespace Laba7
{
    internal class Chunk
    {
        private static Random rnd = new Random();

        private const float chunkHeight = 0.1f;

        public List<CubicMesh> objects = [];
        public byte x;
        public byte y;

        private CoinMesh DoCoin() {

        shita:

            float x = rnd.Next(0, 600);
            float y = rnd.Next(0, 600);
            x /= 300;
            y /= 300;

            foreach (var cube in objects) {
                if (Math.Abs(-cube.loc.X+x)-CoinMesh.radis < cube.fatness.X && Math.Abs(-cube.loc.Y+y)-CoinMesh.radis < cube.fatness.Z) {

                    goto shita;
                }
            }
            CoinMesh coin = new CoinMesh(new(x, 2 * CoinMesh.radis, y));
            return coin;
        }

        public Chunk(byte x, byte y, string chunkspath) {
            this.x = x;
            this.y = y;

            foreach (string line in File.ReadLines(Path.Combine(chunkspath, $"Chank_{y}_{x}.txt"))) {
                if (line != "") { 
                    string[] info = line.Split('_', StringSplitOptions.RemoveEmptyEntries);
                    float[] infoPar = new float[info.Length];
                    for (int i = 0; i < info.Length; i++) infoPar[i] = float.Parse(info[i], System.Globalization.CultureInfo.InvariantCulture);

                    objects.Add(new CubicMesh(new(infoPar[0]/300f+infoPar[2]/600f+x,chunkHeight/2,infoPar[1]/300f+infoPar[3]/600f+y), new(infoPar[2]/600f,chunkHeight/2f,infoPar[3]/600f), Color.Azure));
                }
            }

            objects.Add(new CubicMesh(new(x + 1, -2, y + 1), new(1, 2, 1), Color.Silver));
            objects.Add(new CubicMesh(new(x + 1, chunkHeight + 2, y + 1), new(1, 2, 1), Color.Silver));
            objects.Add(DoCoin());
            objects.Add(DoCoin());
        }
    }
}
