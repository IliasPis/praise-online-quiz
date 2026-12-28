using System;

namespace LockstepMatch.Simulation
{
    /// <summary>
    /// Plays a complete match between two sides that are connected only by two simulated networks. The players think
    /// for a random time and sometimes for too long.
    /// </summary>
    public sealed class SimulatedMatch
    {
        private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(50);

        private readonly Random _random;
        private readonly MatchRules _rules;
        private TimeSpan _thinking;

        public SimulatedMatch(int seed, MatchRules rules, NetworkQuality quality)
        {
            _random = new Random(seed);
            _rules = rules;
            FromOne = new SimulatedNetwork(_random, quality);
            FromTwo = new SimulatedNetwork(_random, quality);
            One = new MatchPeer(PlayerId.One, rules, FromOne.Send);
            Two = new MatchPeer(PlayerId.Two, rules, FromTwo.Send);
            _thinking = TimeToThink();
        }

        public MatchPeer One { get; }

        public MatchPeer Two { get; }

        public SimulatedNetwork FromOne { get; }

        public SimulatedNetwork FromTwo { get; }

        public TimeSpan Duration { get; private set; }

        /// <summary>Returns true when both sides have settled the match, and false when the limit comes first.</summary>
        public bool PlayUntilSettled(TimeSpan limit)
        {
            while (!(One.IsSettled && Two.IsSettled))
            {
                if (Duration >= limit)
                {
                    return false;
                }

                Step();
            }

            return true;
        }

        private void Step()
        {
            Duration += Frame;
            One.Tick(Frame);
            Two.Tick(Frame);
            FromOne.Tick(Frame, Two.Receive);
            FromTwo.Tick(Frame, One.Receive);

            _thinking -= Frame;

            if (_thinking > TimeSpan.Zero)
            {
                return;
            }

            _thinking = TimeToThink();
            MatchPeer active = One.IsMyTurn ? One : Two;
            active.Answer(isCorrect: _random.NextDouble() < 0.6);
        }

        private TimeSpan TimeToThink()
        {
            return _rules.TimePerQuestion * (1.2 * _random.NextDouble());
        }
    }
}
