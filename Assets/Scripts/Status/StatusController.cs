using System.Collections.Generic;
using UnityEngine;

public class StatusController : MonoBehaviour
{
    private class ActiveStatus
    {
        public StatusData data;
        public float remainingTime;
        public float tickTimer;
        public int stack;
    }

    private readonly Dictionary<string, ActiveStatus> activeStatuses = new();

    private TestHealth health;

    private void Awake()
    {
        health = GetComponent<TestHealth>();

        if (health == null)
        {
            Debug.LogWarning("[StatusController] 같은 오브젝트에 TestHealth가 없습니다. 피해/회복 상태는 작동하지 않을 수 있습니다.");
        }
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        List<string> expiredStatusIds = new();

        foreach (KeyValuePair<string, ActiveStatus> pair in activeStatuses)
        {
            ActiveStatus status = pair.Value;

            status.remainingTime -= deltaTime;

            UpdateTick(status, deltaTime);

            if (status.remainingTime <= 0f)
            {
                expiredStatusIds.Add(pair.Key);
            }
        }

        foreach (string statusId in expiredStatusIds)
        {
            RemoveStatus(statusId);
        }
    }

    public void ApplyStatus(StatusData data, int addStack = 1)
    {
        if (data == null)
        {
            Debug.LogError("[StatusController] 적용하려는 StatusData가 null입니다.");
            return;
        }

        if (activeStatuses.TryGetValue(data.id, out ActiveStatus existingStatus))
        {
            RefreshStatus(existingStatus, addStack);
            return;
        }

        ActiveStatus newStatus = new ActiveStatus
        {
            data = data,
            remainingTime = data.duration,
            tickTimer = 0f,
            stack = data.stackable ? Mathf.Clamp(addStack, 1, data.maxStack) : 1
        };

        activeStatuses.Add(data.id, newStatus);

        Debug.Log($"[StatusController] {data.displayName} 적용. Stack: {newStatus.stack}, 지속시간: {newStatus.remainingTime}");
    }

    private void RefreshStatus(ActiveStatus status, int addStack)
    {
        StatusData data = status.data;

        status.remainingTime = data.duration;

        if (data.stackable)
        {
            status.stack += addStack;
            status.stack = Mathf.Clamp(status.stack, 1, data.maxStack);
        }

        Debug.Log($"[StatusController] {data.displayName} 갱신. Stack: {status.stack}, 남은 시간: {status.remainingTime}");
    }

    private void UpdateTick(ActiveStatus status, float deltaTime)
    {
        StatusData data = status.data;

        if (data.tickInterval <= 0f)
        {
            return;
        }

        status.tickTimer += deltaTime;

        while (status.tickTimer >= data.tickInterval)
        {
            status.tickTimer -= data.tickInterval;
            ExecuteTick(status);
        }
    }

    private void ExecuteTick(ActiveStatus status)
    {
        StatusData data = status.data;

        switch (data.type)
        {
            case StatusType.DamageOverTime:
                ApplyDamageOverTime(status);
                break;

            default:
                Debug.Log($"[StatusController] {data.displayName} 틱 발생. 아직 처리 로직 없음.");
                break;
        }
    }

    private void ApplyDamageOverTime(ActiveStatus status)
    {
        if (health == null)
        {
            Debug.LogWarning("[StatusController] TestHealth가 없어서 피해를 적용할 수 없습니다.");
            return;
        }

        float damage = status.data.value * status.stack;

        health.TakeDamage(damage);

        Debug.Log($"[StatusController] {status.data.displayName} 틱 피해: {damage}, Stack: {status.stack}");
    }

    private void RemoveStatus(string statusId)
    {
        if (!activeStatuses.TryGetValue(statusId, out ActiveStatus status))
        {
            return;
        }

        Debug.Log($"[StatusController] {status.data.displayName} 종료");

        activeStatuses.Remove(statusId);
    }

    public bool HasStatus(string statusId)
    {
        return activeStatuses.ContainsKey(statusId);
    }

    public int GetStack(string statusId)
    {
        if (activeStatuses.TryGetValue(statusId, out ActiveStatus status))
        {
            return status.stack;
        }

        return 0;
    }

    public float GetRemainingTime(string statusId)
    {
        if (activeStatuses.TryGetValue(statusId, out ActiveStatus status))
        {
            return status.remainingTime;
        }

        return 0f;
    }
}