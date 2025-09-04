using UnityEngine;

public class DragAndDrop : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;
    private float zCoord;

    void OnMouseDown()
    {
        isDragging = true;
        zCoord = Camera.main.WorldToScreenPoint(gameObject.transform.position).z;

        // Hitung offset biar objek tidak "lompat" saat di-drag
        offset = gameObject.transform.position - GetMouseWorldPos();
    }

    void OnMouseUp()
    {
        isDragging = false;
    }

    void Update()
    {
        if (isDragging)
        {
            transform.position = GetMouseWorldPos() + offset;
        }
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = zCoord; // supaya tetap di layer/z-depth yang sama
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }
}
