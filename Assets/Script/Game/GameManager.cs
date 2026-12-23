using System.Collections.Generic;
using System.Collections;
using Unity.Netcode;
using TMPro;
using UnityEngine;

public enum GameResult
{
    Current,
    Monsters,
    Dentists,
    Draw
}

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    public GameObject resultObj;
    public TextMeshPro txtFront;
    public TextMeshPro txtBack;

    private const int StartingTime = 210;

    public NetworkVariable<int> RemainingSeconds = new NetworkVariable<int>(210);
    public NetworkVariable<GameResult> CurrentResult = new NetworkVariable<GameResult>(GameResult.Current);

    private HashSet<ulong> dentists = new HashSet<ulong>();
    private HashSet<ulong> deadDentists = new HashSet<ulong>();

    private float timer;

    private void Awake()
    {
        Instance = this;

        resultObj.SetActive(false);
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        RemainingSeconds.Value = StartingTime;
        CurrentResult.Value = GameResult.Current;
        timer = 0f;
    }

    private void Update()
    {
        if (!IsServer || CurrentResult.Value != GameResult.Current) return;

        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            timer -= 1f;
            RemainingSeconds.Value--;

            if (RemainingSeconds.Value <= 0 && CurrentResult.Value == GameResult.Current)
            {
                RemainingSeconds.Value = 0;
                EndGame(GameResult.Draw);
            }
        }
    }

    public void RegisterDentist(ulong clientId)
    {
        if (!IsServer) return;

        dentists.Add(clientId);
    }

    public void DentistDied(ulong clientId)
    {
        if (!IsServer || CurrentResult.Value != GameResult.Current) return;

        if (!dentists.Contains(clientId)) return;

        if (!deadDentists.Add(clientId)) return;

        if (deadDentists.Count >= dentists.Count)
            EndGame(GameResult.Monsters);
    }

    public void MonsterDied()
    {
        if (!IsServer || CurrentResult.Value != GameResult.Current) return;

        EndGame(GameResult.Dentists);
    }

    private void EndGame(GameResult result)
    {
        if (!IsServer || CurrentResult.Value != GameResult.Current) return;

        CurrentResult.Value = result;

        ResultsRpc(result);

        StartCoroutine(ReturnToMenu());
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ResultsRpc(GameResult result)
    {
        resultObj.SetActive(true);
        txtFront.text = $"{result.ToString()} won!";
        txtBack.text = $"{result.ToString()} won!";
    }

    private IEnumerator ReturnToMenu()
    {
        yield return new WaitForSeconds(10f);

        Application.Quit();
    }

    public override void OnNetworkDespawn()
    {
        if (Instance == this)
            Instance = null;
    }
}
