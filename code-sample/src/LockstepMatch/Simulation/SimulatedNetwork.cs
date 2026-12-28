using System;
using System.Collections.Generic;

namespace LockstepMatch.Simulation
{
    /// <summary>
    /// One direction of a network with losses, repetitions and delays. Packets overtake each other, because every one
    /// has its own delay. The same random seed always leads to the same faults.
    /// </summary>
    public sealed class SimulatedNetwork
    {
        private readonly Random _random;
        private readonly NetworkQuality _quality;
        private readonly List<(TimeSpan Arrival, Packet Packet)> _travelling = new List<(TimeSpan, Packet)>();
        private TimeSpan _now;

        public SimulatedNetwork(Random random, NetworkQuality quality)
        {
            _random = random;
            _quality = quality;
        }

        public int Sent { get; private set; }

        public int Lost { get; private set; }

        public int Repeated { get; private set; }

        public void Send(Packet packet)
        {
            Sent++;

            if (_random.NextDouble() < _quality.Lost)
            {
                Lost++;
                return;
            }

            _travelling.Add((_now + RandomDelay(), packet));

            if (_random.NextDouble() < _quality.Repeated)
            {
                Repeated++;
                _travelling.Add((_now + RandomDelay(), packet));
            }
        }

        public void Tick(TimeSpan elapsed, Action<Packet> receive)
        {
            _now += elapsed;

            List<(TimeSpan Arrival, Packet Packet)> arrived = _travelling.FindAll(item => item.Arrival <= _now);
            _travelling.RemoveAll(item => item.Arrival <= _now);
            arrived.Sort((left, right) => left.Arrival.CompareTo(right.Arrival));

            foreach ((_, Packet packet) in arrived)
            {
                receive(packet);
            }
        }

        private TimeSpan RandomDelay()
        {
            return _quality.ShortestDelay + ((_quality.LongestDelay - _quality.ShortestDelay) * _random.NextDouble());
        }
    }
}
