using UnityEngine;
using UnityEngine.UI;

public class CrossSection : MonoBehaviour
{
    [SerializeField] private Renderer[] bodyRenderers;
    [SerializeField] private Slider clipSlider;
    [SerializeField] private float minHeight = -1f;
    [SerializeField] private float maxHeight = 2f;
    private bool isActive = false;

    // Called by toggle button
    public void ToggleCrossSection(bool active)
    {
        isActive = active;
        clipSlider.gameObject.SetActive(active);

        foreach (var rend in bodyRenderers)
        {
            foreach (var mat in rend.materials)
            {
                mat.SetFloat("_CrossSectionActive", active ? 1f : 0f);
            }
        }
    }

    // Called by slider OnValueChanged
    public void OnSliderChanged(float value)
    {
        if (!isActive) return;

        float height = Mathf.Lerp(minHeight, maxHeight, value);

        foreach (var rend in bodyRenderers)
        {
            foreach (var mat in rend.materials)
            {
                mat.SetFloat("_CrossSectionHeight", height);
            }
        }
    }
}