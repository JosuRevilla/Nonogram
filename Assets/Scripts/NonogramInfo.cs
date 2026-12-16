
using System;
using System.Collections.Generic;

[Serializable]
public class NonogramInfo
{
    public string nonogramName;
    public int sizeX;
    public int sizeY;
    public List<List<bool>> solution;

    public List<int> GetRowNumbers(int row)
    {
        return GetLineNumbers(solution[row]);
    }

    public List<int> GetColumnNumbers(int column)
    {
        List<bool> columnCells = new List<bool>();

        for (int y = 0; y < sizeY; y++)
        {
            columnCells.Add(solution[y][column]);
        }

        return GetLineNumbers(columnCells);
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

        // Add last block if the line ends with filled cells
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
