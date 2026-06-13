using UnityEngine;

public class TestHealth : MonoBehaviour
{
    [SerializeField] private float maxHp = 100f;

    public float MaxHp => maxHp;
    public float CurrentHp { get; private set; }
    public bool IsDead => CurrentHp <= 0f;

    private void Awake()
    {
        CurrentHp = maxHp;
        Debug.Log($"[TestHealth] 시작 HP: {CurrentHp}");
    }

    public void TakeDamage(float amount)
    {
        if (IsDead)
        {
            return;
        }

        if (amount <= 0f)
        {
            Debug.LogWarning($"[TestHealth] 0 이하의 피해가 들어왔습니다: {amount}");
            return;
        }

        CurrentHp -= amount;

        if (CurrentHp < 0f)
        {
            CurrentHp = 0f;
        }

        Debug.Log($"[TestHealth] {amount} 피해를 받음. 현재 HP: {CurrentHp}");

        if (IsDead)
        {
            Debug.Log("[TestHealth] 사망 처리");
        }
    }

    public void Heal(float amount)
    {
        if (IsDead)
        {
            return;
        }

        if (amount <= 0f)
        {
            return;
        }

        CurrentHp += amount;

        if (CurrentHp > maxHp)
        {
            CurrentHp = maxHp;
        }

        Debug.Log($"[TestHealth] {amount} 회복. 현재 HP: {CurrentHp}");
    }

    public void ResetHealth()
    {
        CurrentHp = maxHp;
        Debug.Log($"[TestHealth] HP 초기화: {CurrentHp}");
    }
}