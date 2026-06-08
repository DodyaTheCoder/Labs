using System.Drawing.Imaging;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ComputeSharp;

namespace Laba7
{
    public partial class Form1 : Form
    {

        private string ChunksPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "chunks");

        Random rnd = new Random();

        private float g = 0.001f;

        private int maxCoins = 1;
        private int coins = 0;

        private float Radisu = 0.01f;

        private Dictionary<Keys, bool> PressedKeys = new()
        {
            { Keys.W, false },
            { Keys.A, false },
            { Keys.S, false },
            { Keys.D, false },
            { Keys.Space, false },
            { Keys.ShiftKey, false },
            { Keys.Escape, false }
        };

        private float f = 500f;

        private Vector3 CameraLoc = new(1, 0.5f, 1);
        private Quaternion CameraRot = new(0, 0, 0, 1);

        private Vector3 CSpeedV = new(0, 0, 0);

        private float CSpeed = 0.025f;
        private float SMul = 5;
        private float MSensivity = 0.005f;

        
        Font fanta = new Font("Arial", 50, FontStyle.Bold);
        SolidBrush bruh = new SolidBrush(Color.Black);

        private GraphicsDevice dev;
        private ReadWriteTexture2D<float> gpuDBuff;
        private ReadWriteTexture2D<uint> gpuPBuff;

        private Point LastMouse;

        private bool SkipMouseMove = false;

        Point centerPoint;
        Point screenCenter;

        Bitmap frameBuff;
        byte[] pixelBuff;
        float[] depthBuff;

        private System.Windows.Forms.Timer renderTima;

        private Quaternion basicRot = Quaternion.CreateFromAxisAngle(new(1, 0, 0), (float)Math.PI / 30);
        private Quaternion Z90 = new(0, 1 / (float)Math.Sqrt(2), 0, 1 / (float)Math.Sqrt(2));

        private List<Mesh> MeshesToR = [];
        private List<Chunk> ChunksToR = [];
        //private List<CubicMesh> CubesToR = [];

        public int ScreenW;
        public int ScreenH;

        public bool NearestNigga = true;

        public float NearPlane = 0.005f;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            Cursor.Hide();

            ScreenW = Width;
            ScreenH = Height;

            frameBuff = new Bitmap(ScreenW, ScreenH);
            pixelBuff = new byte[frameBuff.Width * frameBuff.Height * 4];
            depthBuff = new float[frameBuff.Width * frameBuff.Height];

            gpuDBuff = dev.AllocateReadWriteTexture2D<float>(ScreenW, ScreenH);
            gpuPBuff = dev.AllocateReadWriteTexture2D<uint>(ScreenW, ScreenH);

            //MeshesToR.Add(Mesh.ExtractMeshFromObj("Car.obj", new Bitmap("CarTexture.png")));
            //MeshesToR[0].inLocation += new Vector3(0, 0, -3);
            //MeshesToR[0].rotation *= Quaternion.CreateFromAxisAngle(new Vector3(0, 1, 0), -30f * (float)Math.PI / 180f);
            //MeshesToR.Add(Mesh.ExtractMeshFromObj("Bake.obj", new Bitmap("Bake.png")));
            //MeshesToR[1].inLocation += new Vector3(0, -4, 0);
            //MeshesToR.Add(Mesh.ExtractMeshFromObj("untitled.obj", new Bitmap("uno.png"), 1));
            //MeshesToR[0].inLocation += new Vector3(0, 0, -7);
            //MeshesToR.Add(Mesh.ExtractMeshFromObj("Car.obj", new Bitmap("CarTexture.png"), 0.3f));
            //MeshesToR[1].location += new Vector3(-0.5f, 0, -6);
            //MeshesToR[1].rotation *= Quaternion.CreateFromAxisAngle(new Vector3(0, 1, 0), -210f * (float)Math.PI / 180f);
            //MeshesToR[1].Name = "car";

            ChunksToR.Add(new(0, 0, ChunksPath));

            centerPoint = new(ScreenW / 2, ScreenH / 2);
            screenCenter = PointToScreen(centerPoint);
            Cursor.Position = screenCenter;

            renderTima = new();
            renderTima.Interval = 1000 / 60;
            renderTima.Tick += (s, e) => Invalidate();
            renderTima.Tick += Form1_HandleMove;
            renderTima.Tick += MouseMove;
            renderTima.Tick += TickEv;
            renderTima.Start();
        }


        private void Form1_HandleMove(object sender, EventArgs e)
        {
            Vector3 MoveForward = Vector3.Transform(new(0, 0, 1), CameraRot);
            Vector3 MoveRight = Vector3.Transform(new(1, 0, 0), CameraRot);
            MoveForward.Y = 0;
            MoveRight.Y = 0;

            MoveForward = Vector3.Normalize(MoveForward);
            MoveRight = Vector3.Normalize(MoveRight);

            CSpeedV.X = 0;
            CSpeedV.Z = 0;
            CSpeedV.Y -= g;

            if (PressedKeys[Keys.W]) CSpeedV += MoveForward;
            if (PressedKeys[Keys.A]) CSpeedV -= MoveRight;
            if (PressedKeys[Keys.S]) CSpeedV -= MoveForward;
            if (PressedKeys[Keys.D]) CSpeedV += MoveRight;
            if (PressedKeys[Keys.Escape]) Environment.Exit(rnd.Next(2) == 0 ? 52 : 67);

            float lena = (float)Math.Sqrt(CSpeedV.X*CSpeedV.X + CSpeedV.Z*CSpeedV.Z);

            if (lena >= 0.0001f) { 
                float alena = 1/lena;
                float mul = CSpeed*(PressedKeys[Keys.ShiftKey] ? SMul : 1)*alena;

                CSpeedV.X *= mul;
                CSpeedV.Z *= mul;

                
                
            }
            TravelTo(CSpeedV);
        }

        private void TickEv(object sender, EventArgs e) {
            CoinMesh.yrot += CoinMesh.rotspeed/60;
            if (CoinMesh.yrot >= 2*Math.PI) { 
                CoinMesh.yrot -= 2*(float)Math.PI;
            }
        }

        private void TravelTo(Vector3 move) {
            foreach (var chunk in ChunksToR) { 
                for (int i = 0; i < chunk.objects.Count(); i++) { 
                    CubicMesh cube = chunk.objects[i];

                    Vector3 goida = -cube.loc+CameraLoc+move;
                    if (cube is CoinMesh && Math.Sqrt(2)*CoinMesh.radis > goida.Length()-Radisu) {
                        chunk.objects.Remove(cube);
                        i--;
                        coins++;
                        if (coins == maxCoins) Environment.Exit(rnd.Next(2) == 0 ? 52 : 67);
                        continue;
                    }
 
                    if (Math.Abs(goida.X)-Radisu < cube.fatness.X && Math.Abs(goida.Y)-Radisu < cube.fatness.Y && Math.Abs(goida.Z)-Radisu < cube.fatness.Z) {

                        (float val, byte num) huy;
                        if ((Math.Abs(goida.X)-Radisu)*cube.Afatness.X > (Math.Abs(goida.Y)-Radisu)*cube.Afatness.Y && (Math.Abs(goida.X)-Radisu)*cube.Afatness.X > (Math.Abs(goida.Z)-Radisu)*cube.Afatness.Z) move.X += Math.Sign(goida.X)*(cube.fatness.X-Math.Abs(goida.X)+Radisu);
                        else if ((Math.Abs(goida.Y)-Radisu)*cube.Afatness.Y > (Math.Abs(goida.X)-Radisu)*cube.Afatness.X && (Math.Abs(goida.Y)-Radisu)*cube.Afatness.Y > (Math.Abs(goida.Z)-Radisu)*cube.Afatness.Z) { move.Y += Math.Sign(goida.Y) * (cube.fatness.Y - Math.Abs(goida.Y) + Radisu); CSpeedV.Y = 0; }
                        else move.Z += Math.Sign(goida.Z)*(cube.fatness.Z-Math.Abs(goida.Z)+Radisu);


                    }
                }
            }

            CameraLoc += move;
        }

        private void MouseMove(object sender, EventArgs e)
        {
            int dX = Cursor.Position.X - screenCenter.X;
            int dY = Cursor.Position.Y - screenCenter.Y;

            Quaternion yaw = Quaternion.CreateFromAxisAngle(Vector3.UnitY, dX * MSensivity);

            Vector3 localX = Vector3.Transform(Vector3.UnitX, CameraRot);
            Quaternion pitch = Quaternion.CreateFromAxisAngle(localX, dY * MSensivity);

            CameraRot = yaw * pitch * CameraRot;
            CameraRot = Quaternion.Normalize(CameraRot);

            Cursor.Position = screenCenter;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (PressedKeys.ContainsKey(e.KeyCode))
            {
                PressedKeys[e.KeyCode] = true;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (PressedKeys.ContainsKey(e.KeyCode))
            {
                PressedKeys[e.KeyCode] = false;
            }
        }

        private bool CheckForKostil(Vector2 p1, Vector2 p2, Vector2 p3) {
            float lena1 = (p1 - p2).Length();
            float lena2 = (p1 - p3).Length();
            float lena3 = (p2 - p3).Length();

            return lena1 <= ScreenH && lena1 <= ScreenW && lena2 <= ScreenH && lena2 <= ScreenW && lena3 <= ScreenH && lena3 <= ScreenW && 
                (p1.X <= 0 && p2.X <= 0 && p3.X <= 0 || p1.X >= ScreenW && p2.X >= ScreenW && p3.X >= ScreenW || p1.Y <= 0 && p2.Y <= 0 && p3.Y <= 0 || p1.Y >= ScreenH && p2.Y >= ScreenH && p3.Y >= ScreenH);
        }

        private bool CheckForCubickostil(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4) {
            float lena1 = (p1 - p2).Length();
            float lena2 = (p2 - p3).Length();
            float lena3 = (p3 - p4).Length();
            float lena4 = (p4 - p1).Length();

            return lena1 <= ScreenH && lena1 <= ScreenW && lena2 <= ScreenH && lena2 <= ScreenW && lena3 <= ScreenH && lena3 <= ScreenW && lena4 <= ScreenH && lena4 <= ScreenW &&
                (p1.X <= 0 && p2.X <= 0 && p3.X <= 0 && p4.X <= 0 || p1.X >= ScreenW && p2.X >= ScreenW && p3.X >= ScreenW && p4.X >= ScreenW || p1.Y <= 0 && p2.Y <= 0 && p3.Y <= 0 && p4.Y <= 0 || p1.Y >= ScreenH && p2.Y >= ScreenH && p3.Y >= ScreenH && p4.Y >= ScreenH);
        }

      

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            //MeshesToR[0].rotation *= basicRot;

            Array.Clear(pixelBuff, 0, pixelBuff.Length);
            Array.Clear(depthBuff, 0, depthBuff.Length);

            Quaternion ReverseCameraRot = Quaternion.Inverse(CameraRot);
            Vector3 cameraLook = Vector3.Transform(new(1, 0, 0), CameraRot);

            foreach (var chunk in ChunksToR) { 
                foreach (var cmesh in chunk.objects) { 
                    Quaternion rot = cmesh is CoinMesh ? Quaternion.CreateFromAxisAngle(new(0,1,0), CoinMesh.yrot) : new(0, 0, 0, 1);

                    foreach (var poly in cmesh.Walls) {

                        Vector3 vc1 = Renderer.ApplyTrans(poly.Item1, cmesh.loc - CameraLoc, rot, ReverseCameraRot);
                        Vector3 vc2 = Renderer.ApplyTrans(poly.Item2, cmesh.loc - CameraLoc, rot, ReverseCameraRot);
                        Vector3 vc3 = Renderer.ApplyTrans(poly.Item3, cmesh.loc - CameraLoc, rot, ReverseCameraRot);
                        Vector3 vc4 = Renderer.ApplyTrans(poly.Item4, cmesh.loc - CameraLoc, rot, ReverseCameraRot);

                        Vector2 pc1;
                        Vector2 pc2;
                        Vector2 pc3;
                        Vector2 pc4;

                        int VertBehind = 0;

                        List<(Vector3 vec, byte ind)> outverts = [];
                        List<(Vector3 vec, byte ind)> inverts = [];

                        if (vc1.Z < NearPlane) { VertBehind++; outverts.Add((vc1, 1)); } else { inverts.Add((vc1, 1)); }
                        if (vc2.Z < NearPlane) { VertBehind++; outverts.Add((vc2, 2)); } else { inverts.Add((vc2, 2)); }
                        if (vc3.Z < NearPlane) { VertBehind++; outverts.Add((vc3, 3)); } else { inverts.Add((vc3, 3)); }
                        if (vc4.Z < NearPlane) { VertBehind++; outverts.Add((vc4, 4)); } else { inverts.Add((vc4, 4)); }

                        if (VertBehind > 0) {

                            if (VertBehind == 3) {
                                byte numa = (byte)((inverts[0].ind)%3);

                                Vector3 newVec1 = Renderer.IntersectPlaneWithoutText(outverts[(numa+1)%3].vec, inverts[0].vec, NearPlane);
                                Vector3 newVec2 = Renderer.IntersectPlaneWithoutText(outverts[(numa+2)%3].vec, inverts[0].vec, NearPlane);

                                pc1 = Renderer.ProjectPoint(newVec1, ScreenW, ScreenH, f);
                                pc2 = Renderer.ProjectPoint(inverts[0].vec, ScreenW, ScreenH, f);
                                pc3 = Renderer.ProjectPoint(newVec2, ScreenW, ScreenH, f);

                                Renderer.DrawTextTriangle(e.Graphics, pc1, pc2, pc3, newVec1.Z, inverts[0].vec.Z, newVec2.Z, depthBuff, pixelBuff, ScreenW, ScreenH, cmesh.col);
                            } else if (VertBehind == 2) {
                                if ((outverts[0].ind == 2 && outverts[1].ind == 3) || (outverts[0].ind == 1 && outverts[1].ind == 4)) {
                                    (inverts[0], inverts[1]) = (inverts[1], inverts[0]);
                                }

                                Vector3 newVec1 = Renderer.IntersectPlaneWithoutText(outverts[0].vec, inverts[1].vec, NearPlane);
                                Vector3 newVec2 = Renderer.IntersectPlaneWithoutText(outverts[1].vec, inverts[0].vec, NearPlane);

                                pc1 = Renderer.ProjectPoint(inverts[0].vec, ScreenW, ScreenH, f);
                                pc2 = Renderer.ProjectPoint(inverts[1].vec, ScreenW, ScreenH, f);
                                pc3 = Renderer.ProjectPoint(newVec1, ScreenW, ScreenH, f);
                                pc4 = Renderer.ProjectPoint(newVec2, ScreenW, ScreenH, f);

                                Renderer.DrawTextTriangle(e.Graphics, pc1, pc2, pc3, inverts[0].vec.Z, inverts[1].vec.Z, newVec1.Z, depthBuff, pixelBuff, ScreenW, ScreenH, cmesh.col);
                                Renderer.DrawTextTriangle(e.Graphics, pc1, pc4, pc3, inverts[0].vec.Z, newVec2.Z, newVec1.Z, depthBuff, pixelBuff, ScreenW, ScreenH, cmesh.col);
                            } else if (VertBehind == 1) {
                                byte index = outverts[0].ind;
                                if (index > 2) index -= 3;

                                Vector3 newVec1 = Renderer.IntersectPlaneWithoutText(inverts[(index+1)%3].vec, outverts[0].vec, NearPlane);
                                Vector3 newVec2 = Renderer.IntersectPlaneWithoutText(inverts[(index+2)%3].vec, outverts[0].vec, NearPlane);

                                pc1 = Renderer.ProjectPoint(inverts[(index+1)%3].vec, ScreenW, ScreenH, f);
                                pc2 = Renderer.ProjectPoint(inverts[index].vec, ScreenW, ScreenH, f);
                                pc3 = Renderer.ProjectPoint(inverts[(index+2)%3].vec, ScreenW, ScreenH, f);
                                pc4 = Renderer.ProjectPoint(newVec2, ScreenW, ScreenH, f);
                                Vector2 pc5 = Renderer.ProjectPoint(newVec1, ScreenW, ScreenH, f);

                                Renderer.DrawTextTriangle(e.Graphics, pc1, pc2, pc3, inverts[(index+1)%3].vec.Z, inverts[index].vec.Z, inverts[(index+2)%3].vec.Z, depthBuff, pixelBuff, ScreenW, ScreenH, cmesh.col);
                                Renderer.DrawTextTriangle(e.Graphics, pc1, pc5, pc4, inverts[(index+1)%3].vec.Z, newVec1.Z, newVec2.Z, depthBuff, pixelBuff, ScreenW, ScreenH, cmesh.col);
                                Renderer.DrawTextTriangle(e.Graphics, pc1, pc4, pc3, inverts[(index+1)%3].vec.Z, newVec2.Z, inverts[(index+2)%3].vec.Z, depthBuff, pixelBuff, ScreenW, ScreenH, cmesh.col, true);
                            }

                            continue;
                        }

                        pc1 = Renderer.ProjectPoint(vc1, ScreenW, ScreenH, f);
                        pc2 = Renderer.ProjectPoint(vc2, ScreenW, ScreenH, f);
                        pc3 = Renderer.ProjectPoint(vc3, ScreenW, ScreenH, f);
                        pc4 = Renderer.ProjectPoint(vc4, ScreenW, ScreenH, f);

                        Renderer.DrawTextTriangle(e.Graphics, pc1, pc2, pc3, vc1.Z, vc2.Z, vc3.Z, depthBuff, pixelBuff, ScreenW, ScreenH, cmesh.col);
                        Renderer.DrawTextTriangle(e.Graphics, pc1, pc4, pc3, vc1.Z, vc4.Z, vc3.Z, depthBuff, pixelBuff, ScreenW, ScreenH, cmesh.col);

                        inverts.Clear();
                        outverts.Clear();
                    }
                }
            }

            //foreach (var mesh in MeshesToR)
            //{
            //    foreach (var triag in mesh.Triangles)
            //    {

            //        Vector3 v1 = Renderer.ApplyTrans(triag.Item1 + mesh.inLocation, mesh.location - CameraLoc, mesh.rotation, ReverseCameraRot);
            //        Vector3 v2 = Renderer.ApplyTrans(triag.Item2 + mesh.inLocation, mesh.location - CameraLoc, mesh.rotation, ReverseCameraRot);
            //        Vector3 v3 = Renderer.ApplyTrans(triag.Item3 + mesh.inLocation, mesh.location - CameraLoc, mesh.rotation, ReverseCameraRot);

            //        Vector2 p1 = Renderer.ProjectPoint(v1, ScreenW, ScreenH, f);
            //        Vector2 p2 = Renderer.ProjectPoint(v2, ScreenW, ScreenH, f);
            //        Vector2 p3 = Renderer.ProjectPoint(v3, ScreenW, ScreenH, f);

            //        if (CheckForKostil(p1,p2,p3)) continue;

            //        int VertBehind = 0;

            //        if (v1.Z < NearPlane) VertBehind++;
            //        if (v2.Z < NearPlane) VertBehind++;
            //        if (v3.Z < NearPlane) VertBehind++;

            //        if (VertBehind == 3) continue;
            //        else if (VertBehind > 0)
            //        {
            //            List<(Vector3, Vector2)> verts = [(v1, triag.Item4), (v2, triag.Item5), (v3, triag.Item6)];

            //            List<(Vector3 verts, Vector2 uv)> InVerts = verts.Where(v => v.Item1.Z >= NearPlane).ToList();
            //            List<(Vector3 verts, Vector2 uv)> OutVerts = verts.Where(v => v.Item1.Z < NearPlane).ToList();

            //            if (InVerts.Count == 1)
            //            {
            //                (Vector3 vert, Vector2 uv) newVert1 = Renderer.IntersectPlane(InVerts[0].verts, OutVerts[0].verts, InVerts[0].uv, OutVerts[0].uv, NearPlane);
            //                (Vector3 vert, Vector2 uv) newVert2 = Renderer.IntersectPlane(InVerts[0].verts, OutVerts[1].verts, InVerts[0].uv, OutVerts[1].uv, NearPlane);

            //                p1 = Renderer.ProjectPoint(InVerts[0].verts, ScreenW, ScreenH, f);
            //                p2 = Renderer.ProjectPoint(newVert1.vert, ScreenW, ScreenH, f);
            //                p3 = Renderer.ProjectPoint(newVert2.vert, ScreenW, ScreenH, f);

            //                Renderer.DrawTextTriangle(e.Graphics, p1, p2, p3, InVerts[0].uv, newVert1.uv, newVert2.uv, InVerts[0].verts.Z, newVert1.vert.Z, newVert2.vert.Z, depthBuff, mesh.texture, mesh.TextureW, mesh.TextureH, mesh.TextureStride, pixelBuff, ScreenW, ScreenH);
            //            }
            //            else if (InVerts.Count == 2)
            //            {
            //                (Vector3 vert, Vector2 uv) newVert1 = Renderer.IntersectPlane(InVerts[0].verts, OutVerts[0].verts, InVerts[0].uv, OutVerts[0].uv, NearPlane);
            //                (Vector3 vert, Vector2 uv) newVert2 = Renderer.IntersectPlane(InVerts[1].verts, OutVerts[0].verts, InVerts[1].uv, OutVerts[0].uv, NearPlane);

            //                p1 = Renderer.ProjectPoint(InVerts[0].verts, ScreenW, ScreenH, f);
            //                p2 = Renderer.ProjectPoint(InVerts[1].verts, ScreenW, ScreenH, f);
            //                p3 = Renderer.ProjectPoint(newVert1.vert, ScreenW, ScreenH, f);

            //                Renderer.DrawTextTriangle(e.Graphics, p1, p2, p3, InVerts[0].uv, InVerts[1].uv, newVert1.uv, InVerts[0].verts.Z, InVerts[1].verts.Z, newVert1.vert.Z, depthBuff, mesh.texture, mesh.TextureW, mesh.TextureH, mesh.TextureStride, pixelBuff, ScreenW, ScreenH);

            //                p1 = Renderer.ProjectPoint(InVerts[1].verts, ScreenW, ScreenH, f);
            //                p2 = Renderer.ProjectPoint(newVert2.vert, ScreenW, ScreenH, f);
            //                p3 = Renderer.ProjectPoint(newVert1.vert, ScreenW, ScreenH, f);

            //                Renderer.DrawTextTriangle(e.Graphics, p1, p2, p3, InVerts[1].uv, newVert2.uv, newVert1.uv, InVerts[1].verts.Z, newVert2.vert.Z, newVert1.vert.Z, depthBuff, mesh.texture, mesh.TextureW, mesh.TextureH, mesh.TextureStride, pixelBuff, ScreenW, ScreenH);

            //            }

            //            continue;
            //        }


            //        Renderer.DrawTextTriangle(e.Graphics, p1, p2, p3, triag.Item4, triag.Item5, triag.Item6, v1.Z, v2.Z, v3.Z, depthBuff, mesh.texture, mesh.TextureW, mesh.TextureH, mesh.TextureStride, pixelBuff, ScreenW, ScreenH);
            //    }
            //}

            BitmapData frameBuffData = frameBuff.LockBits(new Rectangle(0, 0, frameBuff.Width, frameBuff.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            Marshal.Copy(pixelBuff, 0, frameBuffData.Scan0, pixelBuff.Length);

            frameBuff.UnlockBits(frameBuffData);

            if (NearestNigga)
            {
                e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            }

            e.Graphics.DrawImage(frameBuff, 0, 0);

            
            e.Graphics.DrawString($"{coins}/{maxCoins}", fanta, bruh, 0,0);
        }
    }
}
