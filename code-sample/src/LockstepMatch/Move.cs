namespace LockstepMatch
{
    /// <summary>
    /// What the active player can do. Moves are the only thing that travels between the two sides: neither scores nor
    /// turns are ever sent, because each side works them out from the same moves.
    /// </summary>
    public enum Move
    {
        CorrectAnswer,
        WrongAnswer,
        TimeExpired,
    }
}
