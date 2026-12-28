using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace LockstepMatch.Tests
{
    public class ReliableChannelTests
    {
        private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(200);

        private readonly List<Packet> _transmitted = new List<Packet>();
        private readonly List<Move> _delivered = new List<Move>();
        private ReliableChannel _channel = null!;

        [SetUp]
        public void Open_a_new_channel()
        {
            _transmitted.Clear();
            _delivered.Clear();
            _channel = new ReliableChannel(_transmitted.Add, _delivered.Add, Interval);
        }

        [Test]
        public void Moves_that_arrive_in_the_wrong_order_are_delivered_in_the_right_one()
        {
            _channel.Receive(Packet.WithMove(3, Move.TimeExpired, confirmed: 0));
            _channel.Receive(Packet.WithMove(2, Move.WrongAnswer, confirmed: 0));
            Assert.That(_delivered, Is.Empty);

            _channel.Receive(Packet.WithMove(1, Move.CorrectAnswer, confirmed: 0));
            Assert.That(_delivered, Is.EqualTo(new[] { Move.CorrectAnswer, Move.WrongAnswer, Move.TimeExpired }));
        }

        [Test]
        public void A_repeated_move_is_delivered_once()
        {
            Packet packet = Packet.WithMove(1, Move.CorrectAnswer, confirmed: 0);

            _channel.Receive(packet);
            _channel.Receive(packet);

            Assert.That(_delivered, Has.Count.EqualTo(1));
        }

        [Test]
        public void A_move_is_sent_again_until_it_is_confirmed()
        {
            _channel.Send(Move.CorrectAnswer);
            _channel.Tick(Interval);
            _channel.Tick(Interval);
            Assert.That(_transmitted.FindAll(packet => packet.Number == 1), Has.Count.EqualTo(3));

            _channel.Receive(Packet.SignOfLife(confirmed: 1));
            Assert.That(_channel.IsEverythingConfirmed, Is.True);

            _transmitted.Clear();
            _channel.Tick(Interval);
            Assert.That(_transmitted.TrueForAll(packet => packet.Number == 0), Is.True);
        }

        [Test]
        public void A_confirmation_covers_all_moves_before_it()
        {
            _channel.Send(Move.CorrectAnswer);
            _channel.Send(Move.WrongAnswer);
            _channel.Send(Move.TimeExpired);

            _channel.Receive(Packet.SignOfLife(confirmed: 2));
            _transmitted.Clear();
            _channel.Tick(Interval);

            Assert.That(_transmitted, Has.Count.EqualTo(1));
            Assert.That(_transmitted[0].Number, Is.EqualTo(3));
        }

        [Test]
        public void Without_moves_the_channel_sends_signs_of_life()
        {
            _channel.Receive(Packet.WithMove(1, Move.CorrectAnswer, confirmed: 0));
            _channel.Tick(Interval);

            Assert.That(_transmitted, Has.Count.EqualTo(1));
            Assert.That(_transmitted[0].Number, Is.Zero);
            Assert.That(_transmitted[0].Confirmed, Is.EqualTo(1));
        }
    }
}
