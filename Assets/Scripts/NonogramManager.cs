using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class NonogramManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject nonogramSquarePrefab;
    [SerializeField] private Transform nonogramContent;
    [SerializeField] private Transform verticalContent;
    [SerializeField] private GameObject verticalNumbers;
    [SerializeField] private Transform horizontalContent;
    [SerializeField] private GameObject horizontalNumbers;


    [SerializeField] private int nonogramHeight = 780;
    [SerializeField] private int nonogramWidth = 780;
    [SerializeField] private int nonogramSpace = 10;

    private NonogramNumbers[] verticalNumberDisplays;
    private NonogramNumbers[] horizontalNumberDisplays;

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
        TextAsset json = Resources.Load<TextAsset>("Nonograms/Heart");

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

        verticalNumberDisplays = new NonogramNumbers[info.sizeX];
        horizontalNumberDisplays = new NonogramNumbers[info.sizeY];

        ClearContent(nonogramContent);
        ClearContent(verticalContent);
        ClearContent(horizontalContent);

        squares = new NonogramSquare[info.sizeX, info.sizeY];

        for (int y = 0; y < info.sizeY; y++)
        {
            for (int x = 0; x < info.sizeX; x++)
            {
                GameObject squareObject = Instantiate(nonogramSquarePrefab, nonogramContent);
                NonogramSquare square = squareObject.GetComponent<NonogramSquare>();

                square.Initialize(x, y, this);

                squares[x, y] = square;
            }
        }

        SetNonogramGrid(info.sizeX, info.sizeY);

        for (int x = 0; x < info.sizeX; x++)
        {
            GameObject numbersObject = Instantiate(verticalNumbers, verticalContent);
            NonogramNumbers numbers = numbersObject.GetComponent<NonogramNumbers>();

            verticalNumberDisplays[x] = numbers;

            numbers.SetNumbers(info.GetColumnNumbers(x));
        }

        for (int y = 0; y < info.sizeY; y++)
        {
            GameObject numbersObject = Instantiate(horizontalNumbers, horizontalContent);
            NonogramNumbers numbers = numbersObject.GetComponent<NonogramNumbers>();

            horizontalNumberDisplays[y] = numbers;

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

        foreach (NonogramSquare square in previewedSquares)
        {
            int x = square.GetX();
            int y = square.GetY();

            square.SetState(dragState);

            CheckSquare(x, y, dragState);

            RefreshRowNumbers(y);
            RefreshColumnNumbers(x);
        }

        ClearPreview();
        dragDirection = DragDirection.None;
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

    private void ClearContent(Transform content)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }

    public void InitiateNonogram(int sizeX, int sizeY)
    {
        foreach (Transform child in nonogramContent)
        {
            Destroy(child.gameObject);
        }

        for (int y = 0; y < sizeY; y++)
        {
            for (int x = 0; x < sizeX; x++)
            {
                Instantiate(nonogramSquarePrefab, nonogramContent);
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
        List<int> markedRuns = GetMarkedRowRuns(row);
        verticalNumberDisplays[row].UpdateCompletedNumbers(markedRuns);
    }

    private void RefreshColumnNumbers(int column)
    {
        List<int> markedRuns = GetMarkedColumnRuns(column);
        horizontalNumberDisplays[column].UpdateCompletedNumbers(markedRuns);
    }

    private List<int> GetMarkedRowRuns(int row)
    {
        List<int> runs = new List<int>();
        int consecutiveFilled = 0;

        for (int x = 0; x < currentNonogram.sizeX; x++)
        {
            if (squares[x, row].CurrentState == NonogramSquare.SquareState.Filled)
            {
                consecutiveFilled++;
            }
            else if (consecutiveFilled > 0)
            {
                runs.Add(consecutiveFilled);
                consecutiveFilled = 0;
            }
        }

        if (consecutiveFilled > 0)
        {
            runs.Add(consecutiveFilled);
        }

        return runs;
    }

    private List<int> GetMarkedColumnRuns(int column)
    {
        List<int> runs = new List<int>();
        int consecutiveFilled = 0;

        for (int y = 0; y < currentNonogram.sizeY; y++)
        {
            if (squares[column, y].CurrentState == NonogramSquare.SquareState.Filled)
            {
                consecutiveFilled++;
            }
            else if (consecutiveFilled > 0)
            {
                runs.Add(consecutiveFilled);
                consecutiveFilled = 0;
            }
        }

        if (consecutiveFilled > 0)
        {
            runs.Add(consecutiveFilled);
        }

        return runs;
    }
}
