using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] private float maxHp = 30f;
    [SerializeField] private bool destroyOnDeath = true;

    public float MaxHp => maxHp;
    public float CurrentHp { get; private set; }
    public bool IsDead => CurrentHp <= 0f;

    private void Awake()
    {
        CurrentHp = maxHp;
        Debug.Log($"[Damageable] {gameObject.name} HP 시작: {CurrentHp}");
    }

    public void TakeDamage(float damage)
    {
        if (IsDead)
        {
            return;
        }

        if (damage <= 0f)
        {
            Debug.LogWarning($"[Damageable] 0 이하의 피해가 들어왔습니다: {damage}");
            return;
        }

        CurrentHp -= damage;

        if (CurrentHp < 0f)
        {
            CurrentHp = 0f;
        }

        Debug.Log($"[Damageable] {gameObject.name} {damage} 피해. 남은 HP: {CurrentHp}");

        if (IsDead)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log($"[Damageable] {gameObject.name} 사망");

        if (destroyOnDeath)
        {
            Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void ResetHp()
    {
        CurrentHp = maxHp;
        Debug.Log($"[Damageable] {gameObject.name} HP 초기화: {CurrentHp}");
    }
}