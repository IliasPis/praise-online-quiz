using System;
using System.Globalization;
using LockstepMatch;
using LockstepMatch.Simulation;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var rules = new MatchRules(questionsPerTurn: 2, questionsPerPlayer: 4, TimeSpan.FromSeconds(20));
var quality = new NetworkQuality(0.3, 0.2, TimeSpan.FromMilliseconds(40), TimeSpan.FromMilliseconds(900));
var match = new SimulatedMatch(seed: 11, rules, quality);

Console.WriteLine("Network: 30% of the packets are lost, 20% arrive twice, each one takes 40 to 900 ms.");
Console.WriteLine();
Console.WriteLine("    time  side  sees");
match.One.Moved += (player, move) => Report("One", match.One, player, move);
match.Two.Moved += (player, move) => Report("Two", match.Two, player, move);
match.PlayUntilSettled(TimeSpan.FromMinutes(10));

int sent = match.FromOne.Sent + match.FromTwo.Sent;
int lost = match.FromOne.Lost + match.FromTwo.Lost;
int repeated = match.FromOne.Repeated + match.FromTwo.Repeated;
Console.WriteLine();
Console.WriteLine($"Packets: {sent} sent, {lost} lost, {repeated} repeated.");
Console.WriteLine($"Side One ends with {match.One.Match}.");
Console.WriteLine($"Side Two ends with {match.Two.Match}.");

int equal = 0;

for (int seed = 0; seed < 1000; seed++)
{
    var next = new SimulatedMatch(seed, rules, quality);
    equal += next.PlayUntilSettled(TimeSpan.FromHours(1)) && next.One.Match.HasSameStateAs(next.Two.Match) ? 1 : 0;
}

Console.WriteLine($"Of 1,000 further matches, {equal:N0} end with the same result on both sides.");
return equal == 1000 ? 0 : 1;

void Report(string side, MatchPeer peer, PlayerId player, Move move)
{
    Console.WriteLine($"{match.Duration.TotalSeconds,6:F1} s  {side,-4}  player {player}: {move,-13}  {peer.Match}");
}
