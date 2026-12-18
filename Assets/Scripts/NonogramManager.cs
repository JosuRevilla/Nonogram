using Newtonsoft.Json;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class NonogramManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject nonogramSquarePrefab;
    [SerializeField] private Transform nonogramContent;
    [SerializeField] private Transform rowsContent;
    [SerializeField] private GameObject rowsNumbers;
    [SerializeField] private Transform columnsContent;
    [SerializeField] private GameObject columnsNumbers;
    [SerializeField] private TextMeshProUGUI titleText;

    [Header("Numbers")]
    [SerializeField] private int nonogramHeight = 780;
    [SerializeField] private int nonogramWidth = 780;
    [SerializeField] private int nonogramSpace = 10;

    private NonogramNumbers[] rowsNumberDisplays;
    private NonogramNumbers[] columnsNumberDisplays;

    private NonogramInfo currentNonogram;
    private NonogramSquare[,] squares;

    private enum DragDirection
    {
        None,
        Horizontal,
        Vertical
    }

    private bool isDragging;
    private int dragStartX;
    private int dragStartY;

    private DragDirection dragDirection = DragDirection.None;

    private NonogramSquare.SquareState dragState;

    private List<NonogramSquare> previewedSquares = new List<NonogramSquare>();
    private NonogramSquare.SquareState dragInitialState;

    private void Start()
    {
        TextAsset json = Resources.Load<TextAsset>("Nonograms/Skull");

        NonogramInfo info = JsonConvert.DeserializeObject<NonogramInfo>(json.text);

        if (info == null || !info.IsValid())
        {
            Debug.LogError("Invalid Nonogram JSON!");
            return;
        }

        InitiateNonogram(info);
    }


    public void InitiateNonogram(NonogramInfo info)
    {
        currentNonogram = info;

        rowsNumberDisplays = new NonogramNumbers[info.sizeX];
        columnsNumberDisplays = new NonogramNumbers[info.sizeY];

        ClearContent(nonogramContent);
        ClearContent(rowsContent);
        ClearContent(columnsContent);

        squares = new NonogramSquare[info.sizeX, info.sizeY];

        for (int y = 0; y < info.sizeY; y++)
        {
            for (int x = 0; x < info.sizeX; x++)
            {
                Transform squareObject = ObjectPool.Instance.GetObject(nonogramSquarePrefab);
                squareObject.SetParent(nonogramContent);
                //GameObject squareObject = Instantiate(nonogramSquarePrefab, nonogramContent);
                NonogramSquare square = squareObject.GetComponent<NonogramSquare>();

                square.Initialize(x, y, this);

                squares[x, y] = square;
            }
        }

        titleText.text = info.nonogramName;

        SetNonogramGrid(info.sizeX, info.sizeY);

        for (int x = 0; x < info.sizeX; x++)
        {
            Transform numbersObject = ObjectPool.Instance.GetObject(rowsNumbers);
            numbersObject.SetParent(rowsContent);
            //GameObject numbersObject = Instantiate(rowsNumbers, rowsContent);
            NonogramNumbers numbers = numbersObject.GetComponent<NonogramNumbers>();

            rowsNumberDisplays[x] = numbers;
            numbers.SetNumbers(info.GetColumnNumbers(x));
        }

        for (int y = 0; y < info.sizeY; y++)
        {
            Transform numbersObject = ObjectPool.Instance.GetObject(columnsNumbers);
            numbersObject.SetParent(columnsContent);
            //GameObject numbersObject = Instantiate(columnsNumbers, columnsContent);
            NonogramNumbers numbers = numbersObject.GetComponent<NonogramNumbers>();

            columnsNumberDisplays[y] = numbers;
            numbers.SetNumbers(info.GetRowNumbers(y));
        }
    }

    private void Update()
    {
        if (!isDragging)
            return;

        if (Mouse.current.leftButton.wasReleasedThisFrame || Mouse.current.rightButton.wasReleasedThisFrame)
        {
            EndDrag();
        }
    }

    public void StartDrag(int x, int y, UnityEngine.EventSystems.PointerEventData.InputButton button)
    {
        if (isDragging)
            return;

        isDragging = true;

        dragStartX = x;
        dragStartY = y;

        dragDirection = DragDirection.None;

        NonogramSquare.SquareState currentState = squares[x, y].CurrentState;

        dragInitialState = currentState;

        if (button == UnityEngine.EventSystems.PointerEventData.InputButton.Left)
        {
            dragState = currentState == NonogramSquare.SquareState.Filled ? NonogramSquare.SquareState.Empty : NonogramSquare.SquareState.Filled;
        }
        else if (button == UnityEngine.EventSystems.PointerEventData.InputButton.Right)
        {
            dragState = currentState == NonogramSquare.SquareState.Crossed ? NonogramSquare.SquareState.Empty : NonogramSquare.SquareState.Crossed;
        }
        else
        {
            isDragging = false;
            return;
        }

        UpdatePreview(x, y);
    }

    public void UpdateDrag(int x, int y)
    {
        if (!isDragging)
            return;

        if (dragDirection == DragDirection.None)
        {
            if (x != dragStartX && y == dragStartY)
            {
                dragDirection = DragDirection.Horizontal;
            }
            else if (y != dragStartY && x == dragStartX)
            {
                dragDirection = DragDirection.Vertical;
            }
            else if (x != dragStartX || y != dragStartY)
            {
                return;
            }
        }

        if (dragDirection == DragDirection.Horizontal && y != dragStartY)
            return;

        if (dragDirection == DragDirection.Vertical && x != dragStartX)
            return;

        UpdatePreview(x, y);
    }

    private void UpdatePreview(int x, int y)
    {
        ClearPreview();

        int start = dragDirection == DragDirection.Vertical ? dragStartY : dragStartX;

        int end = dragDirection == DragDirection.Vertical ? y : x;

        int min = Mathf.Min(start, end);
        int max = Mathf.Max(start, end);

        if (dragDirection == DragDirection.None)
        {
            squares[dragStartX, dragStartY].SetPreview(dragState);
            previewedSquares.Add(squares[dragStartX, dragStartY]);
            return;
        }

        for (int i = min; i <= max; i++)
        {
            NonogramSquare square;

            if (dragDirection == DragDirection.Horizontal)
                square = squares[i, dragStartY];
            else
                square = squares[dragStartX, i];

            if (square.CurrentState != dragInitialState)
                continue;

            square.SetPreview(dragState);
            previewedSquares.Add(square);
        }
    }

    private void ClearPreview()
    {
        foreach (NonogramSquare square in previewedSquares)
        {
            square.ClearPreview();
        }

        previewedSquares.Clear();
    }

    private void EndDrag()
    {
        if (!isDragging)
            return;

        isDragging = false;

        HashSet<int> changedRows = new HashSet<int>();
        HashSet<int> changedColumns = new HashSet<int>();

        foreach (NonogramSquare square in previewedSquares)
        {
            int x = square.GetX();
            int y = square.GetY();

            square.SetState(dragState);

            //CheckSquare(x, y, dragState);

            changedRows.Add(y);
            changedColumns.Add(x);
        }

        foreach (int row in changedRows)
            RefreshRowNumbers(row);

        foreach (int column in changedColumns)
            RefreshColumnNumbers(column);

        ClearPreview();
        dragDirection = DragDirection.None;
        CheckNonogramCompleted();
    }

    public void CheckSquare(int x, int y, NonogramSquare.SquareState state)
    {
        bool solution = currentNonogram.solution[y][x];

        if (state == NonogramSquare.SquareState.Filled)
        {
            Debug.Log(solution ? $"Correct! Position: {x}, {y}" : $"Incorrect! Position: {x}, {y}");
        }
        else if (state == NonogramSquare.SquareState.Crossed)
        {
            Debug.Log(!solution ? $"Correct! Position: {x}, {y}" : $"Incorrect! Position: {x}, {y}");
        }
    }

    private void CheckNonogramCompleted()
    {
        for (int y = 0; y < currentNonogram.sizeY; y++)
        {
            for (int x = 0; x < currentNonogram.sizeX; x++)
            {
                bool solution = currentNonogram.solution[y][x];

                if (solution)
                {
                    NonogramSquare.SquareState currentState = squares[x, y].CurrentState;
                    if (currentState != NonogramSquare.SquareState.Filled)
                    {
                        return;
                    }
                }
            }
        }
        
        Debug.Log("NONOGRAM COMPLETED!");
    }

    private void ClearContent(Transform content)
    {
        foreach (Transform child in content)
        {
            ObjectPool.Instance.ReturnObject(child);
            //Destroy(child.gameObject);
        }
    }

    private void InitiateNonogram(int sizeX, int sizeY)
    {
        foreach (Transform child in nonogramContent)
        {
            ObjectPool.Instance.ReturnObject(child);
            //Destroy(child.gameObject);
        }

        for (int y = 0; y < sizeY; y++)
        {
            for (int x = 0; x < sizeX; x++)
            {
                Transform square = ObjectPool.Instance.GetObject(nonogramSquarePrefab);
                square.SetParent(nonogramContent);
                //Instantiate(nonogramSquarePrefab, nonogramContent);
            }
        }

        SetNonogramGrid(sizeX, sizeY);
    }

    private void SetNonogramGrid(int sizeX, int sizeY)
    {
        GridLayoutGroup grid = nonogramContent.GetComponent<GridLayoutGroup>();

        float cellSizeX = (nonogramWidth - ((sizeX - 1) * nonogramSpace)) / sizeX;
        float cellSizeY = (nonogramHeight - ((sizeY - 1) * nonogramSpace)) / sizeY;

        grid.cellSize = new Vector2(cellSizeX, cellSizeY);
        grid.spacing = new Vector2(nonogramSpace, nonogramSpace);

        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = sizeX;
    }

    private void RefreshRowNumbers(int row)
    {
        List<bool> completed = GetCompletedClues(true, row, out bool isPossible);

        rowsNumberDisplays[row].UpdateCompletedNumbers(completed);
        rowsNumberDisplays[row].SetPossible(isPossible);
    }

    private void RefreshColumnNumbers(int column)
    {
        List<bool> completed = GetCompletedClues(false, column, out bool isPossible);

        columnsNumberDisplays[column].UpdateCompletedNumbers(completed);
        columnsNumberDisplays[column].SetPossible(isPossible);
    }

    private List<bool> GetCompletedClues(bool isRow, int lineIndex, out bool isPossible)
    {
        int lineLength = isRow ? currentNonogram.sizeX : currentNonogram.sizeY;

        List<int> clueNumbers = isRow ? currentNonogram.GetColumnNumbers(lineIndex) : currentNonogram.GetRowNumbers(lineIndex);

        bool[] filled = new bool[lineLength];
        bool[] crossed = new bool[lineLength];

        for (int i = 0; i < lineLength; i++)
        {
            NonogramSquare square = isRow ? squares[i, lineIndex] : squares[lineIndex, i];

            filled[i] = square.CurrentState == NonogramSquare.SquareState.Filled;
            crossed[i] = square.CurrentState == NonogramSquare.SquareState.Crossed;
        }

        return FindCompletedClues(clueNumbers, filled, crossed, out isPossible);
    }

    private List<bool> FindCompletedClues(List<int> clues, bool[] filled, bool[] crossed, out bool isPossible)
    {
        int lineLength = filled.Length;
        int clueCount = clues.Count;

        isPossible = false;

        List<bool> completed = new List<bool>();

        for (int i = 0; i < clueCount; i++)
            completed.Add(false);

        if (clueCount == 0)
        {
            isPossible = true;

            for (int i = 0; i < lineLength; i++)
            {
                if (filled[i])
                {
                    isPossible = false;
                    break;
                }
            }

            return completed;
        }

        int[] filledPrefix = new int[lineLength + 1];
        int[] crossedPrefix = new int[lineLength + 1];

        for (int i = 0; i < lineLength; i++)
        {
            filledPrefix[i + 1] = filledPrefix[i] + (filled[i] ? 1 : 0);
            crossedPrefix[i + 1] = crossedPrefix[i] + (crossed[i] ? 1 : 0);
        }

        bool[,] allowedStarts = new bool[clueCount, lineLength];

        for (int i = 0; i < clueCount; i++)
        {
            int clueLength = clues[i];

            if (clueLength <= 0)
                continue;

            for (int start = 0; start + clueLength <= lineLength; start++)
            {
                int end = start + clueLength;

                bool containsCrossed = crossedPrefix[end] - crossedPrefix[start] > 0;

                allowedStarts[i, start] = !containsCrossed;
            }
        }

        bool[,] forward = new bool[clueCount, lineLength];

        for (int i = 0; i < clueCount; i++)
        {
            int clueLength = clues[i];

            if (clueLength <= 0)
                continue;

            for (int start = 0; start + clueLength <= lineLength; start++)
            {
                if (!allowedStarts[i, start])
                    continue;

                if (i == 0)
                {
                    forward[i, start] = filledPrefix[start] == 0;
                }
                else
                {
                    int previousLength = clues[i - 1];

                    for (int previousStart = 0; previousStart + previousLength <= lineLength; previousStart++)
                    {
                        if (!forward[i - 1, previousStart])
                            continue;

                        if (CanFollowClue( previousStart, previousLength, start, filledPrefix))
                        {
                            forward[i, start] = true;
                            break;
                        }
                    }
                }
            }
        }

        bool[,] backward = new bool[clueCount, lineLength];

        for (int i = clueCount - 1; i >= 0; i--)
        {
            int clueLength = clues[i];

            if (clueLength <= 0)
                continue;

            for (int start = 0; start + clueLength <= lineLength; start++)
            {
                if (!allowedStarts[i, start])
                    continue;

                if (i == clueCount - 1)
                {
                    int end = start + clueLength;

                    backward[i, start] = filledPrefix[lineLength] - filledPrefix[end] == 0;
                }
                else
                {
                    int nextLength = clues[i + 1];

                    for (int nextStart = 0; nextStart + nextLength <= lineLength; nextStart++)
                    {
                        if (!backward[i + 1, nextStart])
                            continue;

                        if (CanFollowClue(start, clueLength, nextStart, filledPrefix))
                        {
                            backward[i, start] = true;
                            break;
                        }
                    }
                }
            }
        }

        for (int i = 0; i < clueCount; i++)
        {
            int clueLength = clues[i];

            int possibleStart = -1;
            int possibleCount = 0;

            for (int start = 0; start + clueLength <= lineLength; start++)
            {
                if (forward[i, start] && backward[i, start])
                {
                    isPossible = true;

                    possibleStart = start;
                    possibleCount++;
                }
            }

            if (possibleCount != 1)
                continue;

            bool allFilled = true;

            for (int j = possibleStart; j < possibleStart + clueLength; j++)
            {
                if (!filled[j])
                {
                    allFilled = false;
                    break;
                }
            }

            completed[i] = allFilled;
        }

        return completed;
    }

    private bool CanFollowClue(int previousStart, int previousLength, int nextStart, int[] filledPrefix)
    {
        int previousEnd = previousStart + previousLength;

        if (nextStart < previousEnd + 1)
            return false;

        int filledBetween = filledPrefix[nextStart] - filledPrefix[previousEnd];

        return filledBetween == 0;
    }
}
