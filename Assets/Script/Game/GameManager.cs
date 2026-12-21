using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public enum GameResult
{
    Current,
    MonsterWin,
    DentistWin,
    Draw
}

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    private const int StartingTime = 210;

    public NetworkVariable<int> RemainingSeconds = new NetworkVariable<int>(210);
    public NetworkVariable<GameResult> CurrentResult = new NetworkVariable<GameResult>(GameResult.Current);

    private HashSet<ulong> dentists = new HashSet<ulong>();
    private HashSet<ulong> deadDentists = new HashSet<ulong>();

    private float timer;

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            RemainingSeconds.Value = StartingTime;
            CurrentResult.Value = GameResult.Current;
            timer = 0f;
        }
    }

    private void Update()
    {
        if (!IsServer || CurrentResult.Value != GameResult.Current)
            return;

        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            timer -= 1f;
            RemainingSeconds.Value--;

            if (RemainingSeconds.Value <= 0)
            {
                RemainingSeconds.Value = 0;
                EndGame(GameResult.Draw);
            }
        }
    }

    public void RegisterDentist(ulong clientId)
    {
        if (!IsServer)
            return;

        dentists.Add(clientId);
    }

    public void DentistDied(ulong clientId)
    {
        if (!IsServer || CurrentResult.Value != GameResult.Current)
            return;

        if (!dentists.Contains(clientId))
            return;

        if (!deadDentists.Add(clientId))
            return;

        Debug.Log("Dentists dead: " + deadDentists.Count + "/" + dentists.Count);

        if (deadDentists.Count >= dentists.Count)
        {
            EndGame(GameResult.MonsterWin);
        }
    }

    public void MonsterDied()
    {
        if (!IsServer || CurrentResult.Value != GameResult.Current)
            return;

        EndGame(GameResult.DentistWin);
    }

    private void EndGame(GameResult result)
    {
        if (!IsServer || CurrentResult.Value != GameResult.Current)
            return;

        CurrentResult.Value = result;
        Debug.Log("Game Over: " + result);
    }

    public override void OnNetworkDespawn()
    {
        if (Instance == this)
            Instance = null;
    }
}
