using System.Collections.Generic;

public class PlayerRoster
{
    private int playerCount = 0;
    private Dictionary<int, string> players = new();
    private Dictionary<string, ulong> clientIds = new();

    // Getters
    public int GetPlayerCount() { return playerCount; }
    public string GetPlayerId(int playerNum) { return players[playerNum]; }
    public ulong GetClientId(string playerId) { return clientIds[playerId]; }
    public ulong GetPlayersRpcId(int playerNum) { return clientIds[players[playerNum]]; }  // This combines the above two lines to quickly grab the value needed for a targeted Rpc

    // Setters
    public void SetPlayer(int playerNum, string playerId)
    {
        // Handle adding and removing playerIds
        players.TryGetValue(playerNum, out string currentId);

        if (currentId == null && playerId != null)
        {
            playerCount++;
        }
        else if (currentId != null && playerId == null)
        {
            playerCount--;
        }

        // Regardless of above we assign the given values
        players[playerNum] = playerId;
    }

    public void SetClientId(string playerId, ulong clientId)
    {
        clientIds[playerId] = clientId;
    }

    public void AddPlayer(int playerNum, string playerId, ulong clientId)
    {
        players[playerNum] = playerId;
        clientIds[playerId] = clientId;
        playerCount++;
    }
}
