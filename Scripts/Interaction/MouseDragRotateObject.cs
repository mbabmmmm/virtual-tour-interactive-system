using UnityEngine;

public class MouseDragRotateObject : MonoBehaviour
{
    [Header("旋转速度（越大越灵敏）")]
    public float rotateSpeed = 0.2f;

    [Header("是否允许上下旋转（绕X轴）")]
    public bool allowPitch = true;

    void Update()
    {
        if (!Input.GetMouseButton(0)) return;

        float dx = Input.GetAxisRaw("Mouse X");
        float dy = Input.GetAxisRaw("Mouse Y");

        transform.Rotate(Vector3.up, -dx * rotateSpeed * 360f * Time.deltaTime, Space.World);

        if (allowPitch)
        {
            transform.Rotate(Vector3.right, dy * rotateSpeed * 360f * Time.deltaTime, Space.World);
        }
    }
}