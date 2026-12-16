using System;
using System.Runtime.InteropServices;
using System.Text;

namespace TNTruckPreview
{
    /// <summary>
    /// Native Windows OpenGL + WinMM audio P/Invoke bindings (zero external dependencies).
    /// </summary>
    internal static class GL
    {
        public const uint PFD_DRAW_TO_WINDOW = 0x00000004;
        public const uint PFD_SUPPORT_OPENGL = 0x00000020;
        public const uint PFD_DOUBLEBUFFER = 0x00000001;
        public const byte PFD_TYPE_RGBA = 0;
        public const byte PFD_MAIN_PLANE = 0;

        public const uint GL_COLOR_BUFFER_BIT = 0x00004000;
        public const uint GL_DEPTH_BUFFER_BIT = 0x00000100;
        public const uint GL_DEPTH_TEST = 0x0B71;
        public const uint GL_LIGHTING = 0x0B50;
        public const uint GL_LIGHT0 = 0x4000;
        public const uint GL_COLOR_MATERIAL = 0x0B57;
        public const uint GL_NORMALIZE = 0x0BA1;
        public const uint GL_FOG = 0x0B60;
        public const uint GL_FOG_MODE = 0x0B65;
        public const uint GL_FOG_DENSITY = 0x0B62;
        public const uint GL_FOG_COLOR = 0x0B66;
        public const int GL_EXP2 = 0x0801;

        public const uint GL_MODELVIEW = 0x1700;
        public const uint GL_PROJECTION = 0x1701;

        public const uint GL_LINES = 0x0001;
        public const uint GL_QUADS = 0x0007;

        public const uint GL_AMBIENT = 0x1200;
        public const uint GL_DIFFUSE = 0x1201;
        public const uint GL_POSITION = 0x1203;

        [StructLayout(LayoutKind.Sequential)]
        public struct PIXELFORMATDESCRIPTOR
        {
            public ushort nSize;
            public ushort nVersion;
            public uint dwFlags;
            public byte iPixelType;
            public byte cColorBits;
            public byte cRedBits;
            public byte cRedShift;
            public byte cGreenBits;
            public byte cGreenShift;
            public byte cBlueBits;
            public byte cBlueShift;
            public byte cAlphaBits;
            public byte cAlphaShift;
            public byte cAccumBits;
            public byte cAccumRedBits;
            public byte cAccumGreenBits;
            public byte cAccumBlueBits;
            public byte cAccumAlphaBits;
            public byte cDepthBits;
            public byte cStencilBits;
            public byte cAuxBuffers;
            public byte iLayerType;
            public byte bReserved;
            public uint dwLayerMask;
            public uint dwVisibleMask;
            public uint dwDamageMask;
        }

        [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll")] public static extern int ChoosePixelFormat(IntPtr hdc, ref PIXELFORMATDESCRIPTOR ppfd);
        [DllImport("gdi32.dll")] public static extern bool SetPixelFormat(IntPtr hdc, int iPixelFormat, ref PIXELFORMATDESCRIPTOR ppfd);
        [DllImport("gdi32.dll")] public static extern bool SwapBuffers(IntPtr hdc);

        [DllImport("opengl32.dll")] public static extern IntPtr wglCreateContext(IntPtr hdc);
        [DllImport("opengl32.dll")] public static extern bool wglMakeCurrent(IntPtr hdc, IntPtr hglrc);
        [DllImport("opengl32.dll")] public static extern bool wglDeleteContext(IntPtr hglrc);

        [DllImport("opengl32.dll")] public static extern void glViewport(int x, int y, int width, int height);
        [DllImport("opengl32.dll")] public static extern void glClearColor(float r, float g, float b, float a);
        [DllImport("opengl32.dll")] public static extern void glClear(uint mask);
        [DllImport("opengl32.dll")] public static extern void glEnable(uint cap);
        [DllImport("opengl32.dll")] public static extern void glDisable(uint cap);
        [DllImport("opengl32.dll")] public static extern void glMatrixMode(uint mode);
        [DllImport("opengl32.dll")] public static extern void glLoadIdentity();
        [DllImport("opengl32.dll")] public static extern void glLoadMatrixf(float[] m);
        [DllImport("opengl32.dll")] public static extern void glPushMatrix();
        [DllImport("opengl32.dll")] public static extern void glPopMatrix();
        [DllImport("opengl32.dll")] public static extern void glTranslatef(float x, float y, float z);
        [DllImport("opengl32.dll")] public static extern void glRotatef(float angle, float x, float y, float z);
        [DllImport("opengl32.dll")] public static extern void glBegin(uint mode);
        [DllImport("opengl32.dll")] public static extern void glEnd();
        [DllImport("opengl32.dll")] public static extern void glColor3f(float r, float g, float b);
        [DllImport("opengl32.dll")] public static extern void glNormal3f(float nx, float ny, float nz);
        [DllImport("opengl32.dll")] public static extern void glVertex3f(float x, float y, float z);
        [DllImport("opengl32.dll")] public static extern void glLineWidth(float width);
        [DllImport("opengl32.dll")] public static extern void glLightfv(uint light, uint pname, float[] paramsf);
        [DllImport("opengl32.dll")] public static extern void glFogi(uint pname, int param);
        [DllImport("opengl32.dll")] public static extern void glFogf(uint pname, float param);
        [DllImport("opengl32.dll")] public static extern void glFogfv(uint pname, float[] paramsf);

        public static void SetPerspective(double fovYDeg, double aspect, double zNear, double zFar)
        {
            double f = 1.0 / Math.Tan(fovYDeg * Math.PI / 360.0);
            float[] m = new float[16];
            m[0] = (float)(f / aspect);
            m[5] = (float)f;
            m[10] = (float)((zFar + zNear) / (zNear - zFar));
            m[11] = -1f;
            m[14] = (float)((2.0 * zFar * zNear) / (zNear - zFar));
            glLoadMatrixf(m);
        }

        public static void LookAt(float ex, float ey, float ez, float cx, float cy, float cz, float ux, float uy, float uz)
        {
            float fx = cx - ex, fy = cy - ey, fz = cz - ez;
            float fl = (float)Math.Sqrt(fx * fx + fy * fy + fz * fz);
            if (fl < 1e-5f) fl = 1f;
            fx /= fl; fy /= fl; fz /= fl;

            float sx = fy * uz - fz * uy;
            float sy = fz * ux - fx * uz;
            float sz = fx * uy - fy * ux;
            float sl = (float)Math.Sqrt(sx * sx + sy * sy + sz * sz);
            if (sl < 1e-5f) sl = 1f;
            sx /= sl; sy /= sl; sz /= sl;

            float uux = sy * fz - sz * fy;
            float uuy = sz * fx - sx * fz;
            float uuz = sx * fy - sy * fx;

            float[] m = new float[16]
            {
                sx, uux, -fx, 0f,
                sy, uuy, -fy, 0f,
                sz, uuz, -fz, 0f,
                -(sx*ex + sy*ey + sz*ez), -(uux*ex + uuy*ey + uuz*ez), (fx*ex + fy*ey + fz*ez), 1f
            };
            glLoadMatrixf(m);
        }
    }

    internal static class WinAudio
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern int mciSendStringW(string command, StringBuilder buffer, int bufferSize, IntPtr hwndCallback);

        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern bool PlaySoundW(string pszSound, IntPtr hmod, uint fdwSound);

        private const uint SND_ASYNC = 0x0001;
        private const uint SND_FILENAME = 0x00020000;
        private const uint SND_NODEFAULT = 0x0002;

        public static void PlayOneShotWav(string path)
        {
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path)) return;
            try { PlaySoundW(path, IntPtr.Zero, SND_FILENAME | SND_ASYNC | SND_NODEFAULT); }
            catch { }
        }

        public static void MciPlayMusic(string path, int volume0to1000)
        {
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path)) return;
            try
            {
                mciSendStringW("close tnmusic", null, 0, IntPtr.Zero);
                mciSendStringW(string.Format("open \"{0}\" alias tnmusic", path), null, 0, IntPtr.Zero);
                mciSendStringW("play tnmusic", null, 0, IntPtr.Zero);
                MciSetVolume(volume0to1000);
            }
            catch { }
        }

        public static void MciSetVolume(int volume0to1000)
        {
            try
            {
                int v = Math.Max(0, Math.Min(1000, volume0to1000));
                mciSendStringW(string.Format("setaudio tnmusic volume to {0}", v), null, 0, IntPtr.Zero);
            }
            catch { }
        }

        public static void MciPause()
        {
            try { mciSendStringW("pause tnmusic", null, 0, IntPtr.Zero); } catch { }
        }

        public static void MciResume()
        {
            try { mciSendStringW("resume tnmusic", null, 0, IntPtr.Zero); } catch { }
        }

        public static void MciStop()
        {
            try { mciSendStringW("close tnmusic", null, 0, IntPtr.Zero); } catch { }
        }

        public static bool MciIsStopped()
        {
            try
            {
                var sb = new StringBuilder(64);
                mciSendStringW("status tnmusic mode", sb, sb.Capacity, IntPtr.Zero);
                return sb.ToString().Trim().Equals("stopped", StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }
    }
}
