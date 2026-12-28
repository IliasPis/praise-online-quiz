namespace LockstepMatch
{
    /// <summary>
    /// What is sent over the network: a numbered move, or only a sign of life. Every packet also confirms which moves
    /// of the other side have arrived, so there are no separate confirmations.
    /// </summary>
    public readonly struct Packet
    {
        private Packet(int number, Move move, int confirmed)
        {
            Number = number;
            Move = move;
            Confirmed = confirmed;
        }

        /// <summary>The position of the move in the order of its sender, beginning with one. Zero means no move.</summary>
        public int Number { get; }

        public Move Move { get; }

        /// <summary>All moves of the receiver up to this number have arrived.</summary>
        public int Confirmed { get; }

        public static Packet WithMove(int number, Move move, int confirmed)
        {
            return new Packet(number, move, confirmed);
        }

        public static Packet SignOfLife(int confirmed)
        {
            return new Packet(0, default, confirmed);
        }
    }
}
