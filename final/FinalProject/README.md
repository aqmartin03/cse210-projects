# Fantasy College Football

A console-based fantasy college football game written in C#. Create a league, draft players, build a team, generate a schedule, simulate games, and view league standings.

## Features

- Create a fantasy football league
- Draft players against five AI teams
- Build rosters with position limits
- Generate quarterbacks, running backs, wide receivers, tight ends, defenses, and kickers
- Random AI player selections
- Calculate total team ratings
- Generate weekly matchups
- Simulate games based on team ratings
- Track wins and losses
- Display league standings

## Roster Requirements

Each team is limited to eight players:

- 1 quarterback
- 2 running backs
- 2 wide receivers
- 1 tight end
- 1 defense
- 1 kicker

The draft only allows teams to select players who fit their remaining roster requirements.

## How to Run

### Requirements

- .NET 10.0 SDK
- A terminal or C# development environment

### Start the Program

From the project directory, run:

```bash
dotnet run
```

## How to Play

1. Enter a name for your league.
2. Begin the draft.
3. Choose a player by entering the number shown next to that player.
4. Five AI teams will select players automatically.
5. Continue drafting until each team has a complete roster.
6. View your team and total team rating.
7. View the generated schedule.
8. Simulate the games.
9. Review the final league standings.

## How Player Selection Works

The human player chooses from the available players displayed during each turn.

The AI teams select randomly from the players that fit their remaining roster requirements. Once a player is selected, that player is removed from the shared draft pool and cannot be selected again.

## How Games Work

Each game compares the total ratings of the two teams.

- The team with the higher total rating wins.
- The other team receives a loss.
- If both teams have the same rating, the game ends in a tie.

## Project Structure

- `Program.cs` — Starts the game and controls the overall program flow
- `Player.cs` — Stores player information
- `RecruitGenerator.cs` — Creates the available player pool
- `Team.cs` — Stores rosters, ratings, team names, wins, and losses
- `Manager.cs` — Base class for human and AI managers
- `HumanManager.cs` — Handles human player selections
- `AIManager.cs` — Handles computer-controlled selections
- `Draft.cs` — Controls the draft process
- `Game.cs` — Represents and simulates a matchup
- `Schedule.cs` — Generates the season schedule
- `League.cs` — Stores teams and displays standings

## Known Limitations

- The current player pool must contain enough players for every team to complete its roster.
- With six teams and eight players per team, at least 48 players are needed.
- Game results are based only on total team ratings.
- Games do not currently display numerical scores.
- Standings are currently based on wins and losses.
- The schedule and season simulation may be expanded with more weeks or additional gameplay options.

## Future Improvements

Possible future features include:

- Add more players to the recruiting pool
- Add weekly gameplay instead of simulating the whole season at once
- Add game scores and player performance
- Add a standings tie-breaker
- Allow users to name their team
- Add a menu for viewing rosters, schedules, and standings
- Add trades, injuries, and free agency
- Add save and load functionality
- Add a championship game or playoff system

## Author

Created as a C# fantasy college football project.