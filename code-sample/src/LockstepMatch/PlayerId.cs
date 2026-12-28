namespace LockstepMatch
{
    /// <summary>The two sides of a match. Player one always begins, so both sides start from the same state.</summary>
    public enum PlayerId
    {
        One,
        Two,
    }

    public static class PlayerIdExtensions
    {
        public static PlayerId Opponent(this PlayerId player)
        {
            return player == PlayerId.One ? PlayerId.Two : PlayerId.One;
        }
    }
}
