using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    private float distance = 3f;
    private float rotX, rotY;
    private Vector3 pivotPoint; // our own pivot, don't touch target transform

    void Start()
    {
        pivotPoint = target.position;
    }

    void Update()
    {
        // Rotate
        if (Input.GetMouseButton(1))
        {
            rotX += Input.GetAxis("Mouse X") * 3f;
            rotY -= Input.GetAxis("Mouse Y") * 3f;
        }

        // Pan — move pivot point, not camera directly
        if (Input.GetMouseButton(2))
        {
            pivotPoint -= transform.right * Input.GetAxis("Mouse X") * 0.05f * distance;
            pivotPoint -= transform.up   * Input.GetAxis("Mouse Y") * 0.05f * distance;
        }

        // Zoom
        distance -= Input.GetAxis("Mouse ScrollWheel") * 3f;
        distance = Mathf.Clamp(distance, 0.3f, 5f);

        // Apply
        Quaternion rot = Quaternion.Euler(rotY, rotX, 0);
        transform.position = pivotPoint - rot * Vector3.forward * distance;
        transform.LookAt(pivotPoint);
    }

    public void FocusOn(Vector3 point)
    {
        pivotPoint = point; // move pivot, not target transform
        distance = .75f;
    }

    public void FocusOnTarget()
    {
        pivotPoint = target.position;
        distance = 3f;
    }
}