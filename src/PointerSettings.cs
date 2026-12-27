using System;
using System.Runtime.InteropServices;

namespace MagicMouseEnhancer.Core {
    /// <summary>
    /// Windows pointer speed (1-20, default 10) and "Enhance pointer precision"
    /// (the Windows acceleration curve, closest to how macOS tracks). These are
    /// the same per-user values as Settings → Mouse; the app only changes them
    /// when the user saves a different value in its settings window.
    /// </summary>
    public static class PointerSettings {
        const uint SPI_GETMOUSE = 0x0003;
        const uint SPI_SETMOUSE = 0x0004;
        const uint SPI_GETMOUSESPEED = 0x0070;
        const uint SPI_SETMOUSESPEED = 0x0071;
        const uint SPIF_UPDATEINIFILE = 0x01;
        const uint SPIF_SENDCHANGE = 0x02;

        [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
        static extern bool SpiRefInt(uint action, uint param, ref int pv, uint winIni);
        [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
        static extern bool SpiValue(uint action, uint param, IntPtr pv, uint winIni);
        [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
        static extern bool SpiArray(uint action, uint param, int[] pv, uint winIni);

        public const int MinSpeed = 1, MaxSpeed = 20, DefaultSpeed = 10;

        /// <summary>Current pointer speed 1-20, or -1 if it cannot be read.</summary>
        public static int GetSpeed() {
            int v = 0;
            return SpiRefInt(SPI_GETMOUSESPEED, 0, ref v, 0) ? v : -1;
        }

        public static bool SetSpeed(int speed) {
            if (speed < MinSpeed) speed = MinSpeed;
            if (speed > MaxSpeed) speed = MaxSpeed;
            return SpiValue(SPI_SETMOUSESPEED, 0, new IntPtr(speed), SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
        }

        /// <summary>True when "Enhance pointer precision" (acceleration) is on.</summary>
        public static bool GetEnhancePrecision() {
            int[] p = new int[3];
            return SpiArray(SPI_GETMOUSE, 0, p, 0) && p[2] != 0;
        }

        public static bool SetEnhancePrecision(bool on) {
            int[] p = new int[3];
            if (!SpiArray(SPI_GETMOUSE, 0, p, 0)) { p[0] = 6; p[1] = 10; }
            if (on && p[0] == 0 && p[1] == 0) { p[0] = 6; p[1] = 10; }   // Windows defaults
            p[2] = on ? 1 : 0;
            return SpiArray(SPI_SETMOUSE, 0, p, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
        }
    }
}
