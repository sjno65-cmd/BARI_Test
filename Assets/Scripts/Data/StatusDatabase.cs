using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class StatusDatabase : MonoBehaviour
{
    [SerializeField] private TextAsset statusCsv;

    private readonly Dictionary<string, StatusData> statusTable = new();

    public bool IsLoaded { get; private set; }

    private void Awake()
    {
        Load();
    }

    public void Load()
    {
        statusTable.Clear();

        if (statusCsv == null)
        {
            Debug.LogError("[StatusDatabase] StatusData.csv가 연결되지 않았습니다.");
            return;
        }

        List<Dictionary<string, string>> rows = CsvReader.Read(statusCsv.text);

        foreach (Dictionary<string, string> row in rows)
        {
            StatusData data = ParseStatusData(row);

            if (string.IsNullOrWhiteSpace(data.id))
            {
                Debug.LogWarning("[StatusDatabase] id가 비어 있는 행을 건너뜁니다.");
                continue;
            }

            if (statusTable.ContainsKey(data.id))
            {
                Debug.LogError($"[StatusDatabase] 중복 id 발견: {data.id}");
                continue;
            }

            statusTable.Add(data.id, data);
        }

        IsLoaded = true;
        Debug.Log($"[StatusDatabase] StatusData 로드 완료: {statusTable.Count}개");
    }

    public StatusData Get(string id)
    {
        if (statusTable.TryGetValue(id, out StatusData data))
        {
            return data;
        }

        Debug.LogError($"[StatusDatabase] 존재하지 않는 status id: {id}");
        return null;
    }

    private StatusData ParseStatusData(Dictionary<string, string> row)
    {
        return new StatusData
        {
            id = GetString(row, "id"),
            displayName = GetString(row, "displayName"),

            type = ParseEnum<StatusType>(GetString(row, "type")),
            duration = ParseFloat(GetString(row, "duration")),
            tickInterval = ParseFloat(GetString(row, "tickInterval")),
            value = ParseFloat(GetString(row, "value")),
            valueType = ParseEnum<StatusValueType>(GetString(row, "valueType")),

            stackable = ParseBool(GetString(row, "stackable")),
            maxStack = ParseInt(GetString(row, "maxStack")),

            description = GetString(row, "description")
        };
    }

    private string GetString(Dictionary<string, string> row, string key)
    {
        if (row.TryGetValue(key, out string value))
        {
            return value.Trim();
        }

        Debug.LogWarning($"[StatusDatabase] CSV에 '{key}' 컬럼이 없습니다.");
        return string.Empty;
    }

    private float ParseFloat(string value)
    {
        if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float result))
        {
            return result;
        }

        Debug.LogWarning($"[StatusDatabase] float 변환 실패: '{value}', 0으로 처리합니다.");
        return 0f;
    }

    private int ParseInt(string value)
    {
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
        {
            return result;
        }

        Debug.LogWarning($"[StatusDatabase] int 변환 실패: '{value}', 0으로 처리합니다.");
        return 0;
    }

    private bool ParseBool(string value)
    {
        if (bool.TryParse(value, out bool result))
        {
            return result;
        }

        Debug.LogWarning($"[StatusDatabase] bool 변환 실패: '{value}', false로 처리합니다.");
        return false;
    }

    private T ParseEnum<T>(string value) where T : struct
    {
        if (Enum.TryParse(value, ignoreCase: false, out T result))
        {
            return result;
        }

        Debug.LogWarning($"[StatusDatabase] enum 변환 실패: '{value}', 기본값으로 처리합니다.");
        return default;
    }
}