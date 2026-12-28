using System;

namespace LockstepMatch
{
    /// <summary>The rules that both sides know before the match begins.</summary>
    public sealed class MatchRules
    {
        public MatchRules(int questionsPerTurn, int questionsPerPlayer, TimeSpan timePerQuestion)
        {
            QuestionsPerTurn = Positive(questionsPerTurn, nameof(questionsPerTurn));
            QuestionsPerPlayer = Positive(questionsPerPlayer, nameof(questionsPerPlayer));
            TimePerQuestion = timePerQuestion > TimeSpan.Zero
                ? timePerQuestion
                : throw new ArgumentOutOfRangeException(nameof(timePerQuestion));
        }

        public int QuestionsPerTurn { get; }

        public int QuestionsPerPlayer { get; }

        public TimeSpan TimePerQuestion { get; }

        private static int Positive(int value, string name)
        {
            return value > 0 ? value : throw new ArgumentOutOfRangeException(name);
        }
    }
}
