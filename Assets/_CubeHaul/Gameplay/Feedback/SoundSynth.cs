using System;

namespace CubeHaul.Gameplay.Feedback
{
    /// <summary>
    /// The game's sounds, made in code (Task 23): no audio files, so nothing to license and the same samples on every
    /// machine. Mono float samples in -1..1 at <see cref="SampleRate"/>. Every sound starts and ends at silence (short
    /// fades), so nothing clicks; the music is a loop whose end runs into its start. Engine-free; the scene turns the
    /// samples into AudioClips once.
    /// </summary>
    public static class SoundSynth
    {
        public const int SampleRate = 22050;

        /// <summary>The music's tempo and length: 8 bars of 4 beats at 96 beats a minute (20 seconds).</summary>
        public const double Bpm = 96;
        public const int Bars = 8;
        public static double MusicSeconds => Bars * 4 * 60 / Bpm;

        public static float[] Cue(SoundCue cue)
        {
            switch (cue)
            {
                case SoundCue.Tap: return Tap();
                case SoundCue.SlotLand: return SlotLand();
                case SoundCue.TruckOut: return TruckOut();
                case SoundCue.CubePickup: return CubePickup();
                case SoundCue.Refused: return Refused();
                case SoundCue.Win: return Win();
                case SoundCue.Stuck: return Stuck();
                default: return Button();
            }
        }

        // ---- Effects ----

        /// <summary>A soft wooden click.</summary>
        static float[] Tap()
        {
            var s = Buffer(0.05);
            var rng = new Noise(11);
            for (int i = 0; i < s.Length; i++)
            {
                double t = T(i);
                double env = Math.Exp(-t * 90);
                s[i] = (float)(env * (0.5 * Math.Sin(2 * Math.PI * 1250 * t) + 0.25 * rng.Next()));
            }
            return Finish(s, 0.6);
        }

        /// <summary>A crate settling into its slot: a low "thock".</summary>
        static float[] SlotLand()
        {
            var s = Buffer(0.12);
            var rng = new Noise(23);
            double phase = 0;
            for (int i = 0; i < s.Length; i++)
            {
                double t = T(i);
                double f = 210 * Math.Exp(-t * 14) + 110;
                phase += 2 * Math.PI * f / SampleRate;
                double body = Math.Sin(phase) * Math.Exp(-t * 32);
                double knock = rng.Next() * Math.Exp(-t * 160) * 0.35;
                s[i] = (float)(body + knock);
            }
            return Finish(s, 0.75);
        }

        /// <summary>A little engine pulling away: a buzzy note gliding up.</summary>
        static float[] TruckOut()
        {
            var s = Buffer(0.16);
            double phase = 0;
            for (int i = 0; i < s.Length; i++)
            {
                double t = T(i);
                double f = 95 + 120 * t / 0.16;
                phase += 2 * Math.PI * f / SampleRate;
                double saw = 2 * (phase / (2 * Math.PI) - Math.Floor(phase / (2 * Math.PI) + 0.5));
                double wobble = 1 + 0.25 * Math.Sin(2 * Math.PI * 28 * t);
                double env = Math.Min(1, t / 0.02) * Math.Exp(-t * 9);
                s[i] = (float)(env * wobble * (0.55 * saw + 0.45 * Math.Sin(phase)));
            }
            return Finish(s, 0.5);
        }

        /// <summary>A cube picked up: a short bright "pop" going up.</summary>
        static float[] CubePickup()
        {
            var s = Buffer(0.08);
            double phase = 0;
            for (int i = 0; i < s.Length; i++)
            {
                double t = T(i);
                double f = 700 + 900 * t / 0.08;
                phase += 2 * Math.PI * f / SampleRate;
                double env = Math.Min(1, t / 0.004) * Math.Exp(-t * 45);
                s[i] = (float)(env * (Math.Sin(phase) + 0.2 * Math.Sin(2 * phase)));
            }
            return Finish(s, 0.55);
        }

        /// <summary>Every slot full: a short low double buzz.</summary>
        static float[] Refused()
        {
            var s = Buffer(0.2);
            for (int i = 0; i < s.Length; i++)
            {
                double t = T(i);
                double gate = t < 0.08 || t > 0.11 && t < 0.19 ? 1 : 0;
                double sq = Math.Sign(Math.Sin(2 * Math.PI * 150 * t));
                s[i] = (float)(gate * 0.5 * sq * Math.Exp(-(t % 0.11) * 18));
            }
            return Finish(s, 0.4);
        }

        /// <summary>Picture complete: a rising arpeggio and a chord (C, E, G, C).</summary>
        static float[] Win()
        {
            var s = Buffer(1.25);
            double[] notes = { 523.25, 659.25, 783.99, 1046.5 };
            for (int n = 0; n < notes.Length; n++) Note(s, n * 0.11, 0.5, notes[n], 0.45, Bell);
            foreach (double f in new[] { 523.25, 659.25, 783.99, 1046.5 }) Note(s, 0.46, 0.75, f, 0.22, Bell);
            return Finish(s, 0.8);
        }

        /// <summary>Out of moves: two falling notes.</summary>
        static float[] Stuck()
        {
            var s = Buffer(0.6);
            Note(s, 0, 0.3, 392.0, 0.5, Triangle);
            Note(s, 0.22, 0.38, 311.1, 0.5, Triangle);
            return Finish(s, 0.6);
        }

        /// <summary>A UI button: a tiny click.</summary>
        static float[] Button()
        {
            var s = Buffer(0.035);
            for (int i = 0; i < s.Length; i++)
            {
                double t = T(i);
                s[i] = (float)(Math.Sin(2 * Math.PI * 1800 * t) * Math.Exp(-t * 140));
            }
            return Finish(s, 0.45);
        }

        // ---- Music ----

        /// <summary>
        /// A calm 20-second loop: C, A minor, F, G (two bars each) as a soft pad and bass, with a plucked pentatonic
        /// melody. Every note ends before the loop does, so the loop runs into its start without a click.
        /// </summary>
        public static float[] Music()
        {
            double beat = 60 / Bpm;
            var s = Buffer(MusicSeconds);
            double[][] chords =
            {
                new[] { 261.63, 329.63, 392.00 }, // C
                new[] { 220.00, 261.63, 329.63 }, // Am
                new[] { 174.61, 220.00, 261.63 }, // F
                new[] { 196.00, 246.94, 293.66 }, // G
            };
            double[] roots = { 130.81, 110.00, 87.31, 98.00 };
            // Melody: steps of the C major pentatonic (C D E G A), -1 = rest; two bars per chord.
            double[] scale = { 523.25, 587.33, 659.25, 783.99, 880.00, 1046.5 };
            int[] tune =
            {
                2, -1, 3, 2, 0, -1, 1, -1, 2, -1, 4, 3, 2, -1, -1, -1,
                0, -1, 2, 0, 4, -1, 3, -1, 2, -1, 0, 1, 2, -1, -1, -1,
                3, -1, 4, 3, 2, -1, 0, -1, 1, -1, 2, 1, 0, -1, -1, -1,
                3, -1, 1, 3, 4, -1, 5, -1, 4, -1, 3, 1, 2, -1, -1, -1,
            };
            for (int bar = 0; bar < Bars; bar++)
            {
                int chord = bar / 2;
                double start = bar * 4 * beat;
                // The pad: the chord held for the bar, fading in and out.
                foreach (double f in chords[chord]) Note(s, start, 4 * beat - 0.02, f, 0.07, Pad);
                // The bass: the root on beats 1 and 3.
                Note(s, start, 1.6 * beat, roots[chord], 0.2, Triangle);
                Note(s, start + 2 * beat, 1.6 * beat, roots[chord], 0.16, Triangle);
                // The melody: eighth notes.
                for (int k = 0; k < 8; k++)
                {
                    int step = tune[(bar * 8 + k) % tune.Length];
                    if (step < 0) continue;
                    Note(s, start + k * beat / 2, 0.42 * beat, scale[step], 0.13, Pluck);
                }
            }
            return Finish(s, 0.5, fade: 0.004);
        }

        // ---- Building blocks ----

        delegate double Voice(double phase, double t, double length);

        static double Bell(double ph, double t, double len) =>
            (Math.Sin(ph) + 0.35 * Math.Sin(2 * ph) + 0.12 * Math.Sin(3 * ph)) * Math.Exp(-t * 5) * Release(t, len, 0.06);

        static double Triangle(double ph, double t, double len)
        {
            double x = ph / (2 * Math.PI);
            double tri = 4 * Math.Abs(x - Math.Floor(x + 0.5)) - 1;
            return tri * Math.Min(1, t / 0.01) * Math.Exp(-t * 2.5) * Release(t, len, 0.05);
        }

        static double Pluck(double ph, double t, double len) =>
            (Math.Sin(ph) + 0.25 * Math.Sin(2 * ph)) * Math.Min(1, t / 0.005) * Math.Exp(-t * 7) * Release(t, len, 0.04);

        static double Pad(double ph, double t, double len)
        {
            double attack = Math.Min(1, t / 0.4);
            return (Math.Sin(ph) + 0.2 * Math.Sin(2 * ph)) * attack * Release(t, len, 0.5);
        }

        /// <summary>1 until <paramref name="fade"/> before the end, then down to 0 at it (smoothly).</summary>
        static double Release(double t, double len, double fade)
        {
            double left = len - t;
            if (left <= 0) return 0;
            if (left >= fade) return 1;
            double u = left / fade;
            return u * u * (3 - 2 * u);
        }

        static void Note(float[] s, double start, double length, double freq, double gain, Voice voice)
        {
            int from = Math.Max(0, (int)Math.Round(start * SampleRate));
            int to = Math.Min(s.Length, (int)Math.Round((start + length) * SampleRate));
            for (int i = from; i < to; i++)
            {
                double t = (double)(i - from) / SampleRate;
                s[i] += (float)(gain * voice(2 * Math.PI * freq * t, t, length));
            }
        }

        static float[] Buffer(double seconds) => new float[(int)Math.Round(seconds * SampleRate)];
        static double T(int i) => (double)i / SampleRate;

        /// <summary>Scales to the peak, then fades the first and last few milliseconds to silence.</summary>
        static float[] Finish(float[] s, double peak, double fade = 0.003)
        {
            double max = 0;
            foreach (float v in s) max = Math.Max(max, Math.Abs(v));
            double k = max > 0 ? peak / max : 0;
            int n = Math.Max(1, (int)(fade * SampleRate));
            for (int i = 0; i < s.Length; i++)
            {
                double g = k;
                if (i < n) g *= (double)i / n;
                if (i >= s.Length - n) g *= (double)(s.Length - 1 - i) / n;
                s[i] = (float)(s[i] * g);
            }
            return s;
        }

        /// <summary>Deterministic white noise in -1..1 (xorshift32).</summary>
        struct Noise
        {
            uint state;
            public Noise(uint seed) => state = seed == 0 ? 1u : seed;

            public double Next()
            {
                state ^= state << 13;
                state ^= state >> 17;
                state ^= state << 5;
                return state / (double)uint.MaxValue * 2 - 1;
            }
        }
    }
}
