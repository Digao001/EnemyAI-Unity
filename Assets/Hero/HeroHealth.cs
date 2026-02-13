using UnityEngine;

public class HeroHealth : MonoBehaviour
{
    private void OnEnable()
    {
        CombatAction.OnEnemyHit += TakeDamage;
    }

    private void OnDisable()
    {
        CombatAction.OnEnemyHit -= TakeDamage;
    }

    void TakeDamage(GameObject enemy)
    {
        Debug.Log("Foi acertado pelo " + enemy.name);
    }
}
