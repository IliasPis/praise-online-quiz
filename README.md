# PRAISE

**A two-player online quiz for schools, built with Unity and C#.** Two pupils meet in a room, roll a die that selects the subject and answer in turns, while the turn, the score and the timer stay synchronised between their browsers. I designed and developed the game for Innovation Hive, as part of a European project on resilience to radicalisation.

<p align="center">
  <img src="docs/images/start-screen.webp" width="100%" alt="Start screen of PRAISE in Greek, with the list of the five languages">
</p>

**[Play the game on praise-game.eu](https://praise-game.eu/)** (an account is required)

[My contribution](#my-programming-contribution) · [Architecture](#architecture) · [Code sample in C#](#code-sample)

<table>
  <tr><th align="left" scope="row">Role</th><td>Game Developer, for Innovation Hive</td></tr>
  <tr><th align="left" scope="row">Period</th><td>September 2024 to February 2025</td></tr>
  <tr><th align="left" scope="row">Built with</th><td>Unity 2022.3, C#, Photon PUN, WebGL, Supabase</td></tr>
  <tr><th align="left" scope="row">Languages</th><td>English, Greek, Italian, Romanian, Swedish</td></tr>
  <tr><th align="left" scope="row">Status</th><td>Completed, available in the browser</td></tr>
</table>

> [!NOTE]
> This repository is a case study with a separate [code sample in C#](code-sample). The source code of the game is not included, because the game was developed for Innovation Hive and the Unity project contains commercial packs that may not be passed on. The code in `code-sample` was written for this repository, is not part of the game and contains no code from it.

## The game

Each round begins with the die. Its colour selects one of eight subjects, such as critical thinking, democratic behaviour or intercultural dialogue, and the player has one minute to answer. After two questions the turn passes to the other player. A match lasts up to twenty minutes, so it fits into one school lesson and leaves time to discuss the answers.

Two pupils who know each other use a room with a six-character code. A quick match searches for an opponent for sixty seconds. A pupil can also play alone, with eighteen questions and the same time limit.

## My programming contribution

| Part of the game | What I developed | Technical implementation |
|---|---|---|
| Online match | The two-player mode, with the turn, the score and the timer synchronised on both screens | Four custom events of Photon PUN, sent with reliable delivery. Only the browser of the current player accepts an answer |
| Rooms | A six-character code for friends and a quick match for everyone else | Rooms for two players. The quick match joins an open room or creates one, and a countdown of 60 seconds limits the search |
| Die | Six colours, eight subjects and questions that are not repeated | A coroutine shows the colours at growing intervals. The subject is selected at random from those that still have questions |
| Special cases | No opponent found, a player who leaves, time that runs out | Callbacks of Photon for a failed search and for a player who leaves, and a timer for each question |
| Languages and browser | The game in five languages and the version for the browser | A question bank for each language, localised interface texts and a WebGL build |

The questions belong to the educational partners of PRAISE. Most of the interface graphics come from commercial packs.

## Architecture

```mermaid
flowchart LR
    one["Browser of player 1<br><br>rules of the match<br>all questions, five languages"]
    room{{"Photon room<br>for two players"}}
    two["Browser of player 2<br><br>rules of the match<br>all questions, five languages"]
    one <-->|"turn, score,<br>time, finished"| room
    room <-->|"turn, score,<br>time, finished"| two
```

Each browser runs a complete copy of the game, with all the questions in all five languages. The two copies share a Photon room and exchange only what the other side cannot know: **whose turn it is, the score, the remaining time and the fact that a player has finished**. A question never travels between the browsers, so every message is small: a flag, two numbers or a time.

Accounts are stored in Supabase and are separate from the match.

## How the two browsers stay synchronised

```mermaid
sequenceDiagram
    participant A as Browser of player 1
    participant P as Photon room
    participant B as Browser of player 2
    Note over A,B: Player 1 created the room and begins
    A->>A: Roll the die, open a question
    A->>P: Remaining time
    P->>B: Remaining time
    A->>A: Check the answer
    A->>P: Score
    P->>B: Score
    Note over A: Second question,<br>same steps
    A->>P: Change of turn
    P->>B: Change of turn
    B->>B: Roll the die, open a question
```

1. **The same start.** The player who creates the room is always the first player. Both browsers know this before the first message arrives, so they begin from the same state.
2. **One player acts at a time.** Only the browser of the current player accepts an answer. The other player follows the same timer and waits.
3. **One time message for each question.** The remaining time is sent when a question opens. Each browser then counts down on its own, without a message every second.

All four types of message use the reliable mode of Photon, which repeats a message until it has arrived. A lost change of turn would leave both players waiting.

## The die

The die shows its colours in quick succession, slows down and stops on one of them. A colour can stand for more than one subject. In that case the game selects one that still has questions, and if there are none left, the player rolls again. A player never sees the same question twice in a match.

## When a match does not go as planned

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Search: quick match
    [*] --> Room: create a room or enter a code
    Search --> Room: opponent found
    Search --> Choice: nobody after 60 seconds
    Choice --> Search: try again
    Choice --> Solo: play alone
    Room --> Match: both players are ready
    Match --> Result: both players have finished
    Match --> Menu: a player leaves
```

- **No opponent.** The quick match looks for an open room and creates one if there is none. After sixty seconds without an opponent, the player can try again or play alone.
- **A player leaves.** The other player is informed and returns to the start screen.
- **Time runs out.** The question gives no points and the game continues with the next one.
- **One player finishes first.** The game waits for the other player and then shows the result to both.

## A decision and its cost

All the questions are part of the game itself. A match needs no separate content server, and in return a corrected question needs a new version of the game.

## Code sample

[![Code sample](https://github.com/IliasPis/praise-online-quiz/actions/workflows/code-sample.yml/badge.svg)](https://github.com/IliasPis/praise-online-quiz/actions/workflows/code-sample.yml)

The folder [`code-sample`](code-sample) contains a small C# library for the central question of every online match: **how do two computers keep the same state when the network loses, repeats, delays or swaps messages?** It has 22 tests, and three of them play 500 complete matches each, with up to 60% of the packets lost.

| Topic | Code | Tests |
|---|---|---|
| A state that changes only through moves | [`Match`](code-sample/src/LockstepMatch/Match.cs) | [`MatchTests`](code-sample/tests/LockstepMatch.Tests/MatchTests.cs) |
| Numbered packets, confirmations and repetition | [`ReliableChannel`](code-sample/src/LockstepMatch/ReliableChannel.cs) | [`ReliableChannelTests`](code-sample/tests/LockstepMatch.Tests/ReliableChannelTests.cs) |
| Turns, countdown and an opponent who leaves | [`MatchPeer`](code-sample/src/LockstepMatch/MatchPeer.cs) | [`MatchPeerTests`](code-sample/tests/LockstepMatch.Tests/MatchPeerTests.cs) |
| Complete matches over a simulated network | [`Simulation`](code-sample/src/LockstepMatch/Simulation) | [`BadNetworkTests`](code-sample/tests/LockstepMatch.Tests/BadNetworkTests.cs) |

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

The [documentation of the sample](code-sample/README.md) explains the structure, the decisions and the limits. In the game itself, the reliable delivery is a function of Photon. The sample shows how such a function works. The sample of [Revive 5.0](https://github.com/IliasPis/revive-5-0-quiz#code-sample) follows the opposite approach.

## Credits and funding

- **Development of the game:** [Innovation Hive](https://innovationhive.eu/innohive-projects/praise/), as a partner in PRAISE
- **Educational content:** the partners of [PRAISE](https://praiseproject.eu/), which are Sandgärdskolan (Sweden), Innovation Hive and Stimmuli for Social Change (Greece), Liceul Teoretic Marin Preda (Romania), Center for Social Innovation (Cyprus), De La Salle College and I and F Education and Development (Ireland), and Petit Pas (Italy)
- **Interface graphics:** GUI Pro by Layer Lab
- **Localisation tool:** I2 Localization by Inter Illusion

PRAISE: Preventing Radicalization Within European School Education, co-funded by the European Union (Erasmus+ 2023-1-SE01-KA220-SCH-000152241).

Funded by the European Union. Views and opinions expressed are however those of the author(s) only and do not necessarily reflect those of the European Union or the European Education and Culture Executive Agency (EACEA). Neither the European Union nor EACEA can be held responsible for them.

Text © 2026 Ilias Pisanos. The game, its content, its graphics and the logos belong to their respective owners. The code sample has [its own licence](code-sample/LICENSE).
