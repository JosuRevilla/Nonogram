
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NonogramNumbers : MonoBehaviour
{
    [SerializeField] private GameObject numberPrefab;
    [SerializeField] private Transform numbersContent;

    public void SetNumbers(List<int> numbers)
    {
        // Clear previous numbers
        foreach (Transform child in numbersContent)
        {
            Destroy(child.gameObject);
        }

        // Spawn numbers
        foreach (int number in numbers)
        {
            GameObject numberObject = Instantiate(numberPrefab, numbersContent);

            TextMeshProUGUI numberText = numberObject.GetComponent<TextMeshProUGUI>();
            numberText.text = number.ToString();
        }
    }
}
