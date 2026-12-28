using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace LockstepMatch.Tests
{
    public class MatchPeerTests
    {
        private static readonly MatchRules Rules = new MatchRules(2, 4, TimeSpan.FromSeconds(20));

        [Test]
        public void The_time_of_the_active_player_runs_out_on_both_sides_as_one_move()
        {
            (MatchPeer one, MatchPeer two) = Connected();

            one.Tick(Rules.TimePerQuestion);
            two.Tick(Rules.TimePerQuestion);

            Assert.That(one.Match.AnsweredBy(PlayerId.One), Is.EqualTo(1));
            Assert.That(two.Match.HasSameStateAs(one.Match), Is.True);
        }

        [Test]
        public void The_waiting_side_never_decides_that_the_time_is_over()
        {
            var two = new MatchPeer(PlayerId.Two, Rules, _ => { });

            two.Tick(Rules.TimePerQuestion * 3);

            Assert.That(two.TimeLeft, Is.EqualTo(TimeSpan.Zero));
            Assert.That(two.Match.AnsweredBy(PlayerId.One), Is.Zero);
        }

        [Test]
        public void An_answer_out_of_turn_is_neither_applied_nor_sent()
        {
            var sent = new List<Packet>();
            var two = new MatchPeer(PlayerId.Two, Rules, sent.Add);

            Assert.That(two.Answer(isCorrect: true), Is.False);
            Assert.That(sent, Is.Empty);
        }

        [Test]
        public void Every_move_restarts_the_countdown_on_both_sides()
        {
            (MatchPeer one, MatchPeer two) = Connected();
            one.Tick(TimeSpan.FromSeconds(8));
            two.Tick(TimeSpan.FromSeconds(8));

            one.Answer(isCorrect: true);

            Assert.That(one.TimeLeft, Is.EqualTo(Rules.TimePerQuestion));
            Assert.That(two.TimeLeft, Is.EqualTo(Rules.TimePerQuestion));
        }

        [Test]
        public void After_a_long_silence_the_opponent_counts_as_gone()
        {
            var one = new MatchPeer(PlayerId.One, Rules, _ => { });

            one.Tick(MatchPeer.LongestSilence - TimeSpan.FromSeconds(1));
            Assert.That(one.IsOpponentGone, Is.False);

            one.Tick(TimeSpan.FromSeconds(1));
            Assert.That(one.IsOpponentGone, Is.True);

            one.Receive(Packet.SignOfLife(confirmed: 0));
            Assert.That(one.IsOpponentGone, Is.False);
        }

        /// <summary>Two sides with a perfect connection: every packet arrives at once.</summary>
        private static (MatchPeer One, MatchPeer Two) Connected()
        {
            MatchPeer? two = null;
            var one = new MatchPeer(PlayerId.One, Rules, packet => two!.Receive(packet));
            two = new MatchPeer(PlayerId.Two, Rules, one.Receive);
            return (one, two);
        }
    }
}
