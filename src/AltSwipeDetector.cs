using System;

namespace MagicMouseEnhancer {
    /// <summary>
    /// Vertical swipes for driver (Bluetooth) mode. The Apple driver reports a
    /// vertical finger movement as plain wheel notches, so a swipe cannot be told
    /// from scrolling; holding Alt says "this movement is a gesture".
    /// One gesture per finger movement: it fires as soon as the travel is long
    /// enough, then stays latched until the stream goes quiet.
    /// Pure logic (no input injection) so the self-test can drive it.
    /// </summary>
    public class AltSwipeDetector {
        public const int MinTravel = 240;      // two notches; a stray single notch does nothing
        public const int GapMs = 250;          // a longer pause starts a new movement
        public const int TailGapMs = 120;      // Alt released mid-swipe: swallow the rest of it ...
        public const int TailMaxMs = 600;      // ... but never for longer than this

        int _total;
        bool _fired;
        long _firedAt;
        long _last;

        /// <summary>Feed a wheel delta seen while Alt is held. Returns +1 (swipe
        /// up), -1 (swipe down) or 0 (nothing to do yet / already fired).</summary>
        public int OnWheel(int delta, long nowMs) {
            if (nowMs - _last > GapMs) { _total = 0; _fired = false; }
            _last = nowMs;
            if (_fired || delta == 0) return 0;
            if (_total != 0 && Math.Sign(delta) != Math.Sign(_total)) _total = 0;
            _total += delta;
            if (Math.Abs(_total) < MinTravel) return 0;
            _fired = true;
            _firedAt = nowMs;
            return Math.Sign(_total);
        }

        /// <summary>True if a wheel event without Alt is just the end of a swipe
        /// that already fired (it must not scroll the page).</summary>
        public bool IsTail(long nowMs) {
            if (!_fired || nowMs - _last > TailGapMs || nowMs - _firedAt > TailMaxMs) return false;
            _last = nowMs;
            return true;
        }

        /// <summary>True while a vertical Alt movement is in progress (stray
        /// horizontal notches then belong to it).</summary>
        public bool IsMoving(long nowMs) {
            return (_total != 0 || _fired) && nowMs - _last <= TailGapMs;
        }
    }
}
