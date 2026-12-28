using System;
using System.Collections.Generic;

namespace LockstepMatch
{
    /// <summary>
    /// Delivers every move exactly once and in the order in which it was sent, over a network that may lose, repeat,
    /// delay or swap packets.
    /// </summary>
    public sealed class ReliableChannel
    {
        private readonly Action<Packet> _transmit;
        private readonly Action<Move> _deliver;
        private readonly TimeSpan _interval;
        private readonly Queue<(int Number, Move Move)> _unconfirmed = new Queue<(int, Move)>();
        private readonly Dictionary<int, Move> _early = new Dictionary<int, Move>();
        private TimeSpan _sinceTransmission;
        private int _lastSent;
        private int _lastDelivered;

        /// <param name="transmit">Hands a packet to the network.</param>
        /// <param name="deliver">Receives the moves of the other side.</param>
        /// <param name="interval">After this time unconfirmed moves are sent again, or a sign of life.</param>
        public ReliableChannel(Action<Packet> transmit, Action<Move> deliver, TimeSpan interval)
        {
            _transmit = transmit;
            _deliver = deliver;
            _interval = interval;
        }

        public bool IsEverythingConfirmed => _unconfirmed.Count == 0;

        public void Send(Move move)
        {
            _lastSent++;
            _unconfirmed.Enqueue((_lastSent, move));
            _transmit(Packet.WithMove(_lastSent, move, _lastDelivered));
        }

        public void Receive(Packet packet)
        {
            while (_unconfirmed.Count > 0 && _unconfirmed.Peek().Number <= packet.Confirmed)
            {
                _unconfirmed.Dequeue();
            }

            // A repeated move has a number that was already delivered. A move that overtook another one has to wait.
            if (packet.Number > _lastDelivered)
            {
                _early[packet.Number] = packet.Move;
            }

            while (_early.Remove(_lastDelivered + 1, out Move next))
            {
                _lastDelivered++;
                _deliver(next);
            }
        }

        public void Tick(TimeSpan elapsed)
        {
            _sinceTransmission += elapsed;

            if (_sinceTransmission < _interval)
            {
                return;
            }

            _sinceTransmission = TimeSpan.Zero;

            if (IsEverythingConfirmed)
            {
                _transmit(Packet.SignOfLife(_lastDelivered));
                return;
            }

            // The copy is needed because a confirmation may arrive while the moves are being sent.
            foreach ((int number, Move move) in _unconfirmed.ToArray())
            {
                _transmit(Packet.WithMove(number, move, _lastDelivered));
            }
        }
    }
}
