using UnityEngine;

public class Draggable2D : MonoBehaviour
{
    private Vector3 offset;
    private Camera mainCamera;
    [HideInInspector]
    public bool isDragging = false;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void OnMouseDown()
    {
        isDragging = true;

        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = transform.position.z;

        offset = transform.position - mousePosition;
    }

    void OnMouseDrag()
    {
        if (!isDragging)
            return;

        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = transform.position.z;

        transform.position = mousePosition + offset;
    }

    void OnMouseUp()
    {
        isDragging = false;
    }
}