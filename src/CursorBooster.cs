using System;

namespace MagicMouseEnhancer.Core {
    /// <summary>
    /// Extra pointer speed on top of Windows' own maximum (pointer speed 20).
    /// Each cursor movement (in pixels, after Windows' speed/acceleration) is
    /// multiplied by Boost; fractional pixels are carried over so slow, precise
    /// movements are scaled smoothly instead of being rounded away.
    /// Pure math — the mouse hook feeds it deltas and moves the cursor.
    /// </summary>
    public class CursorBooster {
        public const int MinPercent = 100, MaxPercent = 300;

        double _fx, _fy;
        int _lastDirX, _lastDirY;

        public static double FactorFromPercent(int percent) {
            if (percent < MinPercent) percent = MinPercent;
            if (percent > MaxPercent) percent = MaxPercent;
            return percent / 100.0;
        }

        /// <summary>Scale a movement; returns the boosted pixel movement.</summary>
        public void Apply(int dx, int dy, double factor, out int mx, out int my) {
            // drop the carried fraction when the direction changes, so a
            // reversal is never delayed by a leftover from the other way
            int sx = Math.Sign(dx), sy = Math.Sign(dy);
            if (sx != 0 && sx != _lastDirX) { _fx = 0; _lastDirX = sx; }
            if (sy != 0 && sy != _lastDirY) { _fy = 0; _lastDirY = sy; }
            _fx += dx * factor;
            _fy += dy * factor;
            mx = (int)_fx;          // truncate toward zero, keep the rest
            my = (int)_fy;
            _fx -= mx;
            _fy -= my;
        }

        public void Reset() { _fx = 0; _fy = 0; _lastDirX = 0; _lastDirY = 0; }
    }
}
