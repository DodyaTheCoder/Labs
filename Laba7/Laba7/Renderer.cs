using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using ComputeSharp;

namespace Laba7
{
    internal class Renderer
    {
        private static float cuntSize = 0.04f;

        public static Vector3 ApplyTrans(Vector3 vert, Vector3 location, Vector3 axis, float ang) {
            Quaternion rotator = Quaternion.CreateFromAxisAngle(axis, ang);
            vert = Vector3.Transform(vert, rotator);
            vert += location;

            return vert;
        }

        public static Vector3 ApplyTrans(Vector3 vert, Vector3 location, Quaternion rotator) {
            Vector3 returner = Vector3.Transform(vert, rotator);
            returner += location;

            return returner;
        }

        public static Vector3 ApplyTrans(Vector3 vert, Vector3 location, Quaternion rotator, Quaternion Arotator) {
            Vector3 returner = Vector3.Transform(vert, rotator);
            returner += location;
            returner = Vector3.Transform(returner, Arotator);

            return returner;
        }

        public static Vector2 ProjectPoint(Vector3 point, int ScreenW, int ScreenH, float f) {
            int x = (int)(ScreenW/2 + (point.X/point.Z)*f);
            int y = (int)(ScreenH/2 - (point.Y/point.Z)*f);

            return new(x, y);
        }

        public static Float3 BaryAllen(float x, float y, Vector2 a, Vector2 b, Vector2 c) {
            float d = (b.X - c.X)*(a.Y - c.Y) - (b.Y-c.Y)*(a.X-c.X);

            float w1 = ((b.X - c.X)*(y - c.Y) - (b.Y-c.Y)*(x-c.X))/d;
            float w2 = ((c.X - a.X)*(y - a.Y) - (c.Y-a.Y)*(x-a.X))/d;
            float w3 = 1 - w1 - w2;

            return new Float3(w1, w2, w3);
        }

        public static void DrawTextTriangle(Graphics g, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 uv1, Vector2 uv2, Vector2 uv3, float z1, float z2, float z3, float[] zBuff, byte[] texture, int textureW, int textureH, int textureStride, byte[] pixelBuff, int ScreenW, int ScreenH, bool kos = false) {
            int minX = Math.Max(0, (int)Math.Floor(Math.Min(p1.X, Math.Min(p2.X, p3.X))));
            int maxX = Math.Min(ScreenW-1, (int)Math.Ceiling(Math.Max(p1.X, Math.Max(p2.X, p3.X))));
            int minY = Math.Max(0, (int)Math.Floor(Math.Min(p1.Y, Math.Min(p2.Y, p3.Y))));
            int maxY = Math.Min(ScreenH-1, (int)Math.Ceiling(Math.Max(p1.Y, Math.Max(p2.Y, p3.Y))));

            float iz1 = 1 / z1;
            float iz2 = 1 / z2;
            float iz3 = 1 / z3;


            float u1z = uv1.X * iz1;
            float u2z = uv2.X * iz2;
            float u3z = uv3.X * iz3;

            float v1z = uv1.Y * iz1;
            float v2z = uv2.Y * iz2;
            float v3z = uv3.Y * iz3;

            Parallel.For(minY, maxY + 1, y => 
            {
                for (int x = minX; x < maxX; x++) {
                    float px = x + 0.5f; float py = y + 0.5f;

                    Vector3 Flash = BaryAllen(px, py, p1, p2, p3);

                    if (Flash.X >= 0 && Flash.Y >= 0 && Flash.Z >= 0) {
                        float InterpInvZ = Flash.X*iz1 + Flash.Y*iz2 + Flash.Z*iz3;
                        float InterpZ = 1 / InterpInvZ;

                        if (InterpInvZ > zBuff[x+y*ScreenW]) {
                            float InterpUZ = Flash.X*u1z + Flash.Y*u2z + Flash.Z*u3z;
                            float InterpVZ = Flash.X*v1z + Flash.Y*v2z + Flash.Z*v3z;

                            float u = InterpUZ*InterpZ;
                            float v = InterpVZ*InterpZ;

                            int TexX = Math.Clamp((int)(u*textureW),0,textureW-1);
                            int TexY = Math.Clamp((int)(v*textureH),0,textureH-1);

                            byte alpha = texture[(TexY*textureStride + TexX*4) + 3];

                            if (alpha != 0) {
                                int index = (y*ScreenW + x)*4;
                                pixelBuff[index+3] = alpha;
                                pixelBuff[index+2] = texture[(TexY*textureStride + TexX*4) + 2];
                                pixelBuff[index+1] = texture[(TexY*textureStride + TexX*4) + 1];
                                pixelBuff[index+0] = texture[(TexY*textureStride + TexX*4) + 0];

                                zBuff[x+y*ScreenW] = InterpInvZ;
                            }
                        }
                    }
                }
            });
        }

        public static void DrawTextTriangle(Graphics g, Vector2 p1, Vector2 p2, Vector2 p3, float z1, float z2, float z3, float[] zBuff, byte[] pixelBuff, int ScreenW, int ScreenH, Color col, bool kostil = false)
        {
            int minX = Math.Max(0, (int)Math.Floor(Math.Min(p1.X, Math.Min(p2.X, p3.X))));
            int maxX = Math.Min(ScreenW - 1, (int)Math.Ceiling(Math.Max(p1.X, Math.Max(p2.X, p3.X))));
            int minY = Math.Max(0, (int)Math.Floor(Math.Min(p1.Y, Math.Min(p2.Y, p3.Y))));
            int maxY = Math.Min(ScreenH - 1, (int)Math.Ceiling(Math.Max(p1.Y, Math.Max(p2.Y, p3.Y))));

            float iz1 = 1 / z1;
            float iz2 = 1 / z2;
            float iz3 = 1 / z3;

            //Vector3 f00 = BaryAllen(0, 0, p1, p2, p3);
            //Vector3 f10 = BaryAllen(1, 0, p1, p2, p3);
            //Vector3 f01 = BaryAllen(0, 1, p1, p2, p3);

            //float dxX = f10.X - f00.X;
            //float dyX = f01.X - f00.X;
            //float maxDistX = (float)Math.Sqrt(dxX * dxX + dyX * dyX);

            //float dxZ = f10.Z - f00.Z;
            //float dyZ = f01.Z - f00.Z;
            //float maxDistZ = (float)Math.Sqrt(dxZ * dxZ + dyZ * dyZ);

            Parallel.For(minY, maxY + 1, y =>
            {
                for (int x = minX; x < maxX; x++)
                {
                    float px = x + 0.5f; float py = y + 0.5f;

                    Vector3 Flash = BaryAllen(px, py, p1, p2, p3);

                    if (Flash.X >= 0 && Flash.Y >= 0 && Flash.Z >= 0)
                    {
                        float InterpInvZ = Flash.X * iz1 + Flash.Y * iz2 + Flash.Z * iz3;

                        if (InterpInvZ > zBuff[x + y*ScreenW])
                        {
                            //bool blacked = kostil ? Flash.X <= maxDistX : (Flash.X <= maxDistX || Flash.Z <= maxDistZ);

                            int index = (y*ScreenW + x) * 4;
                            pixelBuff[index + 3] = col.A;
                            pixelBuff[index + 2] = col.R;
                            pixelBuff[index + 1] = col.G;
                            pixelBuff[index + 0] = col.B;

                            zBuff[x + y*ScreenW] = InterpInvZ;
                        }
                    }
                }
            });
        }

        //public static void DrawTextTriangleWC(Graphics g, Vector2 p1, Vector2 p2, Vector2 p3, float z1, float z2, float z3, float[] zBuff, byte[] pixelBuff, int ScreenW, int ScreenH, Color col)
        //{
        //    int minX = Math.Max(0, (int)Math.Floor(Math.Min(p1.X, Math.Min(p2.X, p3.X))));
        //    int maxX = Math.Min(ScreenW - 1, (int)Math.Ceiling(Math.Max(p1.X, Math.Max(p2.X, p3.X))));
        //    int minY = Math.Max(0, (int)Math.Floor(Math.Min(p1.Y, Math.Min(p2.Y, p3.Y))));
        //    int maxY = Math.Min(ScreenH - 1, (int)Math.Ceiling(Math.Max(p1.Y, Math.Max(p2.Y, p3.Y))));

        //    float iz1 = 1 / z1;
        //    float iz2 = 1 / z2;
        //    float iz3 = 1 / z3;

        //    Vector3 f00 = BaryAllen(0, 0, p1, p2, p3);
        //    Vector3 f10 = BaryAllen(1, 0, p1, p2, p3);
        //    Vector3 f01 = BaryAllen(0, 1, p1, p2, p3);

        //    float dxX = f10.X - f00.X;
        //    float dyX = f01.X - f00.X;
        //    float maxDistX = (float)Math.Sqrt(dxX*dxX + dyX*dyX);

        //    float dxZ = f10.Z - f00.Z;
        //    float dyZ = f01.Z - f00.Z;
        //    float maxDistZ = (float)Math.Sqrt(dxZ*dxZ + dyZ*dyZ);

        //    float dxY = f10.Y - f00.Y;
        //    float dyY = f01.Y - f00.Y;
        //    float maxDistY = (float)Math.Sqrt(dxY*dxY + dyY*dyY);

        //    for (int y = minY; y < maxY; y++)
        //    {
        //        for (int x = minX; x < maxX; x++)
        //        {
        //            float px = x + 0.5f; float py = y + 0.5f;

        //            Vector3 Flash = BaryAllen(px, py, p1, p2, p3);

        //            if (Flash.X >= 0 && Flash.Y >= 0 && Flash.Z >= 0)
        //            {
        //                float InterpInvZ = Flash.X * iz1 + Flash.Y * iz2 + Flash.Z * iz3;

        //                if (InterpInvZ > zBuff[x + y*ScreenW])
        //                {
        //                    bool blacked = Flash.X <= maxDistX || Flash.Y <= maxDistY || Flash.Z <= maxDistZ;

        //                    int index = (y*ScreenW + x) * 4;
        //                    pixelBuff[index + 3] = (blacked ? Color.Black.A : col.A);
        //                    pixelBuff[index + 2] = blacked ? Color.Black.R : col.R;
        //                    pixelBuff[index + 1] = blacked ? Color.Black.G : col.G;
        //                    pixelBuff[index + 0] = blacked ? Color.Black.B : col.B;

        //                    zBuff[x + y*ScreenW] = InterpInvZ;
        //                }
        //            }
        //        }
        //    }
        //}

        public static (Vector3, Vector2) IntersectPlane(Vector3 InVert, Vector3 OutVert, Vector2 InUV, Vector2 OutUV, float nearplane) { 
            float t = (nearplane - InVert.Z)/(OutVert.Z - InVert.Z);

            Vector3 pos = InVert + (OutVert - InVert)*t;
            Vector2 UV = InUV + (OutUV - InUV)*t;

            return (pos, UV);
        }

        public static Vector3 IntersectPlaneWithoutText(Vector3 InVert, Vector3 OutVert, float nearplane) { 
            float t = (nearplane - InVert.Z)/(OutVert.Z - InVert.Z);

            Vector3 pos = InVert + (OutVert - InVert)*t;

            return pos;
        }
    }
}
