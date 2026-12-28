using System;

namespace LockstepMatch
{
    /// <summary>
    /// One side of the match: its own copy of the state, the countdown and the connection. A game calls
    /// <see cref="Tick"/> once per frame and <see cref="Receive"/> for every packet.
    /// </summary>
    public sealed class MatchPeer
    {
        /// <summary>Without any packet for this long, the opponent counts as gone.</summary>
        public static readonly TimeSpan LongestSilence = TimeSpan.FromSeconds(10);

        private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(250);

        private readonly PlayerId _player;
        private readonly MatchRules _rules;
        private readonly ReliableChannel _channel;
        private TimeSpan _silence;

        public MatchPeer(PlayerId player, MatchRules rules, Action<Packet> transmit)
        {
            _player = player;
            _rules = rules;
            _channel = new ReliableChannel(transmit, OnOpponentMoved, Interval);
            Match = new Match(rules);
            TimeLeft = rules.TimePerQuestion;
        }

        /// <summary>Raised on both sides for every move, with the player who made it.</summary>
        public event Action<PlayerId, Move>? Moved;

        public Match Match { get; }

        public TimeSpan TimeLeft { get; private set; }

        public bool IsMyTurn => !Match.IsOver && Match.Turn == _player;

        public bool IsOpponentGone => _silence >= LongestSilence;

        /// <summary>The match has ended, and the opponent has confirmed every move of this side.</summary>
        public bool IsSettled => Match.IsOver && _channel.IsEverythingConfirmed;

        /// <summary>Returns false when it is not the turn of this player.</summary>
        public bool Answer(bool isCorrect)
        {
            return Play(isCorrect ? Move.CorrectAnswer : Move.WrongAnswer);
        }

        public void Receive(Packet packet)
        {
            _silence = TimeSpan.Zero;
            _channel.Receive(packet);
        }

        public void Tick(TimeSpan elapsed)
        {
            _silence += elapsed;
            _channel.Tick(elapsed);

            if (Match.IsOver)
            {
                return;
            }

            TimeLeft = TimeLeft > elapsed ? TimeLeft - elapsed : TimeSpan.Zero;

            // Both sides show a countdown, but only the side of the active player decides that the time is over.
            if (TimeLeft == TimeSpan.Zero)
            {
                Play(Move.TimeExpired);
            }
        }

        private bool Play(Move move)
        {
            if (!TryApply(_player, move))
            {
                return false;
            }

            _channel.Send(move);
            return true;
        }

        private void OnOpponentMoved(Move move)
        {
            TryApply(_player.Opponent(), move);
        }

        private bool TryApply(PlayerId player, Move move)
        {
            if (!Match.TryApply(player, move))
            {
                return false;
            }

            TimeLeft = _rules.TimePerQuestion;
            Moved?.Invoke(player, move);
            return true;
        }
    }
}
