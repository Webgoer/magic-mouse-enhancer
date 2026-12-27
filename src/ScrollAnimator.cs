using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace MagicMouseEnhancer.Core {
    /// <summary>
    /// macOS-style smooth scrolling for the coarse wheel notches the Apple
    /// Bluetooth driver emits (±120 per notch).
    ///
    /// Each notch is added to a per-axis "remaining distance" that is played
    /// out over the following frames with an exponential ease-out, so content
    /// glides instead of jumping 3 lines at a time.
    ///
    /// With momentum on:
    ///   - notches arriving quickly (a flick) build a streak that scales each
    ///     notch up (acceleration), and the ease-out uses a longer time
    ///     constant, so the page keeps gliding after the finger lifts;
    ///   - slow, deliberate scrolling stays 1:1 and stops promptly (precision);
    ///   - reversing direction or pressing a button stops the glide at once,
    ///     like touching a trackpad.
    ///
    /// The model is pure (time is passed in) so the self-test can drive it.
    /// </summary>
    public class ScrollAnimator {
        public const double FrameMs = 8.0;          // ~125 Hz output
        public const double SmoothTauMs = 45.0;     // ease-out for normal scrolling
        public const double GlideTauMs = 140.0;     // ease-out after a flick (momentum)
        public const int FastNotchMs = 45;          // notches closer than this = a flick
        public const int GlideStreak = 3;           // streak needed before gliding
        public const int MaxStreak = 8;
        public const double AccelPerStreak = 0.15;  // 8-notch flick -> 2.2x
        public const int MinEmit = 6;               // don't flood apps with 1-unit events
        const double TailUnits = 1.5;               // finish the animation below this

        class Axis {
            public double Remaining;   // distance still to play out
            public double Pending;     // played out but not yet emitted (fractional)
            public long LastNotch;
            public int Streak;
            public int LastDir;
            public double Tau = SmoothTauMs;
        }

        readonly object _sync = new object();
        readonly Axis _y = new Axis();
        readonly Axis _x = new Axis();

        /// <summary>Add one wheel notch (already scaled / direction-adjusted).</summary>
        public void Add(bool horizontal, int delta, long nowMs, bool momentum) {
            int dir = Math.Sign(delta);
            if (dir == 0) return;
            lock (_sync) {
                Axis a = horizontal ? _x : _y;
                if (a.LastDir != 0 && dir != a.LastDir) Reset(a);   // reversal stops the glide

                long gap = a.LastNotch == 0 ? long.MaxValue : nowMs - a.LastNotch;
                if (gap <= FastNotchMs) {
                    if (a.Streak < MaxStreak) a.Streak++;
                } else if (gap <= FastNotchMs * 3) {
                    a.Streak /= 2;
                } else {
                    a.Streak = 0;
                }

                double factor = 1.0;
                if (momentum) {
                    factor += a.Streak * AccelPerStreak;
                    a.Tau = a.Streak >= GlideStreak ? GlideTauMs : SmoothTauMs;
                } else {
                    a.Tau = SmoothTauMs;
                }
                a.Remaining += delta * factor;
                a.LastNotch = nowMs;
                a.LastDir = dir;
            }
        }

        /// <summary>Stop any glide immediately (button press, disable).</summary>
        public void Cancel() {
            lock (_sync) { Reset(_y); Reset(_x); }
        }

        public bool IsActive {
            get { lock (_sync) return Active(_y) || Active(_x); }
        }

        /// <summary>Advance by frameMs; returns the wheel deltas to emit now and
        /// whether the animation is still running.</summary>
        public bool Step(double frameMs, out int dy, out int dx) {
            lock (_sync) {
                dy = StepAxis(_y, frameMs);
                dx = StepAxis(_x, frameMs);
                return Active(_y) || Active(_x);
            }
        }

        static bool Active(Axis a) {
            return a.Remaining != 0 || Math.Abs(a.Pending) >= 0.5;
        }

        static void Reset(Axis a) {
            a.Remaining = 0;
            a.Pending = 0;
            a.Streak = 0;
            a.LastDir = 0;
            a.LastNotch = 0;
            a.Tau = SmoothTauMs;
        }

        static int StepAxis(Axis a, double frameMs) {
            if (!Active(a)) return 0;
            if (a.Remaining != 0) {
                double k = 1.0 - Math.Exp(-frameMs / a.Tau);
                double move = a.Remaining * k;
                if (Math.Abs(a.Remaining - move) < TailUnits) move = a.Remaining;
                a.Remaining -= move;
                a.Pending += move;
            }
            if (a.Remaining == 0) {
                // animation finished: emit exactly what is left
                int last = (int)Math.Round(a.Pending);
                a.Pending = 0;
                return last;
            }
            int emit = (int)a.Pending;              // truncate toward zero
            if (Math.Abs(emit) >= MinEmit) {
                a.Pending -= emit;
                return emit;
            }
            return 0;
        }
    }

    /// <summary>
    /// Plays a ScrollAnimator out on its own thread, emitting wheel events via
    /// SendInput (never from inside the mouse hook). Sleeps on an event while
    /// idle; raises the system timer resolution only while animating.
    /// </summary>
    public class SmoothScrollDriver : IDisposable {
        [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint ms);
        [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint ms);

        readonly ScrollAnimator _anim = new ScrollAnimator();
        readonly AutoResetEvent _wake = new AutoResetEvent(false);
        readonly object _life = new object();
        Thread _thread;
        volatile bool _running;

        public ScrollAnimator Animator { get { return _anim; } }

        public void Start() {
            lock (_life) {
                if (_thread != null) return;
                _running = true;
                _thread = new Thread(Loop);
                _thread.IsBackground = true;
                _thread.Priority = ThreadPriority.AboveNormal;
                _thread.Name = "SmoothScroll";
                _thread.Start();
            }
        }

        public void Stop() {
            lock (_life) {
                if (_thread == null) return;
                _running = false;
                _anim.Cancel();
                _wake.Set();
                if (!_thread.Join(1000)) { try { _thread.Abort(); } catch { } }
                _thread = null;
            }
        }

        public void Add(bool horizontal, int delta, bool momentum) {
            _anim.Add(horizontal, delta, Environment.TickCount & 0x7FFFFFFF, momentum);
            _wake.Set();
        }

        public void Cancel() { _anim.Cancel(); }

        void Loop() {
            while (_running) {
                _wake.WaitOne();
                if (!_running) break;
                timeBeginPeriod(1);
                try {
                    Stopwatch sw = Stopwatch.StartNew();
                    double last = -ScrollAnimator.FrameMs;      // first frame goes out immediately
                    while (_running) {
                        double now = sw.Elapsed.TotalMilliseconds;
                        double dt = now - last;
                        if (dt < ScrollAnimator.FrameMs) { Thread.Sleep(1); continue; }
                        last = now;
                        if (dt > 4 * ScrollAnimator.FrameMs) dt = 4 * ScrollAnimator.FrameMs;
                        int dy, dx;
                        bool active = _anim.Step(dt, out dy, out dx);
                        if (dy != 0 || dx != 0) NativeInput.SendWheel(dy, dx);
                        if (!active) break;
                    }
                } catch (Exception ex) {
                    MagicMouseEnhancer.Log.Error("SmoothScroll: " + ex.Message);
                } finally {
                    timeEndPeriod(1);
                }
            }
        }

        public void Dispose() { Stop(); }
    }
}
