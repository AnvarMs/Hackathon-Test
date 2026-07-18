using UnityEngine;
using TMPro;

public class LabelManager : MonoBehaviour
{
    [SerializeField] private GameObject[] labels;

    public void ToggleLabels(bool active)
    {
        foreach (var label in labels)
            label.SetActive(active);
    }
}