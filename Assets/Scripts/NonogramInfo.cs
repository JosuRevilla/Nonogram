
using System;
using System.Collections.Generic;
using static UnityEngine.Rendering.DebugUI.Table;

[Serializable]
public class NonogramInfo
{
    public string nonogramName;
    public int sizeX;
    public int sizeY;
    public List<List<bool>> solution;

    public List<int> GetRowNumbers(int row)
    {
        List<bool> rowCells = new List<bool>();

        for (int y = 0; y < sizeY; y++)
        {
            rowCells.Add(solution[y][row]);
        }

        return GetLineNumbers(rowCells);
    }

    public List<int> GetColumnNumbers(int column)
    {
        return GetLineNumbers(solution[column]);
    }

    private List<int> GetLineNumbers(List<bool> line)
    {
        List<int> numbers = new List<int>();
        int consecutiveFilled = 0;

        foreach (bool filled in line)
        {
            if (filled)
            {
                consecutiveFilled++;
            }
            else if (consecutiveFilled > 0)
            {
                numbers.Add(consecutiveFilled);
                consecutiveFilled = 0;
            }
        }

        if (consecutiveFilled > 0)
        {
            numbers.Add(consecutiveFilled);
        }

        return numbers;
    }

    public bool IsValid()
    {
        if (solution == null || solution.Count != sizeY)
            return false;

        foreach (List<bool> row in solution)
        {
            if (row == null || row.Count != sizeX)
                return false;
        }

        return true;
    }
}
