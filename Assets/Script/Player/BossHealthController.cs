using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthController : MonoBehaviour
{
    [SerializeField] private Slider monsterHealthBar;

    private PlayerHealthController monsterHealth;

    private void Start()
    {
        FindMonster();
    }

    private void FindMonster()
    {
        foreach (NetworkObject obj in NetworkManager.Singleton.SpawnManager.SpawnedObjectsList)
        {
            CombatTeamController team = obj.GetComponent<CombatTeamController>();

            if (team == null || team.playerTeam.Value != TeamType.Monster)
                continue;

            PlayerHealthController health = obj.GetComponent<PlayerHealthController>();

            if (health == null)
                continue;

            monsterHealth = health;
            monsterHealth.HealthChanged += UpdateHealthBar;

            UpdateHealthBar(monsterHealth.getCurrentHealth, monsterHealth.getCurrentHealth);

            return;
        }
    }

    private void UpdateHealthBar(int previousValue, int newValue)
    {
        monsterHealthBar.maxValue = monsterHealth.getMaxHealth;
        monsterHealthBar.value = newValue;
    }

    private void OnDestroy()
    {
        if (monsterHealth != null)
            monsterHealth.HealthChanged -= UpdateHealthBar;
    }
}