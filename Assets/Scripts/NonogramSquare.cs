
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NonogramSquare : MonoBehaviour, IPointerClickHandler
{
    public enum SquareState
    {
        Empty,
        Filled,
        Crossed
    }

    private int posX;
    private int posY;

    private NonogramManager manager;

    [SerializeField] private Image squareImage;
    [SerializeField] private Color emptyColor = Color.white;
    [SerializeField] private Color filledColor = Color.black;
    [SerializeField] private Color crossedColor = Color.gray;

    private SquareState currentState = SquareState.Empty;

    public void Initialize(int x, int y, NonogramManager nonogramManager)
    {
        posX = x;
        posY = y;
        manager = nonogramManager;

        SetState(SquareState.Empty);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            SetState(SquareState.Filled);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            SetState(SquareState.Crossed);
        }

        manager.CheckSquare(posX, posY, currentState);
    }

    private void SetState(SquareState state)
    {
        if (state == currentState)
        {
            currentState = SquareState.Empty;
        }
        else
        {
            currentState = state;
        }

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
