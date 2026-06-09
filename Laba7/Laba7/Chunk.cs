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
            float x;
            float y;

        shita:

            x = rnd.Next(1, 600);
            y = rnd.Next(1, 600);

            x /= 300;
            y /= 300;

            foreach (var cube in objects) {
                if (Math.Abs(-cube.loc.X+x+this.x)-CoinMesh.radis < cube.fatness.X && Math.Abs(-cube.loc.Z+y+this.y)-CoinMesh.radis < cube.fatness.Z) {
                    goto shita;
                }
            }
            CoinMesh coin = new CoinMesh(new(x+this.x, 2*CoinMesh.radis, y+this.y));
            return coin;
        }

        private async void Load(string chunkspath) { 
            var lines = File.ReadLinesAsync(Path.Combine(chunkspath, $"Chank_{y/2}_{x/2}.txt"));


            await foreach (string line in lines) {
                if (line != "") { 
                    string[] info = line.Split('_', StringSplitOptions.RemoveEmptyEntries);
                    float[] infoPar = new float[info.Length];
                    for (int i = 0; i < info.Length; i++) infoPar[i] = float.Parse(info[i], System.Globalization.CultureInfo.InvariantCulture);

                    objects.Add(new CubicMesh(new(infoPar[0]/300f+infoPar[2]/600f+x,chunkHeight/2,infoPar[1]/300f+infoPar[3]/600f+y), new(infoPar[2]/600f,chunkHeight/2f,infoPar[3]/600f), Color.Azure));
                }
            }
            objects.Add(DoCoin());
            objects.Add(DoCoin());
            objects.Add(new CubicMesh(new(x + 1, -0.1f, y + 1), new(1, 0.1f, 1),Color.FromArgb(255,(byte)(x*255f/3f),(byte)((3-x)*255f/3f),(byte)(y*255f/3f))));
            objects.Add(new CubicMesh(new(x + 1, chunkHeight + 0.1f, y + 1), new(1, 0.1f, 1), Color.FromArgb(255,(byte)(x*255f/3f),(byte)((3-x)*255f/3f),(byte)(y*255f/3f))));
        }

        public Chunk(int xs, int ys, string chunkspath) {
            x = (byte)(2*xs);
            y = (byte)(2*ys);
            if (xs < 0 || xs > 3 || ys < 0 || ys > 3);
            else {
                Load(chunkspath);
            }
        }
    }
}
