using System;
using LockstepMatch.Simulation;
using NUnit.Framework;

namespace LockstepMatch.Tests
{
    /// <summary>Complete matches over networks that lose, repeat, delay and swap packets.</summary>
    public class BadNetworkTests
    {
        private const int Matches = 500;

        private static readonly MatchRules Rules = new MatchRules(2, 10, TimeSpan.FromSeconds(20));

        [TestCase(0.0, 0.0, TestName = "Both sides agree after 500 matches without losses")]
        [TestCase(0.3, 0.2, TestName = "Both sides agree after 500 matches with 30% losses")]
        [TestCase(0.6, 0.4, TestName = "Both sides agree after 500 matches with 60% losses")]
        public void Both_sides_agree(double lost, double repeated)
        {
            for (int seed = 0; seed < Matches; seed++)
            {
                SimulatedMatch match = NewMatch(seed, lost, repeated);

                Assert.That(match.PlayUntilSettled(TimeSpan.FromHours(1)), Is.True, $"Match {seed} does not end");
                Assert.That(match.One.Match.HasSameStateAs(match.Two.Match), Is.True, $"Match {seed} differs");
            }
        }

        [Test]
        public void The_same_seed_leads_to_the_same_match()
        {
            SimulatedMatch first = NewMatch(seed: 7, lost: 0.3, repeated: 0.2);
            SimulatedMatch second = NewMatch(seed: 7, lost: 0.3, repeated: 0.2);

            first.PlayUntilSettled(TimeSpan.FromHours(1));
            second.PlayUntilSettled(TimeSpan.FromHours(1));

            Assert.That(second.Duration, Is.EqualTo(first.Duration));
            Assert.That(second.FromOne.Lost, Is.EqualTo(first.FromOne.Lost));
            Assert.That(second.One.Match.HasSameStateAs(first.One.Match), Is.True);
        }

        [Test]
        public void Without_any_connection_no_side_invents_a_result()
        {
            SimulatedMatch match = NewMatch(seed: 1, lost: 1.0, repeated: 0.0);

            Assert.That(match.PlayUntilSettled(TimeSpan.FromMinutes(5)), Is.False);
            Assert.That(match.One.IsOpponentGone, Is.True);
            Assert.That(match.Two.IsOpponentGone, Is.True);
            Assert.That(match.Two.Match.AnsweredBy(PlayerId.One), Is.Zero);
        }

        private static SimulatedMatch NewMatch(int seed, double lost, double repeated)
        {
            var quality = new NetworkQuality(
                lost, repeated, TimeSpan.FromMilliseconds(40), TimeSpan.FromMilliseconds(900));

            return new SimulatedMatch(seed, Rules, quality);
        }
    }
}
