using UnityEngine;

public class PartSelector : MonoBehaviour
{
    private Camera cam;
    [SerializeField] private Material highlightMat;
    private GameObject selected;
    private Material originalMat;
    private CameraController controller;
    void Start() {
    cam = Camera.main;
        controller = GetComponent<CameraController>();
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                // Restore previous
                if (selected != null)
                    selected.GetComponent<Renderer>().material = originalMat;

                selected = hit.transform.gameObject;
                var rend = selected.GetComponent<Renderer>();
                originalMat = rend.material;
                rend.material = highlightMat;

                // Focus camera
                controller.FocusOn(hit.point);
            }
            else
            {
                controller.FocusOnTarget();
                if(selected!=null)
                selected.GetComponent<Renderer>().material = originalMat;
            }
        }
        
    }
    
}