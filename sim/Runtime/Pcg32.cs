using System;

namespace IndieToEmpire.Sim
{
    /// <summary>Deterministic PCG32 random generator (O'Neill, pcg-random.org). Same seed gives the same sequence on every platform.</summary>
    public sealed class Pcg32
    {
        private const ulong Multiplier = 6364136223846793005UL;

        /// <summary>Internal state; save it together with <see cref="Increment"/> to restore the exact sequence.</summary>
        public ulong State { get; private set; }

        /// <summary>Stream selector (always odd).</summary>
        public ulong Increment { get; private set; }

        /// <summary>Creates a generator from a seed and a stream id, like pcg32_srandom_r.</summary>
        public Pcg32(ulong seed, ulong stream = 54UL)
        {
            State = 0UL;
            Increment = (stream << 1) | 1UL;
            NextUInt();
            State += seed;
            NextUInt();
        }

        private Pcg32(ulong state, ulong increment, bool restore)
        {
            State = state;
            Increment = increment | 1UL;
        }

        /// <summary>Restores a generator from a saved <see cref="State"/> and <see cref="Increment"/>.</summary>
        public static Pcg32 Restore(ulong state, ulong increment) => new Pcg32(state, increment, true);

        /// <summary>Next uniformly distributed 32-bit value.</summary>
        public uint NextUInt()
        {
            ulong old = State;
            State = unchecked(old * Multiplier + Increment);
            uint xorShifted = (uint)(((old >> 18) ^ old) >> 27);
            int rot = (int)(old >> 59);
            return (xorShifted >> rot) | (xorShifted << ((-rot) & 31));
        }

        /// <summary>Uniform double in [0, 1).</summary>
        public double NextDouble() => NextUInt() * (1.0 / 4294967296.0);

        /// <summary>Uniform integer in [minInclusive, maxExclusive), without modulo bias.</summary>
        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), "maxExclusive must be greater than minInclusive.");
            uint range = (uint)((long)maxExclusive - minInclusive);
            uint threshold = unchecked((uint)-range) % range;
            while (true)
            {
                uint r = NextUInt();
                if (r >= threshold)
                    return (int)(minInclusive + (long)(r % range));
            }
        }

        /// <summary>Uniform double in [min, max).</summary>
        public double Range(double min, double max) => min + (max - min) * NextDouble();

        /// <summary>True with the given probability (0..1).</summary>
        public bool Chance(double probability) => NextDouble() < probability;

        /// <summary>Picks an index with probability proportional to its weight. Weights must be non-negative with a positive sum.</summary>
        public int PickWeighted(double[] weights)
        {
            if (weights == null || weights.Length == 0)
                throw new ArgumentException("weights must not be empty.", nameof(weights));
            double total = 0;
            foreach (double w in weights)
            {
                if (w < 0) throw new ArgumentException("weights must be non-negative.", nameof(weights));
                total += w;
            }
            if (total <= 0) throw new ArgumentException("weights must have a positive sum.", nameof(weights));
            double roll = NextDouble() * total;
            for (int i = 0; i < weights.Length; i++)
            {
                roll -= weights[i];
                if (roll < 0) return i;
            }
            for (int i = weights.Length - 1; i >= 0; i--)
                if (weights[i] > 0) return i;
            return weights.Length - 1;
        }
    }
}
