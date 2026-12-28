# Code sample: one match on two computers

A small C# library for a turn-based match between two players, with its tests and a demo. Each computer keeps its own copy of the match, and only the moves travel between them. Both copies stay equal, even when the network loses, repeats, delays or swaps packets.

> [!NOTE]
> This code was written for this repository in December 2026. It is not part of PRAISE and contains no code from the game. It is a general solution for a problem that the game also has: two players, one state and an unreliable connection.

## What it shows

| Topic | Code | Tests |
|---|---|---|
| A state that changes only through moves | [`Match`](src/LockstepMatch/Match.cs) | [`MatchTests`](tests/LockstepMatch.Tests/MatchTests.cs) |
| Numbered packets, confirmations and repetition | [`ReliableChannel`](src/LockstepMatch/ReliableChannel.cs) | [`ReliableChannelTests`](tests/LockstepMatch.Tests/ReliableChannelTests.cs) |
| One side of the match: turns, countdown and an opponent who leaves | [`MatchPeer`](src/LockstepMatch/MatchPeer.cs) | [`MatchPeerTests`](tests/LockstepMatch.Tests/MatchPeerTests.cs) |
| 1,500 complete matches over simulated networks, with up to 60% losses | [`Simulation`](src/LockstepMatch/Simulation) | [`BadNetworkTests`](tests/LockstepMatch.Tests/BadNetworkTests.cs) |

## How it works

```mermaid
flowchart LR
    subgraph one["Computer of player one"]
        match1["Match<br>complete state"] <--> peer1["MatchPeer<br>turns, countdown"] <--> channel1["Reliable<br>Channel"]
    end
    subgraph two["Computer of player two"]
        channel2["Reliable<br>Channel"] <--> peer2["MatchPeer<br>turns, countdown"] <--> match2["Match<br>complete state"]
    end
    channel1 <-->|"numbered moves,<br>confirmations"| channel2
```

1. **The state follows from the moves.** `Match` depends only on the rules and on the moves that it receives. Two copies with the same moves in the same order are always equal, so neither the score nor the turn has to be sent.
2. **Only one side decides at a time.** A move counts only if it comes from the active player. Both screens show the countdown, but only the side of the active player declares that the time is over. Two moves can never contradict each other.
3. **Every move has a number.** The receiver delivers move 5 only after move 4. A move that arrives too early waits, and one that arrives twice is ignored.
4. **Every packet confirms.** It carries the number of the last move that has arrived. A move without a confirmation is sent again every 250 milliseconds.

## Decisions

- **Moves instead of states.** A move is only a few bytes, and each side checks it against the rules. In return, the rules must give the same result on both computers. For this reason `Match` uses no clock and no random numbers. The sample in [revive-5-0-quiz](https://github.com/IliasPis/revive-5-0-quiz/tree/main/code-sample) shows the opposite approach, in which one side sends the whole state.
- **A simulated network instead of a real one.** The tests need no server and no waiting time. A random seed repeats the same faults, so a match that fails once fails again in the debugger.
- **Limits.** Each side trusts the moves of the other one. A competition with prizes would need a server that checks the answers. A player who loses the connection is recognised after ten seconds of silence, but cannot join the same match again.

## Run it

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

You need the .NET SDK, version 10 or newer. The library has no dependencies and no reference to an engine. It targets .NET Standard 2.1 and C# 9, which are the versions that Unity 2022.3 supports. In a game, a component would call `Tick` once per frame and hand the packets to the network library.

<details>
<summary>Output of the demo</summary>

```text
Network: 30% of the packets are lost, 20% arrive twice, each one takes 40 to 900 ms.

    time  side  sees
  11.4 s  One   player One: CorrectAnswer  One 1 : 0 Two, turn of player One
  11.7 s  Two   player One: CorrectAnswer  One 1 : 0 Two, turn of player One
  28.6 s  One   player One: CorrectAnswer  One 2 : 0 Two, turn of player Two
  29.2 s  Two   player One: CorrectAnswer  One 2 : 0 Two, turn of player Two
  33.7 s  Two   player Two: CorrectAnswer  One 2 : 1 Two, turn of player Two
  33.8 s  One   player Two: CorrectAnswer  One 2 : 1 Two, turn of player Two
  48.8 s  Two   player Two: WrongAnswer    One 2 : 1 Two, turn of player One
  49.4 s  One   player Two: WrongAnswer    One 2 : 1 Two, turn of player One
  69.3 s  One   player One: TimeExpired    One 2 : 1 Two, turn of player One
  70.0 s  Two   player One: TimeExpired    One 2 : 1 Two, turn of player One
  70.9 s  One   player One: WrongAnswer    One 2 : 1 Two, turn of player Two
  71.3 s  Two   player One: WrongAnswer    One 2 : 1 Two, turn of player Two
  82.9 s  Two   player Two: CorrectAnswer  One 2 : 2 Two, turn of player Two
  83.5 s  One   player Two: CorrectAnswer  One 2 : 2 Two, turn of player Two
 100.5 s  Two   player Two: WrongAnswer    One 2 : 2 Two, over
 101.2 s  One   player Two: WrongAnswer    One 2 : 2 Two, over

Packets: 826 sent, 251 lost, 110 repeated.
Side One ends with One 2 : 2 Two, over.
Side Two ends with One 2 : 2 Two, over.
Of 1,000 further matches, 1,000 end with the same result on both sides.
```

</details>
