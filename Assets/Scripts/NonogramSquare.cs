
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NonogramSquare : MonoBehaviour,
    IPointerDownHandler, IPointerEnterHandler
{
    public enum SquareState
    {
        Empty,
        Filled,
        Crossed
    }

    private int posX;
    private int posY;

    public int GetX() => posX;
    public int GetY() => posY;

    private NonogramManager manager;

    [SerializeField] private Image squareImage;

    [Header("Colors")]
    [SerializeField] private Color emptyColor = Color.white;
    [SerializeField] private Color filledColor = Color.black;
    [SerializeField] private Color crossedColor = Color.gray;

    [Header("Preview Colors")]
    [SerializeField] private Color previewEmptyColor = new Color(1f, 1f, 1f, 0.5f);
    [SerializeField] private Color previewFilledColor = new Color(0f, 0f, 0f, 0.5f);
    [SerializeField] private Color previewCrossedColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

    private SquareState currentState = SquareState.Empty;
    private bool isPreviewing;

    public SquareState CurrentState => currentState;

    public void Initialize(int x, int y, NonogramManager nonogramManager)
    {
        posX = x;
        posY = y;
        manager = nonogramManager;

        SetState(SquareState.Empty);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        manager.StartDrag(posX, posY, eventData.button);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        manager.UpdateDrag(posX, posY);
    }

    public void SetState(SquareState state)
    {
        currentState = state;
        ClearPreview();
        UpdateVisual();
    }

    public void SetPreview(SquareState state)
    {
        isPreviewing = true;

        switch (state)
        {
            case SquareState.Empty:
                squareImage.color = previewEmptyColor;
                break;

            case SquareState.Filled:
                squareImage.color = previewFilledColor;
                break;

            case SquareState.Crossed:
                squareImage.color = previewCrossedColor;
                break;
        }
    }

    public void ClearPreview()
    {
        isPreviewing = false;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (isPreviewing)
            return;

        switch (currentState)
        {
            case SquareState.Empty:
                squareImage.color = emptyColor;
                break;

            case SquareState.Filled:
                squareImage.color = filledColor;
                break;

            case SquareState.Crossed:
                squareImage.color = crossedColor;
                break;
        }
    }
}
