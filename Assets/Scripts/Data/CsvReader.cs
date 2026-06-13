using System;
using System.Collections.Generic;
using System.Text;

public static class CsvReader
{
    public static List<Dictionary<string, string>> Read(string csvText)
    {
        List<List<string>> rows = Parse(csvText);
    
        if (rows.Count == 0)
        {
            return new List<Dictionary<string, string>>();
        }

        List<string> headers = rows[0];
        List<Dictionary<string, string>> result = new();

        for (int rowIndex = 1; rowIndex < rows.Count; rowIndex++)
        {
            List<string> row = rows[rowIndex];

            // 완전히 빈 줄이면 무시함
            if (row.Count == 0 || IsEmptyRow(row))
            {
                continue;
            }

            Dictionary<string, string> dict = new();

            for (int col = 0; col < headers.Count; col++)
            {
                string header = headers[col].Trim();
                string value = col < row.Count ? row[col].Trim() : string.Empty;

                if (!string.IsNullOrEmpty(header))
                {
                    dict[header] = value;
                }
            }

            result.Add(dict);
        }
        return result;
    }
    private static bool IsEmptyRow(List<string> row)
    {
        foreach (string cell in row)
        {
            if (!string.IsNullOrEmpty(cell))
            {
                return false;
            }
        }
        return true;
    }
    private static List<List<string>> Parse(string text)
    {
        List<List<string>> rows = new();
        List<string> currentRow = new();
        StringBuilder currentCell = new();

        bool insideQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (c == '"')
            {
                //따옴표 안에 ""가 나오면 실제 따옴표 문자로 처리함
                if (insideQuotes && i + 1 < text.Length  && text[i + 1] == '"')
                {
                    currentCell.Append('"');
                    i++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (c == ',' && !insideQuotes)
            {
                currentRow.Add(currentCell.ToString());
                currentCell.Clear();
            }
            else if ((c == '\n' || c == '\r') && !insideQuotes)
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                {
                    i++;
                }

                currentRow.Add(currentCell.ToString());
                currentCell.Clear();

                rows.Add(currentRow);
                currentRow = new List<string>();
            }
            else
            {
                currentCell.Append(c);
            }
        }
        //마지막 셀/행 추가
        if (currentCell.Length > 0 || currentRow.Count > 0)
        {
            currentRow.Add(currentCell.ToString());
            rows.Add(currentRow);
        }
        return rows;
    }
}