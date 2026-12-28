using System;

namespace LockstepMatch.Simulation
{
    /// <summary>How bad a simulated network is. The shares are between zero and one.</summary>
    public readonly struct NetworkQuality
    {
        public NetworkQuality(double lost, double repeated, TimeSpan shortestDelay, TimeSpan longestDelay)
        {
            Lost = lost;
            Repeated = repeated;
            ShortestDelay = shortestDelay;
            LongestDelay = longestDelay;
        }

        public double Lost { get; }

        public double Repeated { get; }

        public TimeSpan ShortestDelay { get; }

        public TimeSpan LongestDelay { get; }
    }
}
