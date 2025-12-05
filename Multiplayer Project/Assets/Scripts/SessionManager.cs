using UnityEngine;
using System;
using System.Threading.Tasks;
using Unity.Services.Multiplayer;
using UnityUtils;
using Unity.Services.Authentication;
using Unity.Services.Lobbies;
using Unity.Services.Core;
using System.Collections.Generic;

public class SessionManager : Singleton<SessionManager>
{
    public async Task CreateLobby()
    {
      
        string lobbyName = "new lobby";
        int maxPlayers = 4;

        var options = new CreateLobbyOptions
        {
            IsPrivate = false
        };

        Lobby lobby = await LobbyService.Instance.CreateLobbyAsync(lobbyName, maxPlayers, options);

        Debug.Log("Lobby created with ID: " + lobby.Id);
    }
}
