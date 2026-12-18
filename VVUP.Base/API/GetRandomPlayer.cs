using Exiled.API.Enums;
using Exiled.API.Features;
using PlayerRoles;

namespace VVUP.Base.API
{
    public static class GetRandomPlayer
    {
        [Obsolete("Use GetPlayer(RoleTypeId.Spectator) or GetPlayer(Side.None) instead.")]
        public static Player GetSpectator()
        {
            /*
            // Get a list of players with the Spectator role
            Log.Debug("VVUP: Getting a list of players who are spectators");
            List<Player> spectators = Player.List.Where(p => p.Role == RoleTypeId.Spectator).ToList();

            // If there are no spectators, return null
            Log.Debug("VVUP: Checking if there is any spectators");
            if (spectators.Count == 0)
                return null;

            // Select a random spectator
            Log.Debug("VVUP: Selecting a random spectator");
            int index = GetRandomNumber.GetRandomInt(spectators.Count);
            return spectators[index];*/
            return GetPlayer(RoleTypeId.Spectator);
        }

        public static Player GetPlayer(Team team)
        {
            Log.Debug($"VVUP: Getting all players that are on {team}");
            List<Player> players = Player.List.Where(p => p.Role.Team == team).ToList();
            Log.Debug($"VVUP: Checking if there is any players on {team}");
            if (players.Count == 0)
                return null;
            Log.Debug("VVUP: Selecting a random player");
            int index = GetRandomNumber.GetRandomInt(players.Count);
            return players[index];
        }

        public static Player GetPlayer(Side side)
        {
            Log.Debug($"VVUP: Getting all players that are on {side}");
            List<Player> players = Player.List.Where(p => p.Role.Side == side).ToList();
            Log.Debug($"VVUP: Checking if there is any players on {side}");
            if (players.Count == 0)
                return null;
            Log.Debug("VVUP: Selecting a random player");
            int index = GetRandomNumber.GetRandomInt(players.Count);
            return players[index];
        }
        
        public static Player GetPlayer(RoleTypeId roleTypeId)
        {
            Log.Debug($"VVUP: Getting all players that are {roleTypeId}");
            List<Player> players = Player.List.Where(p => p.Role == roleTypeId).ToList();
            Log.Debug($"VVUP: Checking if there is any players that are {roleTypeId}");
            if (players.Count == 0)
                return null;
            Log.Debug("VVUP: Selecting a random player");
            int index = GetRandomNumber.GetRandomInt(players.Count);
            return players[index];
        }
        
        public static Player GetPlayerNot(Team team, bool aliveOnly)
        {
            Log.Debug($"VVUP: Getting all players that are not on {team} and aliveOnly is {aliveOnly}");
            List<Player> players = Player.List.Where(p => p.Role.Team != team && (!aliveOnly || p.IsAlive) && !p.IsOverwatchEnabled).ToList();
            Log.Debug($"VVUP: Checking if there is any players that are not on {team} and aliveOnly is {aliveOnly}");
            if (players.Count == 0)
                return null;
            Log.Debug("VVUP: Selecting a random player");
            int index = GetRandomNumber.GetRandomInt(players.Count);
            return players[index];
        }
        
        public static Player GetPlayerNot(Side side, bool aliveOnly)
        {
            Log.Debug($"VVUP: Getting all players that are not on {side} and aliveOnly is {aliveOnly}");
            List<Player> players = Player.List.Where(p => p.Role.Side != side && (!aliveOnly || p.IsAlive) && !p.IsOverwatchEnabled).ToList();
            Log.Debug($"VVUP: Checking if there is any players that are not on {side} and aliveOnly is {aliveOnly}");
            if (players.Count == 0)
                return null;
            Log.Debug("VVUP: Selecting a random player");
            int index = GetRandomNumber.GetRandomInt(players.Count);
            return players[index];
        }
        
        public static Player GetPlayerNot(RoleTypeId roleTypeId, bool aliveOnly)
        {
            Log.Debug($"VVUP: Getting all players that are not {roleTypeId} and aliveOnly is {aliveOnly}");
            List<Player> players = Player.List.Where(p => p.Role != roleTypeId && (!aliveOnly || p.IsAlive) && !p.IsOverwatchEnabled).ToList();
            Log.Debug($"VVUP: Checking if there is any players that are not {roleTypeId} and aliveOnly is {aliveOnly}");
            if (players.Count == 0)
                return null;
            Log.Debug("VVUP: Selecting a random player");
            int index = GetRandomNumber.GetRandomInt(players.Count);
            return players[index];
        }
    }
}