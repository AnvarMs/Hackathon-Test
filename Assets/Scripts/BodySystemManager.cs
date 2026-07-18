using UnityEngine;
using UnityEngine.UI;

public class BodySystemManager : MonoBehaviour
{
    [SerializeField] private Renderer circulatory;
    [SerializeField] private Renderer musculars;
    [SerializeField] private Renderer skeleton;

    // Called by each toggle's OnValueChanged
    public void ToggleCirculatory(bool visible)
    {
        circulatory.gameObject.SetActive(visible);
    }

    public void ToggleMusculars(bool visible)
    {
        musculars.gameObject.SetActive(visible);
    }

    public void ToggleSkeleton(bool visible)
    {
        skeleton.gameObject.SetActive(visible);
    }
}