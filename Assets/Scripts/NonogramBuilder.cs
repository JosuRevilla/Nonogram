using UnityEngine;
using UnityEngine.UI;

public class NonogramBuilder : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject nonogramSquarePrefab;
    [SerializeField] private Transform nonogramContent;
    [SerializeField] private Transform rowsContent;
    [SerializeField] private GameObject rowsNumbers;
    [SerializeField] private Transform columnsContent;
    [SerializeField] private GameObject columnsNumbers;

    [Header("Numbers")]
    [SerializeField] private int nonogramHeight = 780;
    [SerializeField] private int nonogramWidth = 780;
    [SerializeField] private int nonogramSpace = 10;

    public void InitiateNonogram(int sizeX, int sizeY)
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
}
