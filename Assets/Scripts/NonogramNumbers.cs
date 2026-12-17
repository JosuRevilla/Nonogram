
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NonogramNumbers : MonoBehaviour
{
    [SerializeField] private GameObject numberPrefab;
    [SerializeField] private Transform numbersContent;

    private List<int> clueNumbers = new List<int>();
    private List<GameObject> strikeLines = new List<GameObject>();
    private List<TextMeshProUGUI> numberLines = new List<TextMeshProUGUI>();

    public void SetNumbers(List<int> numbers)
    {
        // Clear previous numbers
        foreach (Transform child in numbersContent)
        {
            Destroy(child.gameObject);
        }

        clueNumbers = new List<int>(numbers);
        strikeLines.Clear();
        numberLines.Clear();

        // Spawn numbers
        foreach (int number in clueNumbers)
        {
            GameObject numberObject = Instantiate(numberPrefab, numbersContent);

            TextMeshProUGUI numberText = numberObject.GetComponentInChildren<TextMeshProUGUI>();
            numberText.text = number.ToString();
            numberLines.Add(numberText);

            Transform strike = numberObject.transform.Find("StrikeThrough");

            if (strike != null)
            {
                strike.gameObject.SetActive(false);
                strikeLines.Add(strike.gameObject);
            }
            else
            {
                Debug.LogError("StrikeThrough not found in Number Prefab!");
                strikeLines.Add(null);
            }
        }
    }

    public void UpdateCompletedNumbers(List<bool> completedClues)
    {
        for (int i = 0; i < strikeLines.Count; i++)
        {
            bool completed = i < completedClues.Count && completedClues[i];

            if (strikeLines[i] != null)
                strikeLines[i].SetActive(completed);
        }
    }

    public void SetPossible(bool isPossible)
    {
        for (int i = 0; i < numberLines.Count; i++)
        {
            numberLines[i].color = isPossible ? Color.black : Color.red;
        }
    }
}
