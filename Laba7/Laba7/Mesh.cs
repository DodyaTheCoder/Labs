using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace Laba7
{
    public class Mesh
    {
        public List<(Vector3, Vector3, Vector3, Vector2, Vector2, Vector2)> Triangles = [];

        public Vector3 inLocation = new Vector3(0, 0, 0);
        public Vector3 location = new Vector3(0,0,0);
        public float size = 1.0f;

        public Quaternion rotation = Quaternion.CreateFromAxisAngle(new Vector3(1,0,0), 0);

        public byte[] texture;
        public int TextureW;
        public int TextureH;
        public int TextureStride;
        public string Name = " ";

        public static Mesh ExtractMeshFromObj(string path, Bitmap texture, float s)
        {
            Mesh mesh = new();

            BitmapData textureData = texture.LockBits(new Rectangle(0, 0, texture.Width, texture.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            mesh.texture = new Byte[textureData.Stride * texture.Height];

            Marshal.Copy(textureData.Scan0, mesh.texture, 0, mesh.texture.Length);

            mesh.TextureStride = textureData.Stride;

            mesh.TextureH = texture.Height;
            mesh.TextureW = texture.Width;

            texture.UnlockBits(textureData);
            texture.Dispose();

            List<Vector3> vert = [];
            List<Vector2> uvs = [];

            foreach (string line in File.ReadLines(path))
            {
                if (line.StartsWith("v "))
                {
                    string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    vert.Add(new Vector3(
                        float.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture)*s,
                        float.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture)*s,
                        float.Parse(parts[3], System.Globalization.CultureInfo.InvariantCulture)*s));
                }
                else if (line.StartsWith("vt "))
                {
                    string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    uvs.Add(new Vector2(
                        float.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture),
                        1 - float.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture)));
                }
                else if (line.StartsWith("f "))
                {
                    string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length == 4)
                    {
                        int[] vI = new int[3];
                        int[] uvI = new int[3];

                        for (int i = 1; i <= 3; i++)
                        {
                            string[] Ies = parts[i].Split('/');

                            vI[i - 1] = int.Parse(Ies[0]) - 1;
                            uvI[i - 1] = int.Parse(Ies[1]) - 1;
                        }

                        mesh.Triangles.Add((vert[vI[0]], vert[vI[1]], vert[vI[2]], uvs[uvI[0]], uvs[uvI[1]], uvs[uvI[2]]));
                    }
                }
            }

            mesh.size = s;
            return mesh;
        }
    }
}
