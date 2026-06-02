using System.Drawing.Imaging;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Laba7
{
    public partial class Form1 : Form
    {


        private Dictionary<Keys, bool> PressedKeys = new()
        {
            { Keys.W, false },
            { Keys.A, false },
            { Keys.S, false },
            { Keys.D, false },
            { Keys.Escape, false }
        };

        private float f = 500f;

        private Vector3 CameraLoc = new(0, 0, -6);
        private Quaternion CameraRot = new(0, 0, 0, 1);

        private float CSpeed = 7f;
        private float MSensivity = 0.005f;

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
        private List<CubicMesh> CubesToR = [];

        public int ScreenW;
        public int ScreenH;

        public bool NearestNigga = true;

        public float NearPlane = 0.5f;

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

            //MeshesToR.Add(Mesh.ExtractMeshFromObj("Car.obj", new Bitmap("CarTexture.png")));
            //MeshesToR[0].inLocation += new Vector3(0, 0, -3);
            //MeshesToR.Add(Mesh.ExtractMeshFromObj("Bake.obj", new Bitmap("Bake.png")));
            //MeshesToR[1].inLocation += new Vector3(0, -4, 0);

            CubesToR.Add(new CubicMesh(new(0,0,0), new(4,4,4), Color.Blue));


            centerPoint = new(ScreenW / 2, ScreenH / 2);
            screenCenter = PointToScreen(centerPoint);
            Cursor.Position = screenCenter;

            renderTima = new();
            renderTima.Interval = 1000 / 60;
            renderTima.Tick += (s, e) => Invalidate();
            renderTima.Tick += Form1_HandleKeys;
            renderTima.Tick += MouseMove;
            renderTima.Start();
        }


        private void Form1_HandleKeys(object sender, EventArgs e)
        {
            Vector3 MoveForward = Vector3.Transform(new(0, 0, CSpeed / 10), CameraRot);
            Vector3 MoveRight = Vector3.Transform(new(CSpeed / 10, 0, 0), CameraRot);

            if (PressedKeys[Keys.W]) CameraLoc += MoveForward;
            if (PressedKeys[Keys.A]) CameraLoc -= MoveRight;
            if (PressedKeys[Keys.S]) CameraLoc -= MoveForward;
            if (PressedKeys[Keys.D]) CameraLoc += MoveRight;
            if (PressedKeys[Keys.Escape]) Environment.Exit(52);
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

        private bool CheckForKostil(float r1, float r2, float r3) {
            return r1 <= ScreenH && r1 <= ScreenW && r2 <= ScreenH && r2 <= ScreenW && r3 <= ScreenH && r3 <= ScreenW;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            //MeshesToR[0].rotation *= basicRot;

            Array.Clear(pixelBuff, 0, pixelBuff.Length);
            Array.Clear(depthBuff, 0, depthBuff.Length);

            Quaternion ReverseCameraRot = Quaternion.Inverse(CameraRot);
            Vector3 cameraLook = Vector3.Transform(new(1, 0, 0), CameraRot);

            foreach (var cmesh in CubesToR) { 
                SolidBrush bruh = new SolidBrush(cmesh.col);
                Pen penis = new Pen(cmesh.col);

                foreach (var poly in cmesh.Walls) {
                    Vector3 vc1 = Renderer.ApplyTrans(poly.Item1, cmesh.loc - CameraLoc, new(0, 0, 0, 1), ReverseCameraRot);
                    Vector3 vc2 = Renderer.ApplyTrans(poly.Item2, cmesh.loc - CameraLoc, new(0, 0, 0, 1), ReverseCameraRot);
                    Vector3 vc3 = Renderer.ApplyTrans(poly.Item3, cmesh.loc - CameraLoc, new(0, 0, 0, 1), ReverseCameraRot);
                    Vector3 vc4 = Renderer.ApplyTrans(poly.Item4, cmesh.loc - CameraLoc, new(0, 0, 0, 1), ReverseCameraRot);

                    Vector2 pc1 = Renderer.ProjectPoint(vc1, ScreenW, ScreenH, f);
                    Vector2 pc2 = Renderer.ProjectPoint(vc2, ScreenW, ScreenH, f);
                    Vector2 pc3 = Renderer.ProjectPoint(vc3, ScreenW, ScreenH, f);
                    Vector2 pc4 = Renderer.ProjectPoint(vc4, ScreenW, ScreenH, f);

                    PointF[] poi = new PointF[4] {
                        new PointF(pc1.X, pc1.Y),
                        new PointF(pc2.X, pc2.Y),
                        new PointF(pc3.X, pc3.Y),
                        new PointF(pc4.X, pc4.Y)
                    };

                    if (Vector3.Dot(poly.Item5-cmesh.loc,poly.Item5-CameraLoc) < 0) { 
                        e.Graphics.FillPolygon(bruh, poi);
                        e.Graphics.DrawPolygon(new Pen(Color.Black), poi);
                    }
                    
                }
            }

            foreach (var mesh in MeshesToR)
            {
                foreach (var triag in mesh.Triangles)
                {

                    Vector3 v1 = Renderer.ApplyTrans(triag.Item1 + mesh.inLocation, mesh.location - CameraLoc, mesh.rotation, ReverseCameraRot);
                    Vector3 v2 = Renderer.ApplyTrans(triag.Item2 + mesh.inLocation, mesh.location - CameraLoc, mesh.rotation, ReverseCameraRot);
                    Vector3 v3 = Renderer.ApplyTrans(triag.Item3 + mesh.inLocation, mesh.location - CameraLoc, mesh.rotation, ReverseCameraRot);

                    Vector2 p1 = Renderer.ProjectPoint(v1, ScreenW, ScreenH, f);
                    Vector2 p2 = Renderer.ProjectPoint(v2, ScreenW, ScreenH, f);
                    Vector2 p3 = Renderer.ProjectPoint(v3, ScreenW, ScreenH, f);
                   

                    float lena1 = (p1-p2).Length();
                    float lena2 = (p1-p3).Length();
                    float lena3 = (p2-p3).Length();

                    if (CheckForKostil(lena1,lena2,lena3) && (p1.X <= 0 && p2.X <= 0 && p3.X <= 0 || p1.X >= ScreenW && p2.X >= ScreenW && p3.X >= ScreenW || p1.Y <= 0 && p2.Y <= 0 && p3.Y <= 0 || p1.Y >= ScreenH && p2.Y >= ScreenH && p3.Y >= ScreenH)) continue;

                    int VertBehind = 0;

                    if (v1.Z < NearPlane) VertBehind++;
                    if (v2.Z < NearPlane) VertBehind++;
                    if (v3.Z < NearPlane) VertBehind++;

                    if (VertBehind == 3) continue;
                    else if (VertBehind > 0)
                    {
                        List<(Vector3, Vector2)> verts = [(v1, triag.Item4), (v2, triag.Item5), (v3, triag.Item6)];

                        List<(Vector3 verts, Vector2 uv)> InVerts = verts.Where(v => v.Item1.Z >= NearPlane).ToList();
                        List<(Vector3 verts, Vector2 uv)> OutVerts = verts.Where(v => v.Item1.Z < NearPlane).ToList();

                        if (InVerts.Count == 1)
                        {
                            (Vector3 vert, Vector2 uv) newVert1 = Renderer.IntersectPlane(InVerts[0].verts, OutVerts[0].verts, InVerts[0].uv, OutVerts[0].uv, NearPlane);
                            (Vector3 vert, Vector2 uv) newVert2 = Renderer.IntersectPlane(InVerts[0].verts, OutVerts[1].verts, InVerts[0].uv, OutVerts[1].uv, NearPlane);

                            p1 = Renderer.ProjectPoint(InVerts[0].verts, ScreenW, ScreenH, f);
                            p2 = Renderer.ProjectPoint(newVert1.vert, ScreenW, ScreenH, f);
                            p3 = Renderer.ProjectPoint(newVert2.vert, ScreenW, ScreenH, f);

                            Renderer.DrawTextTriangle(e.Graphics, p1, p2, p3, InVerts[0].uv, newVert1.uv, newVert2.uv, InVerts[0].verts.Z, newVert1.vert.Z, newVert2.vert.Z, depthBuff, mesh.texture, mesh.TextureW, mesh.TextureH, mesh.TextureStride, pixelBuff, ScreenW, ScreenH);
                        }
                        else if (InVerts.Count == 2)
                        {
                            (Vector3 vert, Vector2 uv) newVert1 = Renderer.IntersectPlane(InVerts[0].verts, OutVerts[0].verts, InVerts[0].uv, OutVerts[0].uv, NearPlane);
                            (Vector3 vert, Vector2 uv) newVert2 = Renderer.IntersectPlane(InVerts[1].verts, OutVerts[0].verts, InVerts[1].uv, OutVerts[0].uv, NearPlane);

                            p1 = Renderer.ProjectPoint(InVerts[0].verts, ScreenW, ScreenH, f);
                            p2 = Renderer.ProjectPoint(InVerts[1].verts, ScreenW, ScreenH, f);
                            p3 = Renderer.ProjectPoint(newVert1.vert, ScreenW, ScreenH, f);

                            Renderer.DrawTextTriangle(e.Graphics, p1, p2, p3, InVerts[0].uv, InVerts[1].uv, newVert1.uv, InVerts[0].verts.Z, InVerts[1].verts.Z, newVert1.vert.Z, depthBuff, mesh.texture, mesh.TextureW, mesh.TextureH, mesh.TextureStride, pixelBuff, ScreenW, ScreenH);

                            p1 = Renderer.ProjectPoint(InVerts[1].verts, ScreenW, ScreenH, f);
                            p2 = Renderer.ProjectPoint(newVert2.vert, ScreenW, ScreenH, f);
                            p3 = Renderer.ProjectPoint(newVert1.vert, ScreenW, ScreenH, f);

                            Renderer.DrawTextTriangle(e.Graphics, p1, p2, p3, InVerts[1].uv, newVert2.uv, newVert1.uv, InVerts[1].verts.Z, newVert2.vert.Z, newVert1.vert.Z, depthBuff, mesh.texture, mesh.TextureW, mesh.TextureH, mesh.TextureStride, pixelBuff, ScreenW, ScreenH);

                        }

                        continue;
                    }


                    Renderer.DrawTextTriangle(e.Graphics, p1, p2, p3, triag.Item4, triag.Item5, triag.Item6, v1.Z, v2.Z, v3.Z, depthBuff, mesh.texture, mesh.TextureW, mesh.TextureH, mesh.TextureStride, pixelBuff, ScreenW, ScreenH);
                }
            }

            BitmapData frameBuffData = frameBuff.LockBits(new Rectangle(0, 0, frameBuff.Width, frameBuff.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            Marshal.Copy(pixelBuff, 0, frameBuffData.Scan0, pixelBuff.Length);

            frameBuff.UnlockBits(frameBuffData);

            if (NearestNigga)
            {
                e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            }

            e.Graphics.DrawImage(frameBuff, 0, 0);

            //frameBuff.Dispose();
        }
    }
}
