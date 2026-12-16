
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

    public void SetNumbers(List<int> numbers)
    {
        // Clear previous numbers
        foreach (Transform child in numbersContent)
        {
            Destroy(child.gameObject);
        }

        clueNumbers = new List<int>(numbers);
        strikeLines.Clear();

        // Spawn numbers
        foreach (int number in clueNumbers)
        {
            GameObject numberObject = Instantiate(numberPrefab, numbersContent);

            TextMeshProUGUI numberText = numberObject.GetComponentInChildren<TextMeshProUGUI>();
            numberText.text = number.ToString();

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

    public void UpdateCompletedNumbers(List<int> markedRuns)
    {
        for (int i = 0; i < clueNumbers.Count; i++)
        {
            int number = clueNumbers[i];

            int expectedCount = CountOccurrences(clueNumbers, number);
            int markedCount = CountOccurrences(markedRuns, number);

            bool completed = expectedCount == markedCount;

            if (strikeLines[i] != null)
            {
                strikeLines[i].SetActive(completed);
            }
        }
    }

    private int CountOccurrences(List<int> numbers, int target)
    {
        int count = 0;

        foreach (int number in numbers)
        {
            if (number == target)
                count++;
        }

        return count;
    }
}
