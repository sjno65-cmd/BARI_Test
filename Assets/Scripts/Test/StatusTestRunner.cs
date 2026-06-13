using System.Collections;
using UnityEngine;

public class StatusTestRunner : MonoBehaviour
{
    [SerializeField] private StatusDatabase statusDatabase;
    [SerializeField] private StatusController targetStatusController;

    [Header("Test Settings")]
    [SerializeField] private string testStatusId = "poison";
    [SerializeField] private bool testStacking = true;

    private IEnumerator Start()
    {
        if (statusDatabase == null)
        {
            Debug.LogError("[StatusTestRunner] StatusDatabase가 연결되지 않았습니다.");
            yield break;
        }

        if (targetStatusController == null)
        {
            Debug.LogError("[StatusTestRunner] Target StatusController가 연결되지 않았습니다.");
            yield break;
        }

        StatusData statusData = statusDatabase.Get(testStatusId);

        if (statusData == null)
        {
            Debug.LogError($"[StatusTestRunner] status id를 찾지 못했습니다: {testStatusId}");
            yield break;
        }

        Debug.Log($"[StatusTestRunner] 테스트 시작: {statusData.displayName}");

        targetStatusController.ApplyStatus(statusData, addStack: 1);

        if (!testStacking)
        {
            yield break;
        }

        yield return new WaitForSeconds(1.5f);
        targetStatusController.ApplyStatus(statusData, addStack: 1);

        yield return new WaitForSeconds(1.5f);
        targetStatusController.ApplyStatus(statusData, addStack: 1);
    }
}