using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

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

    private NonogramInfo currentNonogram;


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
        // Clear previous content
        ClearContent(nonogramContent);
        ClearContent(verticalContent);
        ClearContent(horizontalContent);

        // Spawn board squares
        for (int y = 0; y < info.sizeY; y++)
        {
            for (int x = 0; x < info.sizeX; x++)
            {
                GameObject squareObject = Instantiate(nonogramSquarePrefab, nonogramContent);

                NonogramSquare square = squareObject.GetComponent<NonogramSquare>();
                square.Initialize(x, y, this);
            }
        }

        SetNonogramGrid(info.sizeX, info.sizeY);

        for (int x = 0; x < info.sizeX; x++)
        {
            GameObject numbersObject = Instantiate(horizontalNumbers, horizontalContent);

            NonogramNumbers numbers = numbersObject.GetComponent<NonogramNumbers>();
            numbers.SetNumbers(info.GetColumnNumbers(x));
        }

        for (int y = 0; y < info.sizeY; y++)
        {
            GameObject numbersObject = Instantiate(verticalNumbers, verticalContent);

            NonogramNumbers numbers = numbersObject.GetComponent<NonogramNumbers>();
            numbers.SetNumbers(info.GetRowNumbers(y));
        }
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
}
