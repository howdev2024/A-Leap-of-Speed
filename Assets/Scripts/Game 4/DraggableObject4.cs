using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DraggableObject4 : MonoBehaviour
{
    [Header("Outline")]
    public SpriteRenderer outLine;
    public Color normalColor;
    public Color hoverColor;
    public Color pressedColor;
    public Color selectedColor;

    [Header("Editing")]
    public float rotateSpeed = 5f;
    public float moveSpeed = 1f;

    private Vector3 offset;
    private Camera mainCamera;
    [HideInInspector]
    public bool isDragging = false;
    public static DraggableObject4 selected;
    private bool hovering;
    private bool pressed;
    [HideInInspector]
    public bool canDrag;
    [HideInInspector]
    public int objIndex = -1;

    public Vector2 maxPos;
    public Vector2 minPos;

    void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (canDrag)
        {
            if (hovering)
            {
                if (pressed)
                {
                    outLine.color = pressedColor;
                }
                else
                {
                    outLine.color = hoverColor;
                }
            }
            else
            {
                if (selected == this)
                {
                    outLine.color = selectedColor;
                }
                else
                {
                    outLine.color = normalColor;
                }
            }

            if (this == selected)
            {
                float scrollInput = Input.GetAxis("Mouse ScrollWheel");
                transform.Rotate(transform.forward, scrollInput * rotateSpeed);

                if (scrollInput != 0)
                {
                    FindObjectOfType<ObjectEditor4>().SetObjectData(objIndex);
                }
            }
        }
        else
        {
            outLine.color = normalColor;
        }

        transform.position = new(Mathf.Clamp(transform.position.x, minPos.x, maxPos.x), Mathf.Clamp(transform.position.y, minPos.y, maxPos.y));
    }

    private void OnMouseEnter()
    {
        if (canDrag)
        {
            hovering = true;
        }
    }

    private void OnMouseDown()
    {
        if (canDrag)
        {
            isDragging = true;

            Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = transform.position.z;

            offset = transform.position - mousePosition;
            selected = this;
            pressed = true;
        }
    }

    void OnMouseDrag()
    {
        if (canDrag)
        {
            if (!isDragging)
                return;

            Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = transform.position.z;

            transform.position = mousePosition + offset;
        }
    }

    void OnMouseUp()
    {
        isDragging = false;
        pressed = false;
        FindObjectOfType<ObjectEditor4>().SetObjectData(objIndex);
    }

    private void OnMouseExit()
    {
        hovering = false;
    }

    public void MoveObject(Vector3 movement)
    {
        transform.position += movement * Time.deltaTime;
        FindObjectOfType<ObjectEditor4>().SetObjectData(objIndex);
    }

    public void RotateObject(float amount)
    {
        transform.Rotate(transform.forward, amount * Time.deltaTime);
        FindObjectOfType<ObjectEditor4>().SetObjectData(objIndex);
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 boxCenter = new((minPos.x + maxPos.x) / 2, (minPos.y + maxPos.y) / 2);
        Vector2 boxSize = new(maxPos.x - minPos.x, maxPos.y - minPos.y);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxCenter, boxSize);
    }
}
