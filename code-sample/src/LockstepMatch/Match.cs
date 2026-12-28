using System;

namespace LockstepMatch
{
    /// <summary>
    /// The complete state of a match. It changes only through <see cref="TryApply"/> and depends on nothing else, so
    /// two copies that receive the same moves in the same order are always equal.
    /// </summary>
    public sealed class Match
    {
        private readonly MatchRules _rules;
        private readonly int[] _scores = new int[2];
        private readonly int[] _answered = new int[2];
        private int _answeredInTurn;

        public Match(MatchRules rules)
        {
            _rules = rules;
        }

        public PlayerId Turn { get; private set; } = PlayerId.One;

        public bool IsOver { get; private set; }

        public int ScoreOf(PlayerId player)
        {
            return _scores[(int)player];
        }

        public int AnsweredBy(PlayerId player)
        {
            return _answered[(int)player];
        }

        /// <summary>
        /// Applies a move and returns true, or returns false and changes nothing when it is not the turn of the player.
        /// Only the active player can move, so there is never a conflict between two moves.
        /// </summary>
        public bool TryApply(PlayerId player, Move move)
        {
            if (IsOver || player != Turn)
            {
                return false;
            }

            if (move == Move.CorrectAnswer)
            {
                _scores[(int)player]++;
            }

            _answered[(int)player]++;
            _answeredInTurn++;

            if (_answeredInTurn == _rules.QuestionsPerTurn || HasFinished(player))
            {
                EndTurn();
            }

            return true;
        }

        /// <summary>Compares everything that decides how the match continues.</summary>
        public bool HasSameStateAs(Match other)
        {
            return Turn == other.Turn
                && IsOver == other.IsOver
                && _answeredInTurn == other._answeredInTurn
                && _scores.AsSpan().SequenceEqual(other._scores)
                && _answered.AsSpan().SequenceEqual(other._answered);
        }

        public override string ToString()
        {
            return $"One {_scores[0]} : {_scores[1]} Two" + (IsOver ? ", over" : $", turn of player {Turn}");
        }

        private void EndTurn()
        {
            _answeredInTurn = 0;
            Turn = Turn.Opponent();

            // Player one begins and therefore finishes first. The match ends when player one would have to go on.
            IsOver = HasFinished(Turn);
        }

        private bool HasFinished(PlayerId player)
        {
            return _answered[(int)player] == _rules.QuestionsPerPlayer;
        }
    }
}
