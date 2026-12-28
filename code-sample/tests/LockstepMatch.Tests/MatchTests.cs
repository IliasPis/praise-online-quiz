using System;
using NUnit.Framework;

namespace LockstepMatch.Tests
{
    public class MatchTests
    {
        [Test]
        public void The_turn_passes_after_the_agreed_number_of_questions()
        {
            Match match = NewMatch(questionsPerTurn: 2, questionsPerPlayer: 4);

            match.TryApply(PlayerId.One, Move.CorrectAnswer);
            Assert.That(match.Turn, Is.EqualTo(PlayerId.One));

            match.TryApply(PlayerId.One, Move.WrongAnswer);
            Assert.That(match.Turn, Is.EqualTo(PlayerId.Two));
        }

        [Test]
        public void Only_a_correct_answer_gives_a_point()
        {
            Match match = NewMatch(questionsPerTurn: 3, questionsPerPlayer: 3);

            match.TryApply(PlayerId.One, Move.CorrectAnswer);
            match.TryApply(PlayerId.One, Move.WrongAnswer);
            match.TryApply(PlayerId.One, Move.TimeExpired);

            Assert.That(match.ScoreOf(PlayerId.One), Is.EqualTo(1));
            Assert.That(match.AnsweredBy(PlayerId.One), Is.EqualTo(3));
        }

        [Test]
        public void A_move_out_of_turn_changes_nothing()
        {
            Match match = NewMatch(questionsPerTurn: 2, questionsPerPlayer: 4);

            Assert.That(match.TryApply(PlayerId.Two, Move.CorrectAnswer), Is.False);
            Assert.That(match.HasSameStateAs(NewMatch(questionsPerTurn: 2, questionsPerPlayer: 4)), Is.True);
        }

        [TestCase(2, 6)]
        [TestCase(2, 5, Description = "The last turn is shorter than the others")]
        [TestCase(4, 3, Description = "One turn is longer than the whole match")]
        public void The_match_ends_when_both_players_have_answered_everything(int perTurn, int perPlayer)
        {
            Match match = NewMatch(perTurn, perPlayer);

            for (int move = 0; move < 2 * perPlayer; move++)
            {
                Assert.That(match.IsOver, Is.False);
                Assert.That(match.TryApply(match.Turn, Move.WrongAnswer), Is.True);
            }

            Assert.That(match.IsOver, Is.True);
            Assert.That(match.AnsweredBy(PlayerId.One), Is.EqualTo(perPlayer));
            Assert.That(match.AnsweredBy(PlayerId.Two), Is.EqualTo(perPlayer));
            Assert.That(match.TryApply(match.Turn, Move.CorrectAnswer), Is.False);
        }

        [Test]
        public void Rules_without_questions_or_time_are_refused()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new MatchRules(0, 1, TimeSpan.FromSeconds(1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new MatchRules(1, 0, TimeSpan.FromSeconds(1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new MatchRules(1, 1, TimeSpan.Zero));
        }

        private static Match NewMatch(int questionsPerTurn, int questionsPerPlayer)
        {
            return new Match(new MatchRules(questionsPerTurn, questionsPerPlayer, TimeSpan.FromSeconds(20)));
        }
    }
}
